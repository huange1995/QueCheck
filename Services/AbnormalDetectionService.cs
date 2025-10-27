using System;
using System.Collections.Concurrent;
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
    /// 线程安全的HashSet实现
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ConcurrentHashSet<T>
    {
        private readonly HashSet<T> _hashSet = new HashSet<T>();
        private readonly object _lock = new object();

        public void Add(T item)
        {
            lock (_lock)
            {
                _hashSet.Add(item);
            }
        }

        public bool Contains(T item)
        {
            lock (_lock)
            {
                return _hashSet.Contains(item);
            }
        }

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _hashSet.Count;
                }
            }
        }

        public List<T> ToList()
        {
            lock (_lock)
            {
                return _hashSet.ToList();
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            lock (_lock)
            {
                return _hashSet.ToList().GetEnumerator();
            }
        }
    }
    /// <summary>
    /// 异常检测服务
    /// </summary>
    public class AbnormalDetectionService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private CancellationTokenSource _cancellationTokenSource;
        private static readonly ILog _log = XTrace.Log;
        private volatile bool _isPaused = false; // 暂停状态标志

        // 多线程相关字段
        private readonly SemaphoreSlim _urlSemaphore;
        private readonly SemaphoreSlim _pageSemaphore;
        private int _processedCount = 0; // 使用Interlocked操作

        // 进度报告委托
        public event Action<int, int>? ProgressChanged; // (已处理数量, 总数量)
        public event Action<int>? AbnormalQuestionFound;

        public AbnormalDetectionService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(AppSettingsService.RequestTimeout);
            _cancellationTokenSource = new CancellationTokenSource();

            // 初始化信号量
            _urlSemaphore = new SemaphoreSlim(AppSettingsService.MaxUrlConcurrency, AppSettingsService.MaxUrlConcurrency);
            _pageSemaphore = new SemaphoreSlim(AppSettingsService.MaxPageConcurrency, AppSettingsService.MaxPageConcurrency);
        }

        /// <summary>
        /// 处理单个页面的数据（多线程版本）
        /// </summary>
        /// <param name="queContents">页面数据</param>
        /// <param name="abnormalIds">异常ID集合</param>
        /// <param name="totalCount">总记录数</param>
        /// <param name="pageIndex">页面索引</param>
        /// <returns></returns>
        // 注释掉旧的ProcessQueIdRangeAsync方法，已被游标处理方式替代
        /*
        /// <summary>
        /// 处理指定que_id范围的数据（已废弃，使用游标处理方式替代）
        /// </summary>
        /// <param name="startQueId">起始que_id</param>
        /// <param name="endQueId">结束que_id</param>
        /// <param name="baseWhereExpression">基础查询条件</param>
        /// <param name="isFullScan">是否全量扫描</param>
        /// <param name="abnormalIds">异常ID集合</param>
        /// <param name="totalCount">总记录数</param>
        /// <param name="segmentIndex">分段索引</param>
        /// <returns></returns>
        private async Task ProcessQueIdRangeAsync(decimal startQueId, decimal endQueId, WhereExpression? baseWhereExpression, bool isFullScan, ConcurrentHashSet<int> abnormalIds, long totalCount, int segmentIndex)
        {
            await _pageSemaphore.WaitAsync(_cancellationTokenSource.Token);

            try
            {
                _log.Debug("开始处理分段 {0}: que_id范围 {1} - {2}", segmentIndex, startQueId, endQueId);

                var batchSize = AppSettingsService.BatchSize;
                var currentQueId = startQueId;

                while (currentQueId <= endQueId)
                {
                    // 检查取消令牌
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                    // 构建当前批次的查询条件
                    var rangeExpression = QueContent._.QueId >= currentQueId & QueContent._.QueId <= Math.Min(currentQueId + batchSize - 1, endQueId);

                    WhereExpression finalExpression;
                    if (isFullScan)
                    {
                        finalExpression = (WhereExpression)rangeExpression;
                    }
                    else
                    {
                        finalExpression = baseWhereExpression != null
                            ? baseWhereExpression & (WhereExpression)rangeExpression
                            : (WhereExpression)rangeExpression;
                    }

                    // 查询当前批次数据
                    var queContents = QueContent.FindAll(finalExpression, "que_id", null, 0, batchSize);

                    if (queContents == null || queContents.Count == 0)
                    {
                        // 如果当前批次没有数据，跳到下一个批次
                        currentQueId += batchSize;
                        continue;
                    }

                    _log.Debug("分段 {0} 批次 que_id {1}-{2} 获取到 {3} 条记录", segmentIndex, currentQueId, Math.Min(currentQueId + batchSize - 1, endQueId), queContents.Count);

                    // 批量获取当前批次所有试题的选项数据
                    var currentBatchQueIds = queContents.Select(c => c.QueId).ToList();
                    var allOptionsDict = new Dictionary<int, List<QueOption>>();

                    if (currentBatchQueIds.Count > 0)
                    {
                        // 批量查询所有选项，避免循环查询
                        var allOptions = QueOption.FindAll(QueOption._.QueId.In(currentBatchQueIds));
                        // 按QueId分组
                        foreach (var option in allOptions)
                        {
                            if (!allOptionsDict.ContainsKey(option.QueId))
                                allOptionsDict[option.QueId] = new List<QueOption>();
                            allOptionsDict[option.QueId].Add(option);
                        }
                    }

                    // 为每个试题收集所有URL并处理
                    var questionTasks = new List<Task>();

                    foreach (var content in queContents)
                    {
                        var task = ProcessQuestionAsync(content, allOptionsDict, abnormalIds, totalCount);
                        questionTasks.Add(task);
                    }

                    // 等待当前批次所有试题处理完成
                    await Task.WhenAll(questionTasks);

                    // 更新到下一个批次的起始ID
                    currentQueId = queContents.Max(c => c.QueId) + 1;

                    // 强制垃圾回收，释放当前批次数据占用的内存
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }

                _log.Debug("分段 {0} 处理完成", segmentIndex);
            }
            finally
            {
                _pageSemaphore.Release();
            }
        }
        */

        private async Task ProcessPageAsync(IList<QueContent> queContents, ConcurrentHashSet<int> abnormalIds, long totalCount, int pageIndex)
        {
            await _pageSemaphore.WaitAsync(_cancellationTokenSource.Token);

            try
            {
                _log.Debug("开始处理第 {0} 页，共 {1} 条记录", pageIndex, queContents.Count);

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

                // 为每个试题收集所有URL
                var questionUrlTasks = new List<Task>();

                foreach (var content in queContents)
                {
                    var task = ProcessQuestionAsync(content, allOptionsDict, abnormalIds, totalCount);
                    questionUrlTasks.Add(task);
                }

                // 等待当前页所有试题处理完成
                await Task.WhenAll(questionUrlTasks);

                _log.Debug("第 {0} 页处理完成", pageIndex);

                // 强制垃圾回收，释放当前页数据占用的内存
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                _pageSemaphore.Release();
            }
        }

        /// <summary>
        /// 使用游标方式处理数据（单线程数据获取，高并发URL检测）
        /// </summary>
        private async Task ProcessDataWithCursorAsync(decimal startQueId, WhereExpression whereExpression, bool isFullScan,
            ConcurrentHashSet<int> abnormalIds, long totalRecords)
        {
            var processedCount = 0;
            var batchSize = AppSettingsService.BatchSize;
            var currentQueId = startQueId;

            _log.Info("开始游标处理，批次大小: {0}", batchSize);

            while (true)
            {
                // 检查取消令牌
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                // 构建查询条件
                WhereExpression finalExpression = new WhereExpression();
                if (isFullScan)
                {
                    if (currentQueId > 0)
                    {
                        finalExpression &= QueContent._.QueId >= currentQueId;
                    }
                }
                else
                {
                    if (whereExpression != null)
                    {
                        finalExpression &= whereExpression;
                    }
                    if (currentQueId > 0)
                    {
                        finalExpression &= QueContent._.QueId >= currentQueId;
                    }
                }

                // 如果没有任何条件，跳过
                if (finalExpression.IsEmpty)
                {
                    _log.Info("游标处理完成，没有更多数据");
                    break;
                }

                // 查询当前批次数据（按que_id排序）
                var queContents = QueContent.FindAll(finalExpression, QueContent._.QueId, null, 0, batchSize);

                if (queContents == null || queContents.Count == 0)
                {
                    _log.Info("游标处理完成，没有更多数据");
                    break;
                }

                _log.Debug("游标批次获取到 {0} 条记录，que_id范围: {1} - {2}",
                    queContents.Count, queContents.First().QueId, queContents.Last().QueId);

                // 批量获取当前批次所有试题的选项数据
                var currentBatchQueIds = queContents.Select(c => c.QueId).ToList();
                var allOptionsDict = new Dictionary<int, List<QueOption>>();

                if (currentBatchQueIds.Count > 0)
                {
                    // 批量查询所有选项，避免循环查询
                    var allOptions = QueOption.FindAll(QueOption._.QueId.In(currentBatchQueIds));
                    // 按QueId分组
                    foreach (var option in allOptions)
                    {
                        if (!allOptionsDict.ContainsKey(option.QueId))
                            allOptionsDict[option.QueId] = new List<QueOption>();
                        allOptionsDict[option.QueId].Add(option);
                    }
                }

                // 高并发处理URL检测
                var questionTasks = new List<Task>();
                foreach (var content in queContents)
                {
                    var task = ProcessQuestionAsync(content, allOptionsDict, abnormalIds, (long)totalRecords);
                    questionTasks.Add(task);
                }

                // 等待当前批次所有试题处理完成
                await Task.WhenAll(questionTasks);

                // 更新进度
                processedCount += queContents.Count;
                ProgressChanged?.Invoke(processedCount, (int)totalRecords);

                // 更新游标到下一个批次的起始ID
                currentQueId = queContents.Last().QueId + 1;

                // 强制垃圾回收，释放当前批次数据占用的内存
                GC.Collect();
                GC.WaitForPendingFinalizers();

                _log.Debug("已处理 {0}/{1} 条记录，进度: {2:P2}", processedCount, totalRecords, (double)processedCount / totalRecords);
            }

            _log.Info("游标处理完成，共处理 {0} 条记录", processedCount);
        }

        /// <summary>
        /// 处理单个试题（收集URL并批量检测）
        /// </summary>
        /// <param name="content">试题内容</param>
        /// <param name="allOptionsDict">选项字典</param>
        /// <param name="abnormalIds">异常ID集合</param>
        /// <param name="totalCount">总记录数</param>
        /// <returns></returns>
        private async Task ProcessQuestionAsync(QueContent content, Dictionary<int, List<QueOption>> allOptionsDict, ConcurrentHashSet<int> abnormalIds, long totalCount)
        {
            // 检查取消令牌
            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            // 检查暂停状态
            await WaitIfPausedAsync();

            // 收集当前试题的所有URL
            var allUrls = new List<string>();

            // 收集题干中的URL
            allUrls.AddRange(ExtractImageUrls(content.Content));

            // 收集解析中的URL
            allUrls.AddRange(ExtractImageUrls(content.Analyses));

            // 收集答案中的URL
            allUrls.AddRange(ExtractImageUrls(content.Answer));

            // 收集选项中的URL
            if (allOptionsDict.ContainsKey(content.QueId))
            {
                var options = allOptionsDict[content.QueId];
                foreach (var option in options)
                {
                    allUrls.AddRange(ExtractImageUrls(option.OptionContent));
                }
            }

            // 如果有URL需要检测，批量检测
            if (allUrls.Count > 0)
            {
                var hasAbnormalUrl = await CheckUrlsBatchAsync(allUrls);

                if (hasAbnormalUrl)
                {
                    abnormalIds.Add(content.QueId);
                    AbnormalQuestionFound?.Invoke(content.QueId); // 实时通知发现异常试题
                }
            }

            // 更新进度
            var currentProcessed = Interlocked.Increment(ref _processedCount);
            ProgressChanged?.Invoke(currentProcessed, (int)totalCount);

            // 每处理1000条记录输出一次进度日志
            if (currentProcessed % 1000 == 0)
            {
                _log.Info("已处理 {0}/{1} 条记录，发现异常试题 {2} 个", currentProcessed, totalCount, abnormalIds.Count);
            }
        }

        /// <summary>
        /// 批量检测URL（并发版本）
        /// </summary>
        /// <param name="urls">URL列表</param>
        /// <returns>是否有异常URL</returns>
        private async Task<bool> CheckUrlsBatchAsync(List<string> urls)
        {
            if (urls == null || urls.Count == 0)
                return false;

            // 创建URL检测任务
            var urlTasks = urls.Select(async url =>
            {
                await _urlSemaphore.WaitAsync(_cancellationTokenSource.Token);
                try
                {
                    // 在URL检测前检查暂停状态
                    await WaitIfPausedAsync();
                    return await IsAbnormalUrlAsync(url);
                }
                finally
                {
                    _urlSemaphore.Release();
                }
            });

            // 等待所有URL检测完成
            var results = await Task.WhenAll(urlTasks);

            // 只要有一个异常URL就返回true
            return results.Any(result => result);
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

                // 检查是否为可信域名，如果是则默认为可访问，不需要检测
                var trustedDomains = AppSettingsService.TrustedDomains;
                foreach (var domain in trustedDomains)
                {
                    if (url.StartsWith(domain, StringComparison.OrdinalIgnoreCase))
                    {
                        return false; // 默认可访问，不是异常URL
                    }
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
        /// 获取异常试题ID列表（基于游标的单线程数据处理版本）
        /// </summary>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isFullScan">是否全量扫描</param>
        /// <param name="startQueId">起始试题ID（默认为0，表示从最小ID开始）</param>
        /// <returns>异常试题ID列表</returns>
        public async Task<List<int>> GetAbnormalQuestionIdsAsync(DateTime? startTime, DateTime? endTime, bool isFullScan, int startQueId = 0)
        {
            var abnormalIds = new ConcurrentHashSet<int>();

            try
            {
                // 重置取消令牌和计数器
                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource = new CancellationTokenSource();
                Interlocked.Exchange(ref _processedCount, 0);

                // 构建基础查询条件
                var whereExpression = isFullScan
                    ? null
                    : QueContent._.ModifyTime.Between(startTime.Value, endTime.Value);

                _log.Info("开始异常检测，起始que_id: {0}, 是否全量扫描: {1}", startQueId, isFullScan);
                _log.Info("批次大小: {0}, URL并发数: {1}, 处理模式: 游标单线程+高并发URL检测", AppSettingsService.BatchSize, AppSettingsService.MaxUrlConcurrency);

                // 获取总记录数用于进度显示
                long totalRecords;
                if (isFullScan)
                {
                    totalRecords = AppSettingsService.EstimatedTotalCount;
                }
                else
                {
                    totalRecords = QueContent.FindCount((WhereExpression)whereExpression);
                }

                if (totalRecords == 0)
                {
                    _log.Info("没有找到需要处理的记录");
                    ProgressChanged?.Invoke(0, 0);
                    return abnormalIds.ToList();
                }

                _log.Info("总记录数: {0}", totalRecords);

                // 使用游标方式处理数据
                await ProcessDataWithCursorAsync(startQueId, (WhereExpression)whereExpression, isFullScan, abnormalIds, totalRecords);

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
                _log.Info("检测操作已被取消，返回已收集的 {0} 个异常试题", abnormalIds.Count);
                return abnormalIds.ToList();
            }
            catch (Exception ex)
            {
                _log.Error("检测过程中发生异常: {0}", ex.Message);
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
            _urlSemaphore?.Dispose();
            _pageSemaphore?.Dispose();
            _httpClient?.Dispose();
        }
    }
}