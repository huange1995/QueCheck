namespace QueContentCheck;

partial class frmQueCheck
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 700);
        this.Text = "试题内容异常检测工具";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
        this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1100, 700);
        
        // 初始化控件
        this.InitializeCustomComponents();
    }
    
    /// <summary>
    /// 初始化自定义控件
    /// </summary>
    private void InitializeCustomComponents()
    {
        // 主标题面板
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Size = new System.Drawing.Size(1100, 80);
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        
        // 标题标签
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblTitle.Text = "🔍 试题内容异常检测工具";
        this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);
        this.lblTitle.Size = new System.Drawing.Size(1100, 80);
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        
        // 主内容面板
        this.pnlMain = new System.Windows.Forms.Panel();
        this.pnlMain.Location = new System.Drawing.Point(20, 100);
        this.pnlMain.Size = new System.Drawing.Size(1060, 580);
        this.pnlMain.BackColor = System.Drawing.Color.White;
        this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | 
                              System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        
        // 检测模式选择组
        this.grpDetectionMode = new System.Windows.Forms.GroupBox();
        this.grpDetectionMode.Text = "📋 检测模式";
        this.grpDetectionMode.Location = new System.Drawing.Point(20, 20);
        this.grpDetectionMode.Size = new System.Drawing.Size(1020, 120);
        this.grpDetectionMode.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpDetectionMode.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        this.grpDetectionMode.BackColor = System.Drawing.Color.FromArgb(250, 251, 252);
        
        // 全量检测单选按钮
        this.rbFullScan = new System.Windows.Forms.RadioButton();
        this.rbFullScan.Text = "🔄 全量检测";
        this.rbFullScan.Location = new System.Drawing.Point(30, 35);
        this.rbFullScan.Size = new System.Drawing.Size(120, 30);
        this.rbFullScan.Checked = true;
        this.rbFullScan.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.rbFullScan.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        
        // 按时间范围检测单选按钮
        this.rbTimeRange = new System.Windows.Forms.RadioButton();
        this.rbTimeRange.Text = "📅 按时间范围检测";
        this.rbTimeRange.Location = new System.Drawing.Point(30, 70);
        this.rbTimeRange.Size = new System.Drawing.Size(150, 30);
        this.rbTimeRange.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.rbTimeRange.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        
        // 开始时间标签和选择器
        this.lblStartTime = new System.Windows.Forms.Label();
        this.lblStartTime.Text = "开始时间：";
        this.lblStartTime.Location = new System.Drawing.Point(200, 75);
        this.lblStartTime.Size = new System.Drawing.Size(80, 25);
        this.lblStartTime.Enabled = false;
        this.lblStartTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.lblStartTime.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
        
        this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
        this.dtpStartTime.Location = new System.Drawing.Point(280, 72);
        this.dtpStartTime.Size = new System.Drawing.Size(180, 25);
        this.dtpStartTime.Enabled = false;
        this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpStartTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        this.dtpStartTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        
        // 结束时间标签和选择器
        this.lblEndTime = new System.Windows.Forms.Label();
        this.lblEndTime.Text = "结束时间：";
        this.lblEndTime.Location = new System.Drawing.Point(480, 75);
        this.lblEndTime.Size = new System.Drawing.Size(80, 25);
        this.lblEndTime.Enabled = false;
        this.lblEndTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.lblEndTime.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
        
        this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
        this.dtpEndTime.Location = new System.Drawing.Point(560, 72);
        this.dtpEndTime.Size = new System.Drawing.Size(180, 25);
        this.dtpEndTime.Enabled = false;
        this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpEndTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
        this.dtpEndTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        
        // 起始试题ID标签和输入框
        this.lblStartQueId = new System.Windows.Forms.Label();
        this.lblStartQueId.Text = "起始试题ID：";
        this.lblStartQueId.Location = new System.Drawing.Point(200, 40);
        this.lblStartQueId.Size = new System.Drawing.Size(80, 25);
        this.lblStartQueId.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.lblStartQueId.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        
        this.nudStartQueId = new System.Windows.Forms.NumericUpDown();
        this.nudStartQueId.Location = new System.Drawing.Point(280, 37);
        this.nudStartQueId.Size = new System.Drawing.Size(80, 25);
        this.nudStartQueId.Minimum = 1;
        this.nudStartQueId.Maximum = 999999999;
        this.nudStartQueId.Value = 1;
        this.nudStartQueId.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        
        this.lblQueIdHint = new System.Windows.Forms.Label();
        this.lblQueIdHint.Text = "(0表示从最小ID开始)";
        this.lblQueIdHint.Location = new System.Drawing.Point(370, 40);
        this.lblQueIdHint.Size = new System.Drawing.Size(130, 25);
        this.lblQueIdHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8F);
        this.lblQueIdHint.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
        
        // 开始检测按钮
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStart.Text = "▶ 开始检测";
        this.btnStart.Location = new System.Drawing.Point(780, 35);
        this.btnStart.Size = new System.Drawing.Size(120, 45);
        this.btnStart.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
        this.btnStart.ForeColor = System.Drawing.Color.White;
        this.btnStart.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnStart.FlatAppearance.BorderSize = 0;
        this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
        
        // 暂停按钮
        this.btnPause = new System.Windows.Forms.Button();
        this.btnPause.Text = "⏸ 暂停";
        this.btnPause.Location = new System.Drawing.Point(910, 35);
        this.btnPause.Size = new System.Drawing.Size(90, 45);
        this.btnPause.Enabled = false;
        this.btnPause.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
        this.btnPause.ForeColor = System.Drawing.Color.White;
        this.btnPause.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPause.FlatAppearance.BorderSize = 0;
        this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
        
        // 进度信息面板
        this.pnlProgress = new System.Windows.Forms.Panel();
        this.pnlProgress.Location = new System.Drawing.Point(20, 160);
        this.pnlProgress.Size = new System.Drawing.Size(1020, 100);
        this.pnlProgress.BackColor = System.Drawing.Color.FromArgb(250, 251, 252);
        
        // 进度条
        this.progressBar = new System.Windows.Forms.ProgressBar();
        this.progressBar.Location = new System.Drawing.Point(20, 20);
        this.progressBar.Size = new System.Drawing.Size(980, 25);
        this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
        this.progressBar.Minimum = 0;
        this.progressBar.Maximum = 100;
        this.progressBar.Value = 0;
        
        // 进度标签
        this.lblProgress = new System.Windows.Forms.Label();
        this.lblProgress.Text = "✅ 准备就绪";
        this.lblProgress.Location = new System.Drawing.Point(20, 55);
        this.lblProgress.Size = new System.Drawing.Size(400, 25);
        this.lblProgress.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
        this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        
        // 错题数量显示标签
        this.lblErrorCount = new System.Windows.Forms.Label();
        this.lblErrorCount.Text = "❌ 错题数量：0";
        this.lblErrorCount.Location = new System.Drawing.Point(450, 55);
        this.lblErrorCount.Size = new System.Drawing.Size(150, 25);
        this.lblErrorCount.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
        this.lblErrorCount.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
        
        // 耗时显示标签
        this.lblElapsedTime = new System.Windows.Forms.Label();
        this.lblElapsedTime.Text = "⏱ 耗时：--";
        this.lblElapsedTime.Location = new System.Drawing.Point(620, 55);
        this.lblElapsedTime.Size = new System.Drawing.Size(150, 25);
        this.lblElapsedTime.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.lblElapsedTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
        
        // 异常试题面板
        this.pnlResults = new System.Windows.Forms.Panel();
        this.pnlResults.Location = new System.Drawing.Point(20, 280);
        this.pnlResults.Size = new System.Drawing.Size(1020, 250);
        this.pnlResults.BackColor = System.Drawing.Color.White;
        
        // 异常试题标签
        this.lblAbnormalList = new System.Windows.Forms.Label();
        this.lblAbnormalList.Text = "📋 异常试题ID列表";
        this.lblAbnormalList.Location = new System.Drawing.Point(0, 0);
        this.lblAbnormalList.Size = new System.Drawing.Size(200, 30);
        this.lblAbnormalList.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblAbnormalList.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
        
        // 异常试题列表
        this.lstAbnormalQuestions = new System.Windows.Forms.ListBox();
        this.lstAbnormalQuestions.Location = new System.Drawing.Point(0, 35);
        this.lstAbnormalQuestions.Size = new System.Drawing.Size(1020, 215);
        this.lstAbnormalQuestions.Font = new System.Drawing.Font("Consolas", 9F);
        this.lstAbnormalQuestions.BackColor = System.Drawing.Color.FromArgb(253, 254, 255);
        this.lstAbnormalQuestions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        
        // 操作按钮面板
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.pnlButtons.Location = new System.Drawing.Point(20, 540);
        this.pnlButtons.Size = new System.Drawing.Size(1020, 50);
        this.pnlButtons.BackColor = System.Drawing.Color.White;
        
        // 导入错题按钮
        this.btnImportErrQue = new System.Windows.Forms.Button();
        this.btnImportErrQue.Text = "📥 导入错题文件";
        this.btnImportErrQue.Location = new System.Drawing.Point(600, 10);
        this.btnImportErrQue.Size = new System.Drawing.Size(140, 35);
        this.btnImportErrQue.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
        this.btnImportErrQue.ForeColor = System.Drawing.Color.White;
        this.btnImportErrQue.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnImportErrQue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImportErrQue.FlatAppearance.BorderSize = 0;
        this.btnImportErrQue.Cursor = System.Windows.Forms.Cursors.Hand;
        
        // 清空按钮
        this.btnClear = new System.Windows.Forms.Button();
        this.btnClear.Text = "🗑 清空列表";
        this.btnClear.Location = new System.Drawing.Point(750, 10);
        this.btnClear.Size = new System.Drawing.Size(120, 35);
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        
        // 导出按钮
        this.btnExport = new System.Windows.Forms.Button();
        this.btnExport.Text = "📤 导出异常记录";
        this.btnExport.Location = new System.Drawing.Point(880, 10);
        this.btnExport.Size = new System.Drawing.Size(140, 35);
        this.btnExport.Enabled = false;
        this.btnExport.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
        this.btnExport.ForeColor = System.Drawing.Color.White;
        this.btnExport.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExport.FlatAppearance.BorderSize = 0;
        this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        
        // 添加控件到面板
        this.pnlHeader.Controls.Add(this.lblTitle);
        
        this.grpDetectionMode.Controls.Add(this.rbFullScan);
        this.grpDetectionMode.Controls.Add(this.rbTimeRange);
        this.grpDetectionMode.Controls.Add(this.lblStartQueId);
        this.grpDetectionMode.Controls.Add(this.nudStartQueId);
        this.grpDetectionMode.Controls.Add(this.lblQueIdHint);
        this.grpDetectionMode.Controls.Add(this.lblStartTime);
        this.grpDetectionMode.Controls.Add(this.dtpStartTime);
        this.grpDetectionMode.Controls.Add(this.lblEndTime);
        this.grpDetectionMode.Controls.Add(this.dtpEndTime);
        this.grpDetectionMode.Controls.Add(this.btnStart);
        this.grpDetectionMode.Controls.Add(this.btnPause);
        
        this.pnlProgress.Controls.Add(this.progressBar);
        this.pnlProgress.Controls.Add(this.lblProgress);
        this.pnlProgress.Controls.Add(this.lblErrorCount);
        this.pnlProgress.Controls.Add(this.lblElapsedTime);
        
        this.pnlResults.Controls.Add(this.lblAbnormalList);
        this.pnlResults.Controls.Add(this.lstAbnormalQuestions);
        
        this.pnlButtons.Controls.Add(this.btnImportErrQue);
        this.pnlButtons.Controls.Add(this.btnClear);
        this.pnlButtons.Controls.Add(this.btnExport);
        
        this.pnlMain.Controls.Add(this.grpDetectionMode);
        this.pnlMain.Controls.Add(this.pnlProgress);
        this.pnlMain.Controls.Add(this.pnlResults);
        this.pnlMain.Controls.Add(this.pnlButtons);
        
        // 添加控件到窗体
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlMain);
        
        // 注册事件
        this.rbTimeRange.CheckedChanged += new System.EventHandler(this.rbTimeRange_CheckedChanged);
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
        this.btnImportErrQue.Click += new System.EventHandler(this.btnImportErrQue_Click);
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
    }

    #endregion
    
    // 控件声明
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.Panel pnlProgress;
    private System.Windows.Forms.Panel pnlResults;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.GroupBox grpDetectionMode;
    private System.Windows.Forms.RadioButton rbFullScan;
    private System.Windows.Forms.RadioButton rbTimeRange;
    private System.Windows.Forms.Label lblStartTime;
    private System.Windows.Forms.DateTimePicker dtpStartTime;
    private System.Windows.Forms.Label lblEndTime;
    private System.Windows.Forms.DateTimePicker dtpEndTime;
    private System.Windows.Forms.Label lblStartQueId;
    private System.Windows.Forms.NumericUpDown nudStartQueId;
    private System.Windows.Forms.Label lblQueIdHint;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnPause;
    private System.Windows.Forms.ProgressBar progressBar;
    private System.Windows.Forms.Label lblProgress;
    private System.Windows.Forms.ListBox lstAbnormalQuestions;
    private System.Windows.Forms.Label lblAbnormalList;
    private System.Windows.Forms.Label lblErrorCount;
    private System.Windows.Forms.Label lblElapsedTime;
    private System.Windows.Forms.Button btnImportErrQue;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Button btnClear;
}