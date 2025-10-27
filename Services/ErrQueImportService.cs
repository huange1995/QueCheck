using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NewLife.Log;
using QueContentCheck.Entity;

namespace QueContentCheck.Services
{
    /// <summary>
    /// 错题导入服务
    /// </summary>
    public class ErrQueImportService
    {
        private static readonly ILog log = XTrace.Log;

        /// <summary>
        /// 错题文件导入结果
        /// </summary>
        public class ImportResult
        {
            /// <summary>导入成功数量</summary>
            public int SuccessCount { get; set; }
            
            /// <summary>跳过数量（已存在）</summary>
            public int SkippedCount { get; set; }
            
            /// <summary>错误数量</summary>
            public int ErrorCount { get; set; }
            
            /// <summary>处理的文件数量</summary>
            public int ProcessedFiles { get; set; }
            
            /// <summary>错误信息列表</summary>
            public List<string> ErrorMessages { get; set; } = new List<string>();
        }

        /// <summary>
        /// 错题JSON文件格式
        /// </summary>
        public class ErrQueJsonData
        {
            public DateTime ExportTime { get; set; }
            public int TotalCount { get; set; }
            public int[] AbnormalQuestionIds { get; set; } = Array.Empty<int>();
        }

        /// <summary>
        /// 导入ErrQueFile文件夹下的所有JSON文件
        /// </summary>
        /// <returns>导入结果</returns>
        public static ImportResult ImportErrQueFiles()
        {
            var result = new ImportResult();
            var errQueFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ErrQueFile");

            try
            {
                log.Info($"开始导入错题文件，扫描文件夹: {errQueFolder}");

                if (!Directory.Exists(errQueFolder))
                {
                    var errorMsg = $"ErrQueFile文件夹不存在: {errQueFolder}";
                    log.Error(errorMsg);
                    result.ErrorMessages.Add(errorMsg);
                    result.ErrorCount++;
                    return result;
                }

                var jsonFiles = Directory.GetFiles(errQueFolder, "*.json", SearchOption.TopDirectoryOnly);
                log.Info($"找到 {jsonFiles.Length} 个JSON文件");

                if (jsonFiles.Length == 0)
                {
                    var infoMsg = "ErrQueFile文件夹中没有找到JSON文件";
                    log.Info(infoMsg);
                    result.ErrorMessages.Add(infoMsg);
                    return result;
                }

                // 获取数据库中已存在的错题ID
                var existingQueIds = GetExistingQueIds();
                log.Info($"数据库中已存在 {existingQueIds.Count} 个错题记录");

                foreach (var jsonFile in jsonFiles)
                {
                    try
                    {
                        result.ProcessedFiles++;
                        log.Info($"处理文件: {Path.GetFileName(jsonFile)}");

                        var fileResult = ProcessJsonFile(jsonFile, existingQueIds);
                        result.SuccessCount += fileResult.SuccessCount;
                        result.SkippedCount += fileResult.SkippedCount;
                        result.ErrorCount += fileResult.ErrorCount;
                        result.ErrorMessages.AddRange(fileResult.ErrorMessages);
                    }
                    catch (Exception ex)
                    {
                        var errorMsg = $"读取JSON文件 {Path.GetFileName(jsonFile)} 时发生异常: {ex.Message}";
                        log.Error("读取JSON文件 {0} 时发生异常：{1}", Path.GetFileName(jsonFile), ex.Message);
                        result.ErrorMessages.Add(errorMsg);
                        result.ErrorCount++;
                    }
                }

                log.Info($"导入完成 - 成功: {result.SuccessCount}, 跳过: {result.SkippedCount}, 错误: {result.ErrorCount}");
            }
            catch (Exception ex)
            {
                var errorMsg = $"导入过程中发生异常: {ex.Message}";
                log.Error("导入过程中发生异常：{0}", ex.Message);
                result.ErrorMessages.Add(errorMsg);
                result.ErrorCount++;
            }

            return result;
        }

        /// <summary>
        /// 处理单个JSON文件
        /// </summary>
        /// <param name="jsonFilePath">JSON文件路径</param>
        /// <param name="existingQueIds">已存在的错题ID集合</param>
        /// <returns>处理结果</returns>
        private static ImportResult ProcessJsonFile(string jsonFilePath, HashSet<int> existingQueIds)
        {
            var result = new ImportResult();

            try
            {
                var jsonContent = File.ReadAllText(jsonFilePath);
                var jsonData = JsonSerializer.Deserialize<ErrQueJsonData>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (jsonData?.AbnormalQuestionIds == null || jsonData.AbnormalQuestionIds.Length == 0)
                {
                    var warningMsg = $"文件 {Path.GetFileName(jsonFilePath)} 中没有找到AbnormalQuestionIds数据";
                    log.Warn(warningMsg);
                    result.ErrorMessages.Add(warningMsg);
                    return result;
                }

                log.Info($"文件 {Path.GetFileName(jsonFilePath)} 包含 {jsonData.AbnormalQuestionIds.Length} 个错题ID");

                var newQueIds = new List<int>();
                foreach (var queId in jsonData.AbnormalQuestionIds)
                {
                    if (existingQueIds.Contains(queId))
                    {
                        result.SkippedCount++;
                        log.Debug($"跳过已存在的错题ID: {queId}");
                    }
                    else
                    {
                        newQueIds.Add(queId);
                        existingQueIds.Add(queId); // 添加到已存在集合，避免同一批次重复
                    }
                }

                if (newQueIds.Count > 0)
                {
                    var insertCount = InsertErrQueIds(newQueIds);
                    result.SuccessCount += insertCount;
                    log.Info($"文件 {Path.GetFileName(jsonFilePath)} 成功插入 {insertCount} 个新错题ID");
                }
            }
            catch (JsonException ex)
            {
                var errorMsg = $"解析JSON文件 {Path.GetFileName(jsonFilePath)} 失败: {ex.Message}";
                log.Error("解析JSON文件 {0} 失败：{1}", Path.GetFileName(jsonFilePath), ex.Message);
                result.ErrorMessages.Add(errorMsg);
                result.ErrorCount++;
            }
            catch (Exception ex)
            {
                var errorMsg = $"处理JSON文件 {Path.GetFileName(jsonFilePath)} 时发生异常: {ex.Message}";
                log.Error("处理JSON文件 {0} 时发生异常：{1}", Path.GetFileName(jsonFilePath), ex.Message);
                result.ErrorMessages.Add(errorMsg);
                result.ErrorCount++;
            }

            return result;
        }

        /// <summary>
        /// 获取数据库中已存在的错题ID
        /// </summary>
        /// <returns>已存在的错题ID集合</returns>
        private static HashSet<int> GetExistingQueIds()
        {
            try
            {
                var existingIds = TempErrQue.FindAll().Select(x => x.QueId).ToList();
                return new HashSet<int>(existingIds);
            }
            catch (Exception ex)
            {
                log.Error("获取已存在错题ID时发生异常：{0}", ex.Message);
                return new HashSet<int>();
            }
        }

        /// <summary>
        /// 批量插入错题ID到数据库
        /// </summary>
        /// <param name="queIds">要插入的错题ID列表</param>
        /// <returns>成功插入的数量</returns>
        private static int InsertErrQueIds(List<int> queIds)
        {
            var insertCount = 0;
            
            try
            {
                foreach (var queId in queIds)
                {
                    try
                    {
                        var errQue = new TempErrQue
                        {
                            QueId = queId
                        };
                        
                        if (errQue.Insert() > 0)
                        {
                            insertCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("插入错题ID {0} 时发生异常：{1}", queId, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("批量插入错题ID时发生异常：{0}", ex.Message);
            }

            return insertCount;
        }
    }
}