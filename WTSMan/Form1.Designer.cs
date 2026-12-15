namespace WTSMan
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.picHeaderIcon = new System.Windows.Forms.PictureBox();
            this.labelClock = new System.Windows.Forms.Label();
            this.labelSessionBadge = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpSession = new System.Windows.Forms.GroupBox();
            this.btnForceLogOff = new System.Windows.Forms.Button();
            this.btnRestartExplorer = new System.Windows.Forms.Button();
            this.btnShutdown = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.LogOffButton = new System.Windows.Forms.Button();
            this.btnLock = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.grpTools = new System.Windows.Forms.GroupBox();
            this.lblQuickRunHint = new System.Windows.Forms.Label();
            this.btnFlushDns = new System.Windows.Forms.Button();
            this.btnRdpClip = new System.Windows.Forms.Button();
            this.btnSysProps = new System.Windows.Forms.Button();
            this.btnNetConn = new System.Windows.Forms.Button();
            this.btnCompMgmt = new System.Windows.Forms.Button();
            this.btnDevMgmt = new System.Windows.Forms.Button();
            this.btnEventVwr = new System.Windows.Forms.Button();
            this.btnRegedit = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnPowerShell = new System.Windows.Forms.Button();
            this.btnCmd = new System.Windows.Forms.Button();
            this.btnTaskMgr = new System.Windows.Forms.Button();
            this.btnQuickRun = new System.Windows.Forms.Button();
            this.txtQuickRun = new System.Windows.Forms.TextBox();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.btnCopyInfo = new System.Windows.Forms.Button();
            this.lblUptime = new System.Windows.Forms.Label();
            this.lblUptimeKey = new System.Windows.Forms.Label();
            this.lblDiskVal = new System.Windows.Forms.Label();
            this.pbDisk = new System.Windows.Forms.ProgressBar();
            this.lblDiskKey = new System.Windows.Forms.Label();
            this.lblMemoryVal = new System.Windows.Forms.Label();
            this.pbMemory = new System.Windows.Forms.ProgressBar();
            this.lblMemoryKey = new System.Windows.Forms.Label();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.lblDisplayKey = new System.Windows.Forms.Label();
            this.lblRdpClient = new System.Windows.Forms.Label();
            this.lblRdpClientKey = new System.Windows.Forms.Label();
            this.lblLocalIp = new System.Windows.Forms.Label();
            this.lblLocalIpKey = new System.Windows.Forms.Label();
            this.lblHostOs = new System.Windows.Forms.Label();
            this.lblHostOsKey = new System.Windows.Forms.Label();
            this.grpSessions = new System.Windows.Forms.GroupBox();
            this.btnRefreshSessions = new System.Windows.Forms.Button();
            this.lblSessCount = new System.Windows.Forms.Label();
            this.btnSessLogoff = new System.Windows.Forms.Button();
            this.btnSessDisconnect = new System.Windows.Forms.Button();
            this.lvSessions = new System.Windows.Forms.ListView();
            this.colId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUser = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colState = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chkTopMost = new System.Windows.Forms.CheckBox();
            this.btnMinimizeToTray = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusSession = new System.Windows.Forms.ToolStripStatusLabel();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.trayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).BeginInit();
            this.grpSession.SuspendLayout();
            this.grpTools.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.grpSessions.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.picHeaderIcon);
            this.panelHeader.Controls.Add(this.labelClock);
            this.panelHeader.Controls.Add(this.labelSessionBadge);
            this.panelHeader.Controls.Add(this.label2);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(800, 64);
            this.panelHeader.TabIndex = 0;
            // 
            // picHeaderIcon
            // 
            this.picHeaderIcon.BackColor = System.Drawing.Color.Transparent;
            this.picHeaderIcon.Location = new System.Drawing.Point(16, 16);
            this.picHeaderIcon.Name = "picHeaderIcon";
            this.picHeaderIcon.Size = new System.Drawing.Size(32, 32);
            this.picHeaderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picHeaderIcon.TabIndex = 4;
            this.picHeaderIcon.TabStop = false;
            // 
            // labelClock
            // 
            this.labelClock.BackColor = System.Drawing.Color.Transparent;
            this.labelClock.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.labelClock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(100)))), ((int)(((byte)(118)))));
            this.labelClock.Location = new System.Drawing.Point(530, 36);
            this.labelClock.Name = "labelClock";
            this.labelClock.Size = new System.Drawing.Size(254, 18);
            this.labelClock.TabIndex = 3;
            this.labelClock.Text = "00:00:00";
            this.labelClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelSessionBadge
            // 
            this.labelSessionBadge.BackColor = System.Drawing.Color.Transparent;
            this.labelSessionBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.labelSessionBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(153)))));
            this.labelSessionBadge.Location = new System.Drawing.Point(614, 14);
            this.labelSessionBadge.Name = "labelSessionBadge";
            this.labelSessionBadge.Size = new System.Drawing.Size(170, 18);
            this.labelSessionBadge.TabIndex = 2;
            this.labelSessionBadge.Text = "Remote Desktop Session";
            this.labelSessionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(80)))), ((int)(((byte)(96)))));
            this.label2.Location = new System.Drawing.Point(58, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Please Wait...";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Regular);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(153)))));
            this.label1.Location = new System.Drawing.Point(56, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Terminal Services Manager";
            // 
            // grpSession
            // 
            this.grpSession.Controls.Add(this.btnForceLogOff);
            this.grpSession.Controls.Add(this.btnRestartExplorer);
            this.grpSession.Controls.Add(this.btnShutdown);
            this.grpSession.Controls.Add(this.btnRestart);
            this.grpSession.Controls.Add(this.LogOffButton);
            this.grpSession.Controls.Add(this.btnLock);
            this.grpSession.Controls.Add(this.btnDisconnect);
            this.grpSession.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpSession.Location = new System.Drawing.Point(14, 76);
            this.grpSession.Name = "grpSession";
            this.grpSession.Size = new System.Drawing.Size(380, 144);
            this.grpSession.TabIndex = 1;
            this.grpSession.TabStop = false;
            this.grpSession.Text = "Session and Power";
            // 
            // btnForceLogOff
            // 
            this.btnForceLogOff.Location = new System.Drawing.Point(12, 102);
            this.btnForceLogOff.Name = "btnForceLogOff";
            this.btnForceLogOff.Size = new System.Drawing.Size(354, 28);
            this.btnForceLogOff.TabIndex = 6;
            this.btnForceLogOff.Text = "Force Log Off Immediately (Skip Save Prompts)";
            this.btnForceLogOff.UseVisualStyleBackColor = true;
            this.btnForceLogOff.Click += new System.EventHandler(this.btnForceLogOff_Click);
            // 
            // btnRestartExplorer
            // 
            this.btnRestartExplorer.Location = new System.Drawing.Point(252, 64);
            this.btnRestartExplorer.Name = "btnRestartExplorer";
            this.btnRestartExplorer.Size = new System.Drawing.Size(114, 30);
            this.btnRestartExplorer.TabIndex = 5;
            this.btnRestartExplorer.Text = "Restart Explorer";
            this.btnRestartExplorer.UseVisualStyleBackColor = true;
            this.btnRestartExplorer.Click += new System.EventHandler(this.btnRestartExplorer_Click);
            // 
            // btnShutdown
            // 
            this.btnShutdown.Location = new System.Drawing.Point(132, 64);
            this.btnShutdown.Name = "btnShutdown";
            this.btnShutdown.Size = new System.Drawing.Size(114, 30);
            this.btnShutdown.TabIndex = 4;
            this.btnShutdown.Text = "Shut Down...";
            this.btnShutdown.UseVisualStyleBackColor = true;
            this.btnShutdown.Click += new System.EventHandler(this.btnShutdown_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.Location = new System.Drawing.Point(12, 64);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(114, 30);
            this.btnRestart.TabIndex = 3;
            this.btnRestart.Text = "Restart PC...";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // LogOffButton
            // 
            this.LogOffButton.Location = new System.Drawing.Point(252, 26);
            this.LogOffButton.Name = "LogOffButton";
            this.LogOffButton.Size = new System.Drawing.Size(114, 30);
            this.LogOffButton.TabIndex = 2;
            this.LogOffButton.Text = "Log Off...";
            this.LogOffButton.UseVisualStyleBackColor = true;
            this.LogOffButton.Click += new System.EventHandler(this.LogOffButton_Click);
            // 
            // btnLock
            // 
            this.btnLock.Location = new System.Drawing.Point(132, 26);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new System.Drawing.Size(114, 30);
            this.btnLock.TabIndex = 1;
            this.btnLock.Text = "Lock";
            this.btnLock.UseVisualStyleBackColor = true;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.Location = new System.Drawing.Point(12, 26);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(114, 30);
            this.btnDisconnect.TabIndex = 0;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // grpTools
            // 
            this.grpTools.Controls.Add(this.lblQuickRunHint);
            this.grpTools.Controls.Add(this.btnFlushDns);
            this.grpTools.Controls.Add(this.btnRdpClip);
            this.grpTools.Controls.Add(this.btnSysProps);
            this.grpTools.Controls.Add(this.btnNetConn);
            this.grpTools.Controls.Add(this.btnCompMgmt);
            this.grpTools.Controls.Add(this.btnDevMgmt);
            this.grpTools.Controls.Add(this.btnEventVwr);
            this.grpTools.Controls.Add(this.btnRegedit);
            this.grpTools.Controls.Add(this.btnServices);
            this.grpTools.Controls.Add(this.btnPowerShell);
            this.grpTools.Controls.Add(this.btnCmd);
            this.grpTools.Controls.Add(this.btnTaskMgr);
            this.grpTools.Controls.Add(this.btnQuickRun);
            this.grpTools.Controls.Add(this.txtQuickRun);
            this.grpTools.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpTools.Location = new System.Drawing.Point(14, 228);
            this.grpTools.Name = "grpTools";
            this.grpTools.Size = new System.Drawing.Size(380, 264);
            this.grpTools.TabIndex = 2;
            this.grpTools.TabStop = false;
            this.grpTools.Text = "Administrative Tools && Quick Launch";
            // 
            // lblQuickRunHint
            // 
            this.lblQuickRunHint.AutoSize = true;
            this.lblQuickRunHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblQuickRunHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblQuickRunHint.Location = new System.Drawing.Point(12, 234);
            this.lblQuickRunHint.Name = "lblQuickRunHint";
            this.lblQuickRunHint.Size = new System.Drawing.Size(316, 13);
            this.lblQuickRunHint.TabIndex = 14;
            this.lblQuickRunHint.Text = "Tip: Type a program, .msc snap-in, or folder path above and press Enter.";
            // 
            // btnFlushDns
            // 
            this.btnFlushDns.Location = new System.Drawing.Point(252, 186);
            this.btnFlushDns.Name = "btnFlushDns";
            this.btnFlushDns.Size = new System.Drawing.Size(114, 32);
            this.btnFlushDns.TabIndex = 13;
            this.btnFlushDns.Text = "Flush DNS";
            this.btnFlushDns.UseVisualStyleBackColor = true;
            this.btnFlushDns.Click += new System.EventHandler(this.btnFlushDns_Click);
            // 
            // btnRdpClip
            // 
            this.btnRdpClip.Location = new System.Drawing.Point(132, 186);
            this.btnRdpClip.Name = "btnRdpClip";
            this.btnRdpClip.Size = new System.Drawing.Size(114, 32);
            this.btnRdpClip.TabIndex = 12;
            this.btnRdpClip.Text = "Restart rdpclip";
            this.btnRdpClip.UseVisualStyleBackColor = true;
            this.btnRdpClip.Click += new System.EventHandler(this.btnRdpClip_Click);
            // 
            // btnSysProps
            // 
            this.btnSysProps.Location = new System.Drawing.Point(12, 186);
            this.btnSysProps.Name = "btnSysProps";
            this.btnSysProps.Size = new System.Drawing.Size(114, 32);
            this.btnSysProps.TabIndex = 11;
            this.btnSysProps.Text = "System Props";
            this.btnSysProps.UseVisualStyleBackColor = true;
            this.btnSysProps.Click += new System.EventHandler(this.btnSysProps_Click);
            // 
            // btnNetConn
            // 
            this.btnNetConn.Location = new System.Drawing.Point(252, 146);
            this.btnNetConn.Name = "btnNetConn";
            this.btnNetConn.Size = new System.Drawing.Size(114, 32);
            this.btnNetConn.TabIndex = 10;
            this.btnNetConn.Text = "Network Conn.";
            this.btnNetConn.UseVisualStyleBackColor = true;
            this.btnNetConn.Click += new System.EventHandler(this.btnNetConn_Click);
            // 
            // btnCompMgmt
            // 
            this.btnCompMgmt.Location = new System.Drawing.Point(132, 146);
            this.btnCompMgmt.Name = "btnCompMgmt";
            this.btnCompMgmt.Size = new System.Drawing.Size(114, 32);
            this.btnCompMgmt.TabIndex = 9;
            this.btnCompMgmt.Text = "Computer Mgmt";
            this.btnCompMgmt.UseVisualStyleBackColor = true;
            this.btnCompMgmt.Click += new System.EventHandler(this.btnCompMgmt_Click);
            // 
            // btnDevMgmt
            // 
            this.btnDevMgmt.Location = new System.Drawing.Point(12, 146);
            this.btnDevMgmt.Name = "btnDevMgmt";
            this.btnDevMgmt.Size = new System.Drawing.Size(114, 32);
            this.btnDevMgmt.TabIndex = 8;
            this.btnDevMgmt.Text = "Device Manager";
            this.btnDevMgmt.UseVisualStyleBackColor = true;
            this.btnDevMgmt.Click += new System.EventHandler(this.btnDevMgmt_Click);
            // 
            // btnEventVwr
            // 
            this.btnEventVwr.Location = new System.Drawing.Point(252, 106);
            this.btnEventVwr.Name = "btnEventVwr";
            this.btnEventVwr.Size = new System.Drawing.Size(114, 32);
            this.btnEventVwr.TabIndex = 7;
            this.btnEventVwr.Text = "Event Viewer";
            this.btnEventVwr.UseVisualStyleBackColor = true;
            this.btnEventVwr.Click += new System.EventHandler(this.btnEventVwr_Click);
            // 
            // btnRegedit
            // 
            this.btnRegedit.Location = new System.Drawing.Point(132, 106);
            this.btnRegedit.Name = "btnRegedit";
            this.btnRegedit.Size = new System.Drawing.Size(114, 32);
            this.btnRegedit.TabIndex = 6;
            this.btnRegedit.Text = "Registry Editor";
            this.btnRegedit.UseVisualStyleBackColor = true;
            this.btnRegedit.Click += new System.EventHandler(this.btnRegedit_Click);
            // 
            // btnServices
            // 
            this.btnServices.Location = new System.Drawing.Point(12, 106);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(114, 32);
            this.btnServices.TabIndex = 5;
            this.btnServices.Text = "Services";
            this.btnServices.UseVisualStyleBackColor = true;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnPowerShell
            // 
            this.btnPowerShell.Location = new System.Drawing.Point(252, 66);
            this.btnPowerShell.Name = "btnPowerShell";
            this.btnPowerShell.Size = new System.Drawing.Size(114, 32);
            this.btnPowerShell.TabIndex = 4;
            this.btnPowerShell.Text = "PowerShell";
            this.btnPowerShell.UseVisualStyleBackColor = true;
            this.btnPowerShell.Click += new System.EventHandler(this.btnPowerShell_Click);
            // 
            // btnCmd
            // 
            this.btnCmd.Location = new System.Drawing.Point(132, 66);
            this.btnCmd.Name = "btnCmd";
            this.btnCmd.Size = new System.Drawing.Size(114, 32);
            this.btnCmd.TabIndex = 3;
            this.btnCmd.Text = "Command Prompt";
            this.btnCmd.UseVisualStyleBackColor = true;
            this.btnCmd.Click += new System.EventHandler(this.btnCmd_Click);
            // 
            // btnTaskMgr
            // 
            this.btnTaskMgr.Location = new System.Drawing.Point(12, 66);
            this.btnTaskMgr.Name = "btnTaskMgr";
            this.btnTaskMgr.Size = new System.Drawing.Size(114, 32);
            this.btnTaskMgr.TabIndex = 2;
            this.btnTaskMgr.Text = "Task Manager";
            this.btnTaskMgr.UseVisualStyleBackColor = true;
            this.btnTaskMgr.Click += new System.EventHandler(this.btnTaskMgr_Click);
            // 
            // btnQuickRun
            // 
            this.btnQuickRun.Location = new System.Drawing.Point(294, 25);
            this.btnQuickRun.Name = "btnQuickRun";
            this.btnQuickRun.Size = new System.Drawing.Size(72, 25);
            this.btnQuickRun.TabIndex = 1;
            this.btnQuickRun.Text = "Run";
            this.btnQuickRun.UseVisualStyleBackColor = true;
            this.btnQuickRun.Click += new System.EventHandler(this.btnQuickRun_Click);
            // 
            // txtQuickRun
            // 
            this.txtQuickRun.Location = new System.Drawing.Point(12, 26);
            this.txtQuickRun.Name = "txtQuickRun";
            this.txtQuickRun.Size = new System.Drawing.Size(276, 23);
            this.txtQuickRun.TabIndex = 0;
            this.txtQuickRun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQuickRun_KeyDown);
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.btnCopyInfo);
            this.grpInfo.Controls.Add(this.lblUptime);
            this.grpInfo.Controls.Add(this.lblUptimeKey);
            this.grpInfo.Controls.Add(this.lblDiskVal);
            this.grpInfo.Controls.Add(this.pbDisk);
            this.grpInfo.Controls.Add(this.lblDiskKey);
            this.grpInfo.Controls.Add(this.lblMemoryVal);
            this.grpInfo.Controls.Add(this.pbMemory);
            this.grpInfo.Controls.Add(this.lblMemoryKey);
            this.grpInfo.Controls.Add(this.lblDisplay);
            this.grpInfo.Controls.Add(this.lblDisplayKey);
            this.grpInfo.Controls.Add(this.lblRdpClient);
            this.grpInfo.Controls.Add(this.lblRdpClientKey);
            this.grpInfo.Controls.Add(this.lblLocalIp);
            this.grpInfo.Controls.Add(this.lblLocalIpKey);
            this.grpInfo.Controls.Add(this.lblHostOs);
            this.grpInfo.Controls.Add(this.lblHostOsKey);
            this.grpInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpInfo.Location = new System.Drawing.Point(406, 76);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(380, 204);
            this.grpInfo.TabIndex = 3;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "System && RDP Diagnostics";
            // 
            // btnCopyInfo
            // 
            this.btnCopyInfo.Location = new System.Drawing.Point(286, 162);
            this.btnCopyInfo.Name = "btnCopyInfo";
            this.btnCopyInfo.Size = new System.Drawing.Size(82, 26);
            this.btnCopyInfo.TabIndex = 16;
            this.btnCopyInfo.Text = "Copy Info";
            this.btnCopyInfo.UseVisualStyleBackColor = true;
            this.btnCopyInfo.Click += new System.EventHandler(this.btnCopyInfo_Click);
            // 
            // lblUptime
            // 
            this.lblUptime.Location = new System.Drawing.Point(108, 166);
            this.lblUptime.Name = "lblUptime";
            this.lblUptime.Size = new System.Drawing.Size(172, 16);
            this.lblUptime.TabIndex = 15;
            this.lblUptime.Text = "-";
            // 
            // lblUptimeKey
            // 
            this.lblUptimeKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblUptimeKey.Location = new System.Drawing.Point(12, 166);
            this.lblUptimeKey.Name = "lblUptimeKey";
            this.lblUptimeKey.Size = new System.Drawing.Size(92, 16);
            this.lblUptimeKey.TabIndex = 14;
            this.lblUptimeKey.Text = "System Uptime:";
            // 
            // lblDiskVal
            // 
            this.lblDiskVal.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblDiskVal.Location = new System.Drawing.Point(246, 139);
            this.lblDiskVal.Name = "lblDiskVal";
            this.lblDiskVal.Size = new System.Drawing.Size(122, 16);
            this.lblDiskVal.TabIndex = 13;
            this.lblDiskVal.Text = "-";
            this.lblDiskVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pbDisk
            // 
            this.pbDisk.Location = new System.Drawing.Point(108, 140);
            this.pbDisk.Name = "pbDisk";
            this.pbDisk.Size = new System.Drawing.Size(134, 15);
            this.pbDisk.TabIndex = 12;
            // 
            // lblDiskKey
            // 
            this.lblDiskKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDiskKey.Location = new System.Drawing.Point(12, 139);
            this.lblDiskKey.Name = "lblDiskKey";
            this.lblDiskKey.Size = new System.Drawing.Size(92, 16);
            this.lblDiskKey.TabIndex = 11;
            this.lblDiskKey.Text = "System Disk:";
            // 
            // lblMemoryVal
            // 
            this.lblMemoryVal.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMemoryVal.Location = new System.Drawing.Point(246, 113);
            this.lblMemoryVal.Name = "lblMemoryVal";
            this.lblMemoryVal.Size = new System.Drawing.Size(122, 16);
            this.lblMemoryVal.TabIndex = 10;
            this.lblMemoryVal.Text = "-";
            this.lblMemoryVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pbMemory
            // 
            this.pbMemory.Location = new System.Drawing.Point(108, 114);
            this.pbMemory.Name = "pbMemory";
            this.pbMemory.Size = new System.Drawing.Size(134, 15);
            this.pbMemory.TabIndex = 9;
            // 
            // lblMemoryKey
            // 
            this.lblMemoryKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblMemoryKey.Location = new System.Drawing.Point(12, 113);
            this.lblMemoryKey.Name = "lblMemoryKey";
            this.lblMemoryKey.Size = new System.Drawing.Size(92, 16);
            this.lblMemoryKey.TabIndex = 8;
            this.lblMemoryKey.Text = "Memory Used:";
            // 
            // lblDisplay
            // 
            this.lblDisplay.Location = new System.Drawing.Point(108, 90);
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.Size = new System.Drawing.Size(260, 16);
            this.lblDisplay.TabIndex = 7;
            this.lblDisplay.Text = "-";
            // 
            // lblDisplayKey
            // 
            this.lblDisplayKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDisplayKey.Location = new System.Drawing.Point(12, 90);
            this.lblDisplayKey.Name = "lblDisplayKey";
            this.lblDisplayKey.Size = new System.Drawing.Size(92, 16);
            this.lblDisplayKey.TabIndex = 6;
            this.lblDisplayKey.Text = "Display / ID:";
            // 
            // lblRdpClient
            // 
            this.lblRdpClient.Location = new System.Drawing.Point(108, 68);
            this.lblRdpClient.Name = "lblRdpClient";
            this.lblRdpClient.Size = new System.Drawing.Size(260, 16);
            this.lblRdpClient.TabIndex = 5;
            this.lblRdpClient.Text = "-";
            // 
            // lblRdpClientKey
            // 
            this.lblRdpClientKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRdpClientKey.Location = new System.Drawing.Point(12, 68);
            this.lblRdpClientKey.Name = "lblRdpClientKey";
            this.lblRdpClientKey.Size = new System.Drawing.Size(92, 16);
            this.lblRdpClientKey.TabIndex = 4;
            this.lblRdpClientKey.Text = "RDP Client:";
            // 
            // lblLocalIp
            // 
            this.lblLocalIp.Location = new System.Drawing.Point(108, 46);
            this.lblLocalIp.Name = "lblLocalIp";
            this.lblLocalIp.Size = new System.Drawing.Size(260, 16);
            this.lblLocalIp.TabIndex = 3;
            this.lblLocalIp.Text = "-";
            // 
            // lblLocalIpKey
            // 
            this.lblLocalIpKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblLocalIpKey.Location = new System.Drawing.Point(12, 46);
            this.lblLocalIpKey.Name = "lblLocalIpKey";
            this.lblLocalIpKey.Size = new System.Drawing.Size(92, 16);
            this.lblLocalIpKey.TabIndex = 2;
            this.lblLocalIpKey.Text = "Local IPv4:";
            // 
            // lblHostOs
            // 
            this.lblHostOs.Location = new System.Drawing.Point(108, 24);
            this.lblHostOs.Name = "lblHostOs";
            this.lblHostOs.Size = new System.Drawing.Size(260, 16);
            this.lblHostOs.TabIndex = 1;
            this.lblHostOs.Text = "-";
            // 
            // lblHostOsKey
            // 
            this.lblHostOsKey.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHostOsKey.Location = new System.Drawing.Point(12, 24);
            this.lblHostOsKey.Name = "lblHostOsKey";
            this.lblHostOsKey.Size = new System.Drawing.Size(92, 16);
            this.lblHostOsKey.TabIndex = 0;
            this.lblHostOsKey.Text = "Host / OS:";
            // 
            // grpSessions
            // 
            this.grpSessions.Controls.Add(this.btnRefreshSessions);
            this.grpSessions.Controls.Add(this.lblSessCount);
            this.grpSessions.Controls.Add(this.btnSessLogoff);
            this.grpSessions.Controls.Add(this.btnSessDisconnect);
            this.grpSessions.Controls.Add(this.lvSessions);
            this.grpSessions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpSessions.Location = new System.Drawing.Point(406, 288);
            this.grpSessions.Name = "grpSessions";
            this.grpSessions.Size = new System.Drawing.Size(380, 204);
            this.grpSessions.TabIndex = 4;
            this.grpSessions.TabStop = false;
            this.grpSessions.Text = "Terminal Sessions";
            // 
            // btnRefreshSessions
            // 
            this.btnRefreshSessions.Location = new System.Drawing.Point(12, 164);
            this.btnRefreshSessions.Name = "btnRefreshSessions";
            this.btnRefreshSessions.Size = new System.Drawing.Size(76, 26);
            this.btnRefreshSessions.TabIndex = 1;
            this.btnRefreshSessions.Text = "Refresh";
            this.btnRefreshSessions.UseVisualStyleBackColor = true;
            this.btnRefreshSessions.Click += new System.EventHandler(this.btnRefreshSessions_Click);
            // 
            // lblSessCount
            // 
            this.lblSessCount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSessCount.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSessCount.Location = new System.Drawing.Point(264, 169);
            this.lblSessCount.Name = "lblSessCount";
            this.lblSessCount.Size = new System.Drawing.Size(104, 16);
            this.lblSessCount.TabIndex = 4;
            this.lblSessCount.Text = "0 sessions";
            this.lblSessCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSessLogoff
            // 
            this.btnSessLogoff.Location = new System.Drawing.Point(184, 164);
            this.btnSessLogoff.Name = "btnSessLogoff";
            this.btnSessLogoff.Size = new System.Drawing.Size(76, 26);
            this.btnSessLogoff.TabIndex = 3;
            this.btnSessLogoff.Text = "Log Off";
            this.btnSessLogoff.UseVisualStyleBackColor = true;
            this.btnSessLogoff.Click += new System.EventHandler(this.btnSessLogoff_Click);
            // 
            // btnSessDisconnect
            // 
            this.btnSessDisconnect.Location = new System.Drawing.Point(94, 164);
            this.btnSessDisconnect.Name = "btnSessDisconnect";
            this.btnSessDisconnect.Size = new System.Drawing.Size(84, 26);
            this.btnSessDisconnect.TabIndex = 2;
            this.btnSessDisconnect.Text = "Disconnect";
            this.btnSessDisconnect.UseVisualStyleBackColor = true;
            this.btnSessDisconnect.Click += new System.EventHandler(this.btnSessDisconnect_Click);
            // 
            // lvSessions
            // 
            this.lvSessions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colUser,
            this.colState,
            this.colStation});
            this.lvSessions.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lvSessions.FullRowSelect = true;
            this.lvSessions.HideSelection = false;
            this.lvSessions.Location = new System.Drawing.Point(12, 24);
            this.lvSessions.MultiSelect = false;
            this.lvSessions.Name = "lvSessions";
            this.lvSessions.Size = new System.Drawing.Size(356, 132);
            this.lvSessions.TabIndex = 0;
            this.lvSessions.UseCompatibleStateImageBehavior = false;
            this.lvSessions.View = System.Windows.Forms.View.Details;
            // 
            // colId
            // 
            this.colId.Text = "ID";
            this.colId.Width = 36;
            // 
            // colUser
            // 
            this.colUser.Text = "User";
            this.colUser.Width = 130;
            // 
            // colState
            // 
            this.colState.Text = "State";
            this.colState.Width = 86;
            // 
            // colStation
            // 
            this.colStation.Text = "Station";
            this.colStation.Width = 84;
            // 
            // chkTopMost
            // 
            this.chkTopMost.AutoSize = true;
            this.chkTopMost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTopMost.Location = new System.Drawing.Point(16, 504);
            this.chkTopMost.Name = "chkTopMost";
            this.chkTopMost.Size = new System.Drawing.Size(107, 19);
            this.chkTopMost.TabIndex = 5;
            this.chkTopMost.Text = "Always on top";
            this.chkTopMost.UseVisualStyleBackColor = true;
            this.chkTopMost.CheckedChanged += new System.EventHandler(this.chkTopMost_CheckedChanged);
            // 
            // btnMinimizeToTray
            // 
            this.btnMinimizeToTray.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMinimizeToTray.Location = new System.Drawing.Point(686, 500);
            this.btnMinimizeToTray.Name = "btnMinimizeToTray";
            this.btnMinimizeToTray.Size = new System.Drawing.Size(100, 26);
            this.btnMinimizeToTray.TabIndex = 6;
            this.btnMinimizeToTray.Text = "Hide to Tray";
            this.btnMinimizeToTray.UseVisualStyleBackColor = true;
            this.btnMinimizeToTray.Click += new System.EventHandler(this.btnMinimizeToTray_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusSpring,
            this.toolStripStatusSession});
            this.statusStrip1.Location = new System.Drawing.Point(0, 536);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 7;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel1.Text = "Ready";
            // 
            // toolStripStatusSpring
            // 
            this.toolStripStatusSpring.Name = "toolStripStatusSpring";
            this.toolStripStatusSpring.Size = new System.Drawing.Size(746, 17);
            this.toolStripStatusSpring.Spring = true;
            // 
            // toolStripStatusSession
            // 
            this.toolStripStatusSession.Name = "toolStripStatusSession";
            this.toolStripStatusSession.Size = new System.Drawing.Size(0, 17);
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 2000;
            this.refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            // 
            // notifyIcon
            // 
            this.notifyIcon.Text = "Terminal Services Manager";
            this.notifyIcon.DoubleClick += new System.EventHandler(this.notifyIcon_DoubleClick);
            // 
            // trayMenu
            // 
            this.trayMenu.Name = "trayMenu";
            this.trayMenu.Size = new System.Drawing.Size(61, 4);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 558);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnMinimizeToTray);
            this.Controls.Add(this.chkTopMost);
            this.Controls.Add(this.grpSessions);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.grpTools);
            this.Controls.Add(this.grpSession);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Terminal Services Manager";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).EndInit();
            this.grpSession.ResumeLayout(false);
            this.grpTools.ResumeLayout(false);
            this.grpTools.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpSessions.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox picHeaderIcon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelSessionBadge;
        private System.Windows.Forms.Label labelClock;
        private System.Windows.Forms.GroupBox grpSession;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnLock;
        private System.Windows.Forms.Button LogOffButton;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnShutdown;
        private System.Windows.Forms.Button btnRestartExplorer;
        private System.Windows.Forms.Button btnForceLogOff;
        private System.Windows.Forms.GroupBox grpTools;
        private System.Windows.Forms.TextBox txtQuickRun;
        private System.Windows.Forms.Button btnQuickRun;
        private System.Windows.Forms.Button btnTaskMgr;
        private System.Windows.Forms.Button btnCmd;
        private System.Windows.Forms.Button btnPowerShell;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnRegedit;
        private System.Windows.Forms.Button btnEventVwr;
        private System.Windows.Forms.Button btnDevMgmt;
        private System.Windows.Forms.Button btnCompMgmt;
        private System.Windows.Forms.Button btnNetConn;
        private System.Windows.Forms.Button btnSysProps;
        private System.Windows.Forms.Button btnRdpClip;
        private System.Windows.Forms.Button btnFlushDns;
        private System.Windows.Forms.Label lblQuickRunHint;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblHostOsKey;
        private System.Windows.Forms.Label lblHostOs;
        private System.Windows.Forms.Label lblLocalIpKey;
        private System.Windows.Forms.Label lblLocalIp;
        private System.Windows.Forms.Label lblRdpClientKey;
        private System.Windows.Forms.Label lblRdpClient;
        private System.Windows.Forms.Label lblDisplayKey;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.Label lblMemoryKey;
        private System.Windows.Forms.ProgressBar pbMemory;
        private System.Windows.Forms.Label lblMemoryVal;
        private System.Windows.Forms.Label lblDiskKey;
        private System.Windows.Forms.ProgressBar pbDisk;
        private System.Windows.Forms.Label lblDiskVal;
        private System.Windows.Forms.Label lblUptimeKey;
        private System.Windows.Forms.Label lblUptime;
        private System.Windows.Forms.Button btnCopyInfo;
        private System.Windows.Forms.GroupBox grpSessions;
        private System.Windows.Forms.ListView lvSessions;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colUser;
        private System.Windows.Forms.ColumnHeader colState;
        private System.Windows.Forms.ColumnHeader colStation;
        private System.Windows.Forms.Button btnRefreshSessions;
        private System.Windows.Forms.Button btnSessDisconnect;
        private System.Windows.Forms.Button btnSessLogoff;
        private System.Windows.Forms.Label lblSessCount;
        private System.Windows.Forms.CheckBox chkTopMost;
        private System.Windows.Forms.Button btnMinimizeToTray;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSpring;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusSession;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.ContextMenuStrip trayMenu;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
