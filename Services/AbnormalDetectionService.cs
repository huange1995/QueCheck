using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using XCode; // 修改引用
using NewLife.Data; // 添加分页支持
using QueContentCheck.Entity;
using QueContentCheck.Services;
using NewLife.Log;

namespace QueContentCheck.Services
{
    /// <summary>
    /// 异常检测服务
    /// </summary>
    public class AbnormalDetectionService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private CancellationTokenSource _cancellationTokenSource;
        private static readonly ILog _log = XTrace.Log;
        private volatile bool _isPaused = false; // 暂停状态标志
        
        // 进度报告委托
        public event Action<int, int>? ProgressChanged; // (已处理数量, 总数量)
        public event Action<int>? AbnormalQuestionFound;
        
        public AbnormalDetectionService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(AppSettingsService.RequestTimeout);
            _cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// 暂停检测
        /// </summary>
        public void PauseDetection()
        {
            _log.Info("暂停检测操作");
            _isPaused = true;
        }

        /// <summary>
        /// 继续检测
        /// </summary>
        public void ResumeDetection()
        {
            _log.Info("继续检测操作");
            _isPaused = false;
        }

        /// <summary>
        /// 等待暂停状态结束
        /// </summary>
        private async Task WaitIfPausedAsync()
        {
            while (_isPaused && !_cancellationTokenSource.Token.IsCancellationRequested)
            {
                await Task.Delay(100, _cancellationTokenSource.Token);
            }
        }
        
        /// <summary>
        /// 检测异常URL
        /// </summary>
        /// <param name="url">要检测的URL</param>
        /// <returns>如果URL无法访问则返回true，否则返回false</returns>
        public async Task<bool> IsAbnormalUrlAsync(string url)
        {
            try
            {
                // 检查取消令牌
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                
                // 只检测http和https链接
                if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && 
                    !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
               
                // 发送HEAD请求检测URL是否可访问
                var response = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Head, url), _cancellationTokenSource.Token);
                var isAbnormal = !response.IsSuccessStatusCode;
               
                return isAbnormal;
            }
            catch (OperationCanceledException)
            {
                _log.Info("URL检测被取消: {0}", url);
                // 操作被取消，重新抛出
                throw;
            }
            catch (Exception ex)
            {
                _log.Error("检测URL异常: {0}, 错误: {1}", url, ex.Message);
                // 任何异常都视为异常URL
                return true;
            }
        }
        
        /// <summary>
        /// 从HTML内容中提取所有图片URL
        /// </summary>
        /// <param name="htmlContent">HTML内容</param>
        /// <returns>图片URL列表</returns>
        public List<string> ExtractImageUrls(string htmlContent)
        {
            var urls = new List<string>();
            
            if (string.IsNullOrEmpty(htmlContent))
            {
                return urls;
            }
            
            try
            {
                // 匹配<img>标签中的src属性
                var regex = new Regex(@"<img[^>]*src\s*=\s*[""']?([^""'>\s]+)", RegexOptions.IgnoreCase);
                var matches = regex.Matches(htmlContent);
                
                foreach (Match match in matches)
                {
                    if (match.Groups.Count > 1)
                    {
                        urls.Add(match.Groups[1].Value);
                    }
                }
                return urls;
            }
            catch (Exception ex)
            {
                _log.Error("提取图片URL时发生异常: {0}", ex.Message);
                return urls;
            }
        }
        
        /// <summary>
        /// 获取异常试题ID列表（优化版本 - 使用数据库分页）
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isFullScan">是否全量扫描</param>
        /// <param name="startPage">起始页码（默认为1）</param>
        /// <returns>异常试题ID列表</returns>
        public async Task<List<int>> GetAbnormalQuestionIdsAsync(DateTime? startTime, DateTime? endTime, bool isFullScan, int startPage = 1)
        {
            var abnormalIds = new HashSet<int>();
            
            try
            {
                // 重置取消令牌
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource = new CancellationTokenSource();
                
                // 构建查询条件
                var whereExpression = isFullScan 
                    ? null 
                    : QueContent._.ModifyTime.Between(startTime.Value, endTime.Value);

                // 先查询总记录数用于进度计算
                var totalCount = 600 * 10000;
                
                _log.Info("预计处理记录数: {0}", totalCount);
                
                if (totalCount == 0)
                {
                    _log.Info("没有找到需要处理的记录");
                    ProgressChanged?.Invoke(0, 0);
                    return abnormalIds.ToList();
                }
                
                // 使用配置的批处理大小作为分页大小
                var pageSize = AppSettingsService.BatchSize;
                var processedCount = 0;
                var pageIndex = Math.Max(1, startPage); // 确保起始页至少为1
                
                _log.Info("从第 {0} 页开始检测，每页 {1} 条记录", pageIndex, pageSize);
                
                while (true)
                {
                    // 检查取消令牌
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                    
                    // 计算起始行索引（避免使用PageParameter，防止自动调用LongCount）
                    var startRowIndex = (pageIndex - 1) * pageSize;
                    
                    // 使用startRowIndex和maximumRows进行分页查询，避免自动LongCount调用
                    var queContents = isFullScan 
                        ? QueContent.FindAll(null, "que_id", null, startRowIndex, pageSize)
                        : QueContent.FindAll(whereExpression, "que_id", null, startRowIndex, pageSize);
                    
                    // 如果没有更多数据，退出循环
                    if (queContents == null || queContents.Count == 0)
                    {
                        break;
                    }
                    
                    _log.Debug("第 {0} 页获取到 {1} 条记录", pageIndex, queContents.Count);
                    
                    // 批量获取当前页所有试题的选项数据
                    var currentPageQueIds = queContents.Select(c => c.QueId).ToList();
                    var allOptionsDict = new Dictionary<int, List<QueOption>>();
                    
                    if (currentPageQueIds.Count > 0)
                    {
                        // 批量查询所有选项，避免循环查询
                        var allOptions = QueOption.FindAll(QueOption._.QueId.In(currentPageQueIds));
                        // 按QueId分组
                        foreach (var option in allOptions)
                        {
                            if (!allOptionsDict.ContainsKey(option.QueId))
                                allOptionsDict[option.QueId] = new List<QueOption>();
                            allOptionsDict[option.QueId].Add(option);
                        }
                    }
                    
                    // 处理当前页的数据
                    foreach (var content in queContents)
                    {
                        // 检查取消令牌
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        
                        // 检查暂停状态
                        await WaitIfPausedAsync();
                        
                        bool hasAbnormalUrl = false;
                        
                        // 检测题干中的异常URL
                        if (!hasAbnormalUrl)
                        {
                            var contentUrls = ExtractImageUrls(content.Content);
                            foreach (var url in contentUrls)
                            {
                                // 在URL检测前也检查暂停状态
                                await WaitIfPausedAsync();
                                
                                if (await IsAbnormalUrlAsync(url))
                                {
                                    abnormalIds.Add(content.QueId);
                                    AbnormalQuestionFound?.Invoke(content.QueId); // 实时通知发现异常试题
                                    hasAbnormalUrl = true;
                                    break;
                                }
                            }
                        }
                        
                        // 检测解析中的异常URL
                        if (!hasAbnormalUrl)
                        {
                            var analysisUrls = ExtractImageUrls(content.Analyses);
                            foreach (var url in analysisUrls)
                            {
                                // 在URL检测前检查暂停状态
                                await WaitIfPausedAsync();
                                
                                if (await IsAbnormalUrlAsync(url))
                                {
                                    abnormalIds.Add(content.QueId);
                                    AbnormalQuestionFound?.Invoke(content.QueId); // 实时通知发现异常试题
                                    hasAbnormalUrl = true;
                                    break;
                                }
                            }
                        }
                        
                        // 检测答案中的异常URL
                        if (!hasAbnormalUrl)
                        {
                            var answerUrls = ExtractImageUrls(content.Answer);
                            foreach (var url in answerUrls)
                            {
                                // 在URL检测前检查暂停状态
                                await WaitIfPausedAsync();
                                
                                if (await IsAbnormalUrlAsync(url))
                                {
                                    abnormalIds.Add(content.QueId);
                                    AbnormalQuestionFound?.Invoke(content.QueId); // 实时通知发现异常试题
                                    hasAbnormalUrl = true;
                                    break;
                                }
                            }
                        }
                        
                        // 检测选项中的异常URL（使用批量获取的数据）
                        if (!hasAbnormalUrl && allOptionsDict.ContainsKey(content.QueId))
                        {
                            var options = allOptionsDict[content.QueId];
                            foreach (var option in options)
                            {
                                // 在处理每个选项前检查暂停状态
                                await WaitIfPausedAsync();
                                
                                var optionUrls = ExtractImageUrls(option.OptionContent);
                                foreach (var url in optionUrls)
                                {
                                    // 在URL检测前检查暂停状态
                                    await WaitIfPausedAsync();
                                    
                                    if (await IsAbnormalUrlAsync(url))
                                    {
                                        abnormalIds.Add(content.QueId);
                                        AbnormalQuestionFound?.Invoke(content.QueId); // 实时通知发现异常试题
                                        hasAbnormalUrl = true;
                                        break;
                                    }
                                }
                                
                                if (hasAbnormalUrl)
                                    break;
                            }
                        }
                        
                        processedCount++;
                        
                        // 更新进度（每处理一条数据就更新一次）
                        ProgressChanged?.Invoke(processedCount, (int)totalCount);
                        
                        // 每处理1000条记录输出一次进度日志
                        if (processedCount % 1000 == 0)
                        {
                            _log.Info("已处理 {0}/{1} 条记录，发现异常试题 {2} 个", processedCount, totalCount, abnormalIds.Count);
                        }
                    }
                    
                    // 如果当前页数据少于页大小，说明已经是最后一页
                    if (queContents.Count < pageSize)
                    {
                        break;
                    }
                    
                    pageIndex++;
                    
                    // 强制垃圾回收，释放当前页数据占用的内存
                    queContents = null;
                    allOptionsDict = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    
                    _log.Debug("第 {0} 页处理完成，进入下一页", pageIndex - 1);
                }
                
                _log.Info("数据扫描完成，共发现 {0} 个异常试题，开始处理父子关系", abnormalIds.Count);
                
                // 批量处理父子试题关系
                var finalIds = new HashSet<int>();
                if (abnormalIds.Count > 0)
                {
                    // 批量查询所有异常试题的信息，避免循环查询
                    var abnormalQueIds = abnormalIds.ToList();
                    var queInfoDict = new Dictionary<int, QueInfo>();
                    
                    // 批量查询QueInfo
                    var allQueInfos = QueInfo.FindAll(QueInfo._.QueId.In(abnormalQueIds));
                    _log.Debug("批量查询到 {0} 条试题信息", allQueInfos.Count);
                    
                    foreach (var queInfo in allQueInfos)
                    {
                        queInfoDict[queInfo.QueId] = queInfo;
                    }
                    
                    // 处理父子关系
                    foreach (var queId in abnormalIds)
                    {
                        // 检查取消令牌
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        
                        if (queInfoDict.ContainsKey(queId))
                        {
                            var queInfo = queInfoDict[queId];
                            if (queInfo.ParentQueId > 0)
                            {
                                finalIds.Add(queInfo.ParentQueId);
                            }
                            else
                            {
                                finalIds.Add(queId);
                            }
                        }
                        else
                        {
                            // 如果没有找到对应的QueInfo，直接添加原ID
                            finalIds.Add(queId);
                        }
                    }
                }
                
                _log.Info("异常检测完成，最终结果: {0} 个异常试题", finalIds.Count);
                return finalIds.ToList();
            }
            catch (OperationCanceledException)
            {
                // 操作被取消，返回已收集的结果
                _log.Info("检测操作已被取消，返回已收集的 {0} 个异常试题", abnormalIds.Count);
                return abnormalIds.ToList();
            }
            catch (Exception ex)
            {
                // 记录异常日志
                _log.Error("异常堆栈: {0}", ex.StackTrace);
                return abnormalIds.ToList();
            }
        }
        
        /// <summary>
        /// 取消检测操作
        /// </summary>
        public void CancelDetection()
        {
            _log.Info("取消检测操作");
            _cancellationTokenSource?.Cancel();
        }
        
        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            _log.Info("释放异常检测服务资源");
            _cancellationTokenSource?.Cancel();
            _httpClient?.Dispose();
        }
    }
}