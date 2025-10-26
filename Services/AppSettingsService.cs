using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using NewLife.Log;

namespace QueContentCheck.Services
{
    /// <summary>
    /// 应用配置服务
    /// </summary>
    public static class AppSettingsService
    {
        private static IConfiguration _configuration;
        private static readonly ILog _log = XTrace.Log;
        
        /// <summary>
        /// 初始化配置
        /// </summary>
        public static void Initialize()
        {
            try
            {
                _log.Info("开始初始化应用配置");
                
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                
                _configuration = builder.Build();
                
                _log.Info("应用配置初始化完成");
                _log.Info("批处理大小: {0}", BatchSize);
                _log.Info("请求超时时间: {0}秒", RequestTimeout);
                _log.Info("导出目录: {0}", ExportDirectory);
            }
            catch (Exception ex)
            {
                _log.Error("初始化应用配置时发生错误: {0}", ex.Message);
                _log.Error("异常堆栈: {0}", ex.StackTrace);
                throw;
            }
        }
        
        /// <summary>
        /// 批处理大小
        /// </summary>
        public static int BatchSize
        {
            get
            {
                var batchSize = _configuration["AppSettings:BatchSize"];
                var result = int.TryParse(batchSize, out var value) ? value : 10000;
                _log.Debug("获取批处理大小配置: {0}", result);
                return result;
            }
        }
        
        /// <summary>
        /// HTTP请求超时时间（秒）
        /// </summary>
        public static int RequestTimeout
        {
            get
            {
                var timeout = _configuration["AppSettings:RequestTimeout"];
                var result = int.TryParse(timeout, out var value) ? value : 10;
                _log.Debug("获取请求超时时间配置: {0}秒", result);
                return result;
            }
        }
        
        /// <summary>
        /// 导出目录
        /// </summary>
        public static string ExportDirectory
        {
            get
            {
                var directory = _configuration["AppSettings:ExportDirectory"];
                var result = string.IsNullOrEmpty(directory) ? "Exports" : directory;
                _log.Debug("获取导出目录配置: {0}", result);
                return result;
            }
        }
    }
}