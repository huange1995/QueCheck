using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using QueContentCheck.Entity;
using QueContentCheck.Services;
using NewLife.Log;

namespace QueContentCheck;

public partial class frmQueCheck : Form
{
    private AbnormalDetectionService _detectionService;
    private CancellationTokenSource _cancellationTokenSource;
    private Stopwatch _stopwatch; // 计时器
    private System.Windows.Forms.Timer _elapsedTimer; // 实时更新耗时的定时器
    private bool _isPaused = false; // 暂停状态标志
    private Task<List<int>> _detectionTask; // 检测任务
    private static readonly ILog _log = XTrace.Log;
    
    public frmQueCheck()
    {
        InitializeComponent();
        InitializeServices();
        
        _log.Info("主窗体初始化完成");
    }
    
    /// <summary>
    /// 实时更新耗时显示的定时器事件
    /// </summary>
    private void OnElapsedTimerTick(object sender, EventArgs e)
    {
        if (_stopwatch != null && _stopwatch.IsRunning)
        {
            var elapsed = _stopwatch.Elapsed;
            
            // 根据耗时长短选择合适的显示格式
            string timeText;
            if (elapsed.TotalHours >= 1)
            {
                timeText = $"耗时：{elapsed:hh\\:mm\\:ss}";
            }
            else if (elapsed.TotalMinutes >= 1)
            {
                timeText = $"耗时：{elapsed:mm\\:ss}";
            }
            else
            {
                timeText = $"耗时：{elapsed.TotalSeconds:F1}秒";
            }
            
            // 如果暂停状态，在时间后添加暂停标识
            if (_isPaused)
            {
                timeText += " (已暂停)";
            }
            
            lblElapsedTime.Text = timeText;
        }
    }
    
    /// <summary>
    /// 初始化服务
    /// </summary>
    private void InitializeServices()
    {
        try
        {            
            _detectionService = new AbnormalDetectionService();
            _cancellationTokenSource = new CancellationTokenSource();
            
            // 初始化实时耗时更新定时器
            _elapsedTimer = new System.Windows.Forms.Timer();
            _elapsedTimer.Interval = 100; // 每100毫秒更新一次
            _elapsedTimer.Tick += OnElapsedTimerTick;
            
            // 订阅进度变化事件
            _detectionService.ProgressChanged += OnProgressChanged;
            
            // 订阅异常试题发现事件
            _detectionService.AbnormalQuestionFound += OnAbnormalQuestionFound;
            
            // 设置默认时间范围为最近7天
            dtpStartTime.Value = DateTime.Now.AddDays(-7);
            dtpEndTime.Value = DateTime.Now;
        }
        catch (Exception ex)
        {
            _log.Error("初始化服务时发生错误: {0}", ex.Message);
            _log.Error("异常堆栈: {0}", ex.StackTrace);
            MessageBox.Show($"初始化服务失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
    /// <summary>
    /// 进度变化事件处理
    /// </summary>
    /// <param name="current">当前进度</param>
    /// <param name="total">总数</param>
    private void OnProgressChanged(int current, int total)
    {
        // 确保在UI线程中更新界面
        if (this.InvokeRequired)
        {
            this.Invoke(new Action<int, int>(OnProgressChanged), current, total);
            return;
        }
        
        // 每1000条记录记录一次进度日志，避免日志过多
        if (current % 1000 == 0 || current == total)
        {
        }
        
        // 更新进度条
        if (total > 0)
        {
            int percentage = (int)((double)current / total * 100);
            progressBar.Value = Math.Min(percentage, 100);
        }
        
        // 更新进度标签
        lblProgress.Text = $"正在检测... ({current}/{total})";
    }
    
    /// <summary>
    /// 时间范围单选按钮状态改变事件
    /// </summary>
    private void rbTimeRange_CheckedChanged(object sender, EventArgs e)
    {
        bool enabled = rbTimeRange.Checked;
        lblStartTime.Enabled = enabled;
        dtpStartTime.Enabled = enabled;
        lblEndTime.Enabled = enabled;
        dtpEndTime.Enabled = enabled;
    }
    
    /// <summary>
    /// 开始检测按钮点击事件
    /// </summary>
    private async void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            
            // 禁用开始按钮，防止重复点击
            btnStart.Enabled = false;
            btnStart.Text = "检测中...";
            btnPause.Enabled = true; // 启用暂停按钮
            _isPaused = false; // 重置暂停状态
            
            // 清空之前的列表
            lstAbnormalQuestions.Items.Clear();
            btnExport.Enabled = false; // 禁用导出按钮
            lblErrorCount.Text = "错题数量：0"; // 重置错题数量显示
            lblElapsedTime.Text = "耗时：--"; // 重置耗时显示
            progressBar.Value = 0;
            lblProgress.Text = "开始检测...";
            
            // 开始计时
            _stopwatch = Stopwatch.StartNew();
            _elapsedTimer.Start(); // 启动实时更新定时器
            
            // 获取检测参数
            bool isFullScan = rbFullScan.Checked;
            DateTime? startTime = isFullScan ? null : dtpStartTime.Value;
            DateTime? endTime = isFullScan ? null : dtpEndTime.Value;
            int startQueId = (int)nudStartQueId.Value; // 获取用户选择的起始试题ID
            
            _log.Info("开始检测 - 模式: {0}, 起始试题ID: {1}", 
                isFullScan ? "全量扫描" : "时间范围", startQueId);
            
            // 执行检测
            _detectionTask = Task.Run(async () =>
            {
                return await _detectionService.GetAbnormalQuestionIdsAsync(startTime, endTime, isFullScan, startQueId);
            });
            
            // 等待检测完成，同时支持暂停
            var abnormalIds = await WaitForDetectionWithPauseSupport(_detectionTask);
            
            // 停止计时
            _stopwatch.Stop();
            _elapsedTimer.Stop(); // 停止实时更新定时器
            
            _log.Info("检测完成，耗时: {0}, 发现异常试题: {1} 个", 
                _stopwatch.Elapsed.ToString(@"hh\:mm\:ss"), 
                abnormalIds?.Count ?? 0);
            
            // 更新UI
            UpdateUIWithResults(abnormalIds);
        }
        catch (Exception ex)
        {
            // 如果发生异常，也要停止计时
            _stopwatch?.Stop();
            _elapsedTimer?.Stop(); // 停止实时更新定时器
            
            _log.Error("检测过程中发生错误: {0}", ex.Message);
            _log.Error("异常堆栈: {0}", ex.StackTrace);
            
            MessageBox.Show($"检测过程中发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // 恢复按钮状态
            btnStart.Enabled = true;
            btnStart.Text = "开始检测";
            btnPause.Enabled = false; // 禁用暂停按钮
            btnPause.Text = "暂停"; // 重置暂停按钮文本
            btnExport.Enabled = lstAbnormalQuestions.Items.Count > 0;
        }
    }
    
    /// <summary>
    /// 更新UI显示检测结果
    /// </summary>
    /// <param name="abnormalIds">异常试题ID列表</param>
    private void UpdateUIWithResults(List<int> abnormalIds)
    {
        // 更新耗时显示
        if (_stopwatch != null)
        {
            var elapsed = _stopwatch.Elapsed;
            if (elapsed.TotalHours >= 1)
            {
                lblElapsedTime.Text = $"耗时：{elapsed.Hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
            }
            else if (elapsed.TotalMinutes >= 1)
            {
                lblElapsedTime.Text = $"耗时：{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
            }
            else
            {
                lblElapsedTime.Text = $"耗时：{elapsed.Seconds}.{elapsed.Milliseconds:D3}秒";
            }
        }
        
        if (abnormalIds == null || abnormalIds.Count == 0)
        {
            lblProgress.Text = "检测完成，未发现异常试题。";
            return;
        }
        
        // 去重并排序
        var uniqueIds = abnormalIds.Distinct().OrderBy(id => id).ToList();
        
        // 更新列表
        lstAbnormalQuestions.Items.Clear();
        foreach (var id in uniqueIds)
        {
            lstAbnormalQuestions.Items.Add(id);
        }
        
        // 更新错题数量显示
        lblErrorCount.Text = $"错题数量：{uniqueIds.Count}";
        
        // 更新进度标签
        lblProgress.Text = $"检测完成，发现 {uniqueIds.Count} 个异常试题。";
        
        // 更新进度条
        progressBar.Value = 100;
    }
    
    /// <summary>
    /// 清空列表按钮点击事件
    /// </summary>
    private void btnClear_Click(object sender, EventArgs e)
    {
        _log.Info("用户点击清空列表按钮");
        
        int itemCount = lstAbnormalQuestions.Items.Count;
        lstAbnormalQuestions.Items.Clear();
        lblErrorCount.Text = "错题数量：0"; // 重置错题数量显示
        lblElapsedTime.Text = "耗时：--"; // 重置耗时显示
        _elapsedTimer?.Stop(); // 停止实时更新定时器
        lblProgress.Text = "列表已清空。";
        progressBar.Value = 0;
        btnExport.Enabled = false;
        
        _log.Info("列表已清空，清除了 {0} 个异常试题记录", itemCount);
    }
    
    /// <summary>
    /// 暂停/继续按钮点击事件
    /// </summary>
    private void btnPause_Click(object sender, EventArgs e)
    {
        if (_isPaused)
        {
            // 当前是暂停状态，点击继续
            _log.Info("用户点击继续检测按钮");
            _isPaused = false;
            btnPause.Text = "暂停";
            _stopwatch?.Start(); // 继续计时
            _detectionService?.ResumeDetection(); // 调用服务的继续方法
            lblProgress.Text = "检测已继续...";
            _log.Info("检测已继续");
        }
        else
        {
            // 当前是运行状态，点击暂停
            _log.Info("用户点击暂停检测按钮");
            _isPaused = true;
            btnPause.Text = "继续";
            _stopwatch?.Stop(); // 暂停计时
            _detectionService?.PauseDetection(); // 调用服务的暂停方法
            lblProgress.Text = "检测已暂停，点击继续按钮恢复检测...";
            _log.Info("检测已暂停");
        }
    }
    
    /// <summary>
    /// 导出异常记录按钮点击事件
    /// </summary>
    private async void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            _log.Info("用户点击导出异常记录按钮");
            
            // 禁用导出按钮
            btnExport.Enabled = false;
            
            // 获取异常ID列表
            var abnormalIds = new List<int>();
            foreach (var item in lstAbnormalQuestions.Items)
            {
                if (int.TryParse(item.ToString(), out int id))
                {
                    abnormalIds.Add(id);
                }
            }
            
            _log.Info("准备导出 {0} 个异常试题记录", abnormalIds.Count);
            
            if (abnormalIds.Count == 0)
            {
                _log.Warn("没有异常记录可导出");
                MessageBox.Show("没有异常记录可导出。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // 显示保存文件对话框
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON文件|*.json",
                Title = "导出异常记录",
                FileName = $"异常试题记录_{DateTime.Now:yyyyMMdd_HHmmss}.json"
            };
            
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                _log.Info("用户选择导出文件路径: {0}", saveFileDialog.FileName);
                
                var success = await AbnormalRecordExportService.ExportToJsonAsync(abnormalIds, saveFileDialog.FileName);
                if (success)
                {
                    _log.Info("异常记录导出成功，文件路径: {0}", saveFileDialog.FileName);
                    MessageBox.Show($"异常记录已成功导出到: {saveFileDialog.FileName}", "导出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _log.Error("异常记录导出失败");
                    MessageBox.Show("导出异常记录失败。", "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _log.Info("用户取消了导出操作");
            }
        }
        catch (Exception ex)
        {
            _log.Error("导出过程中发生错误: {0}", ex.Message);
            _log.Error("异常堆栈: {0}", ex.StackTrace);
            MessageBox.Show($"导出过程中发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnExport.Enabled = true;
        }
    }
    
    /// <summary>
    /// 异常试题发现事件处理
    /// </summary>
    /// <param name="queId">异常试题ID</param>
    private void OnAbnormalQuestionFound(int queId)
    {
        // 确保在UI线程中更新界面
        if (this.InvokeRequired)
        {
            this.Invoke(new Action<int>(OnAbnormalQuestionFound), queId);
            return;
        }
        
        // 检查是否已存在该ID（避免重复添加）
        bool exists = false;
        foreach (var item in lstAbnormalQuestions.Items)
        {
            if (item.ToString() == queId.ToString())
            {
                exists = true;
                break;
            }
        }
        
        // 如果不存在则添加到列表
        if (!exists)
        {
            lstAbnormalQuestions.Items.Add(queId);
            
            // 启用导出按钮
            btnExport.Enabled = true;
            
            // 更新错题数量显示
            lblErrorCount.Text = $"错题数量：{lstAbnormalQuestions.Items.Count}";
            
            // 更新状态标签
            lblProgress.Text = $"正在检测... 已发现 {lstAbnormalQuestions.Items.Count} 个异常试题";
        }
        else
        {
            _log.Debug("试题 ID {0} 已存在于异常列表中，跳过重复添加", queId);
        }
    }
    
    /// <summary>
    /// 等待检测完成
    /// </summary>
    private async Task<List<int>> WaitForDetectionWithPauseSupport(Task<List<int>> detectionTask)
    {
        // 直接等待任务完成，暂停逻辑已在AbnormalDetectionService内部实现
        return await detectionTask;
    }
    
    /// <summary>
    /// 导入错题文件按钮点击事件
    /// </summary>
    private async void btnImportErrQue_Click(object sender, EventArgs e)
    {
        _log.Info("用户点击导入错题文件按钮");
        
        try
        {
            btnImportErrQue.Enabled = false;
            lblProgress.Text = "正在导入错题文件...";
            
            var result = await Task.Run(() => ErrQueImportService.ImportErrQueFiles());
            
            if (result.ErrorCount > 0)
            {
                MessageBox.Show($"导入完成，但有错误：\n成功导入：{result.SuccessCount} 个\n跳过重复：{result.SkippedCount} 个\n错误：{result.ErrorCount} 个\n\n错误信息：{string.Join("\n", result.ErrorMessages)}", 
                    "导入结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show($"导入完成！\n成功导入：{result.SuccessCount} 个\n跳过重复：{result.SkippedCount} 个", 
                    "导入成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            lblProgress.Text = $"错题文件导入完成，成功导入 {result.SuccessCount} 个试题ID";
            _log.Info("错题文件导入完成，成功：{0}，跳过：{1}，错误：{2}", result.SuccessCount, result.SkippedCount, result.ErrorCount);
        }
        catch (Exception ex)
        {
            _log.Error("导入错题文件时发生异常：{0}", ex.Message);
            MessageBox.Show($"导入错题文件时发生错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblProgress.Text = "导入错题文件失败";
        }
        finally
        {
            btnImportErrQue.Enabled = true;
        }
    }
    
    /// <summary>
    /// 窗体关闭事件
    /// </summary>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _log.Info("主窗体开始关闭，正在清理资源");
        
        // 取消订阅事件
        if (_detectionService != null)
        {
            _log.Debug("取消订阅检测服务事件");
            _detectionService.ProgressChanged -= OnProgressChanged;
            _detectionService.AbnormalQuestionFound -= OnAbnormalQuestionFound;
        }
        
        // 释放资源
        _log.Debug("释放检测服务资源");
        _detectionService?.Dispose();
        
        _log.Debug("取消并释放取消令牌源");
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        
        _log.Info("主窗体资源清理完成");
        
        base.OnFormClosed(e);
    }
}