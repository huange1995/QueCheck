using QueContentCheck.Services;

namespace QueContentCheck;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // 初始化应用配置
        AppSettingsService.Initialize();
        
        // 配置数据库连接
        DatabaseConfigService.ConfigureDatabase();
        
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new frmQueCheck());
    }    
}