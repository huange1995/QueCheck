using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
                _log.Info("批次大小: {0}", BatchSize);
                _log.Info("URL并发数: {0}, 处理模式: 游标单线程+高并发URL检测", MaxUrlConcurrency);
                _log.Info("预估总记录数: {0}", EstimatedTotalCount);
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
        
        /// <summary>
        /// 页面并发处理数量
        /// </summary>
        public static int MaxPageConcurrency
        {
            get
            {
                var concurrency = _configuration["AppSettings:MaxPageConcurrency"];
                var result = int.TryParse(concurrency, out var value) ? value : 3;
                _log.Debug("获取页面并发数配置: {0}", result);
                return result;
            }
        }
        
        /// <summary>
        /// URL并发检测数量
        /// </summary>
        public static int MaxUrlConcurrency
        {
            get
            {
                var concurrency = _configuration["AppSettings:MaxUrlConcurrency"];
                var result = int.TryParse(concurrency, out var value) ? value : 15;
                _log.Debug("获取URL并发数配置: {0}", result);
                return result;
            }
        }
        
        /// <summary>
        /// 预估总记录数（用于进度计算）
        /// </summary>
        public static int EstimatedTotalCount
        {
            get
            {
                var totalCount = _configuration["AppSettings:EstimatedTotalCount"];
                var result = int.TryParse(totalCount, out var value) ? value : 5000000;
                _log.Debug("获取预估总记录数配置: {0}", result);
                return result;
            }
        }
        
        /// <summary>
        /// 可信域名列表（这些域名的资源默认为可访问，不需要检测）
        /// </summary>
        public static string[] TrustedDomains
        {
            get
            {
                var section = _configuration.GetSection("AppSettings:TrustedDomains");
                var domains = new List<string>();
                
                foreach (var child in section.GetChildren())
                {
                    if (!string.IsNullOrEmpty(child.Value))
                    {
                        domains.Add(child.Value);
                    }
                }
                
                var result = domains.ToArray();
                _log.Debug("获取可信域名配置: {0}", string.Join(", ", result));
                return result;
            }
        }
    }
}