using System;
using System.Configuration;
using System.IO;
using Microsoft.Extensions.Configuration;
using XCode;
using XCode.DataAccessLayer; // 添加正确的引用
using NewLife.Log;

namespace QueContentCheck.Services
{
    /// <summary>
    /// 数据库配置服务
    /// </summary>
    public static class DatabaseConfigService
    {
        private static readonly ILog _log = XTrace.Log;
        
        /// <summary>
        /// 配置数据库连接
        /// </summary>
        public static void ConfigureDatabase()
        {
            try
            {
                _log.Info("开始配置数据库连接");
                
                // 构建配置
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                
                var configuration = builder.Build();
                
                // 从配置中读取连接字符串
                var connectionString = configuration.GetConnectionString("QueDB");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    _log.Info("找到数据库连接字符串，配置MySQL连接");
                    _log.Debug("连接字符串: {0}", connectionString.Replace("password=", "password=***"));
                    
                    // 配置NewLife.XCode连接字符串
                    DAL.AddConnStr("QueDB", connectionString, null, "MySql");
                    
                    _log.Info("MySQL数据库连接配置完成");
                }
                else
                {
                    // 如果没有配置连接字符串，使用默认的SQLite连接
                    _log.Warn("未找到数据库连接字符串，使用默认SQLite连接");
                }
            }
            catch (Exception ex)
            {
                _log.Error("配置数据库连接时发生错误: {0}", ex.Message);
                _log.Error("异常堆栈: {0}", ex.StackTrace);
                _log.Warn("将使用默认的SQLite连接");
                // 使用默认的SQLite连接
            }
        }
    }
}