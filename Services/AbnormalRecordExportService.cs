using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using NewLife.Log;

namespace QueContentCheck.Services
{
    /// <summary>
    /// 异常记录导出服务
    /// </summary>
    public static class AbnormalRecordExportService
    {
        private static readonly ILog _log = XTrace.Log;
        
        /// <summary>
        /// 将异常试题ID导出到JSON文件
        /// </summary>
        /// <param name="abnormalIds">异常试题ID列表</param>
        /// <param name="filePath">导出文件路径</param>
        /// <returns>导出是否成功</returns>
        public static async Task<bool> ExportToJsonAsync(List<int> abnormalIds, string filePath)
        {
            try
            {
                _log.Info("开始导出异常记录，共 {0} 条记录到文件: {1}", abnormalIds.Count, filePath);
                
                var exportData = new
                {
                    ExportTime = DateTime.Now,
                    TotalCount = abnormalIds.Count,
                    AbnormalQuestionIds = abnormalIds
                };
                
                var json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                
                // 确保目录存在
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                    _log.Info("创建导出目录: {0}", directory);
                }
                
                await File.WriteAllTextAsync(filePath, json);
                
                var fileInfo = new FileInfo(filePath);
                _log.Info("导出完成，文件大小: {0} 字节", fileInfo.Length);
                
                return true;
            }
            catch (Exception ex)
            {
                _log.Error("导出异常记录时发生错误: {0}", ex.Message);
                _log.Error("异常堆栈: {0}", ex.StackTrace);
                return false;
            }
        }
    }
}