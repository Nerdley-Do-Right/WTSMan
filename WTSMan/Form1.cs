using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace WTSMan
{
    public partial class Form1 : Form
    {
        private bool allowExit = false;

        public Form1()
        {
            InitializeComponent();
            InitializeStylingAndTray();
        }

        private void InitializeStylingAndTray()
        {
            this.Icon = SystemIcons.Application;
            picHeaderIcon.Image = SystemIcons.WinLogo.ToBitmap();

            string userDomain = Environment.UserDomainName;
            string userDisplay = string.IsNullOrEmpty(userDomain)
                ? Environment.UserName
                : userDomain + "\\" + Environment.UserName;
            label2.Text = "Logged on as " + userDisplay + " on " + Environment.MachineName;

            panelHeader.Paint += new PaintEventHandler(HeaderPanel_Paint);

            toolTip.SetToolTip(btnDisconnect, "Disconnect this Remote Desktop session while keeping running programs open.");
            toolTip.SetToolTip(btnLock, "Lock the workstation.");
            toolTip.SetToolTip(btnRestartExplorer, "Kill and relaunch explorer.exe if the taskbar or desktop becomes unresponsive.");
            toolTip.SetToolTip(btnRdpClip, "Restart rdpclip.exe to restore Remote Desktop clipboard synchronization.");
            toolTip.SetToolTip(btnFlushDns, "Run ipconfig /flushdns to clear the DNS resolver cache.");
            toolTip.SetToolTip(txtQuickRun, "Type a program, .msc snap-in, or path (e.g. notepad, mstsc, C:\\) and press Enter.");

            notifyIcon.Icon = SystemIcons.Application;
            notifyIcon.Visible = true;

            trayMenu.Items.Add("Open Terminal Services Manager", null, new EventHandler(TrayOpen_Click));
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("Disconnect RDP", null, new EventHandler(btnDisconnect_Click));
            trayMenu.Items.Add("Task Manager", null, new EventHandler(btnTaskMgr_Click));
            trayMenu.Items.Add("Restart rdpclip", null, new EventHandler(btnRdpClip_Click));
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("Log Off...", null, new EventHandler(LogOffButton_Click));
            trayMenu.Items.Add("Exit", null, new EventHandler(TrayExit_Click));
            notifyIcon.ContextMenuStrip = trayMenu;
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = panelHeader.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.White,
                Color.FromArgb(232, 241, 250),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            using (Pen borderPen = new Pen(Color.FromArgb(182, 201, 221), 1))
            {
                e.Graphics.DrawLine(borderPen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int sid = Process.GetCurrentProcess().SessionId;
            toolStripStatusSession.Text = string.Format("Session #{0}  |  {1}", sid, Environment.MachineName);

            RefreshDiagnostics();
            RefreshSessionsList();
            refreshTimer.Start();
            SetStatus("Ready");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!allowExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            refreshTimer.Stop();
            notifyIcon.Visible = false;
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            RefreshDiagnostics();
        }

        private void RefreshDiagnostics()
        {
            bool isRdp = SystemInformation.TerminalServerSession;
            if (isRdp)
            {
                labelSessionBadge.Text = "Remote Desktop Session";
                labelSessionBadge.ForeColor = Color.FromArgb(0, 51, 153);
            }
            else
            {
                labelSessionBadge.Text = "Local Console Session";
                labelSessionBadge.ForeColor = Color.FromArgb(0, 102, 51);
            }

            TimeSpan uptime = Win32.GetSystemUptime();
            string uptimeText = string.Format("{0}d {1:00}h {2:00}m {3:00}s",
                (int)uptime.TotalDays, uptime.Hours, uptime.Minutes, uptime.Seconds);
            labelClock.Text = DateTime.Now.ToString("HH:mm:ss") + "  |  Up " + uptimeText;

            string arch = IntPtr.Size == 8 ? "x64" : "x86";
            lblHostOs.Text = string.Format("{0} ({1}, Win {2})",
                Environment.MachineName, arch, Environment.OSVersion.Version.ToString(2));

            lblLocalIp.Text = GetLocalIpv4Summary();

            if (isRdp)
            {
                string clientName = Win32.GetCurrentClientName();
                string clientIp = Win32.GetCurrentClientIp();
                if (!string.IsNullOrEmpty(clientName) && !string.IsNullOrEmpty(clientIp))
                {
                    lblRdpClient.Text = clientName + " (" + clientIp + ")";
                }
                else if (!string.IsNullOrEmpty(clientName))
                {
                    lblRdpClient.Text = clientName;
                }
                else
                {
                    lblRdpClient.Text = "Remote Desktop";
                }
            }
            else
            {
                lblRdpClient.Text = "Local Console";
            }

            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            int sessionId = Process.GetCurrentProcess().SessionId;
            lblDisplay.Text = string.Format("{0} x {1} (Session #{2})", bounds.Width, bounds.Height, sessionId);

            MemorySummary mem = Win32.GetMemorySummary();
            if (mem != null && mem.TotalBytes > 0)
            {
                int load = (int)Math.Min(100, mem.MemoryLoadPercent);
                pbMemory.Value = load;
                double usedGb = mem.UsedBytes / (1024.0 * 1024.0 * 1024.0);
                double totalGb = mem.TotalBytes / (1024.0 * 1024.0 * 1024.0);
                lblMemoryVal.Text = string.Format("{0:0.0}/{1:0.0} GB ({2}%)", usedGb, totalGb, load);
            }

            try
            {
                string sysRoot = Path.GetPathRoot(Environment.SystemDirectory);
                DriveInfo drive = new DriveInfo(sysRoot);
                if (drive.IsReady && drive.TotalSize > 0)
                {
                    long total = drive.TotalSize;
                    long free = drive.AvailableFreeSpace;
                    long used = total - free;
                    int pct = (int)Math.Min(100, Math.Max(0, (used * 100L) / total));
                    pbDisk.Value = pct;
                    double freeGb = free / (1024.0 * 1024.0 * 1024.0);
                    double totalGb = total / (1024.0 * 1024.0 * 1024.0);
                    lblDiskVal.Text = string.Format("{0:0.0}/{1:0.0} GB free", freeGb, totalGb);
                }
            }
            catch
            {
                lblDiskVal.Text = "Unavailable";
            }

            lblUptime.Text = uptimeText;
        }

        private string GetLocalIpv4Summary()
        {
            List<string> ips = new List<string>();
            try
            {
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                foreach (NetworkInterface nic in nics)
                {
                    if (nic.OperationalStatus != OperationalStatus.Up ||
                        nic.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    {
                        continue;
                    }

                    IPInterfaceProperties props = nic.GetIPProperties();
                    foreach (UnicastIPAddressInformation ua in props.UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            ips.Add(ua.Address.ToString());
                        }
                    }
                }
            }
            catch
            {
                return "Unavailable";
            }

            if (ips.Count == 0)
            {
                return "None";
            }
            return string.Join(", ", ips.ToArray());
        }

        private void RefreshSessionsList()
        {
            int selectedId = GetSelectedSessionId();
            List<WtsSessionSummary> sessions = Win32.GetSessions();

            lvSessions.BeginUpdate();
            lvSessions.Items.Clear();

            int currentId = Process.GetCurrentProcess().SessionId;
            foreach (WtsSessionSummary s in sessions)
            {
                ListViewItem item = new ListViewItem(s.SessionId.ToString());
                item.Tag = s.SessionId;
                item.SubItems.Add(s.SessionId == currentId ? s.DisplayUser + " *" : s.DisplayUser);
                item.SubItems.Add(s.State.ToString());
                item.SubItems.Add(s.StationName);

                if (s.SessionId == selectedId)
                {
                    item.Selected = true;
                }

                lvSessions.Items.Add(item);
            }

            lvSessions.EndUpdate();
            lblSessCount.Text = sessions.Count + (sessions.Count == 1 ? " session" : " sessions");
        }

        private int GetSelectedSessionId()
        {
            if (lvSessions.SelectedItems.Count == 0)
            {
                return -1;
            }
            object tag = lvSessions.SelectedItems[0].Tag;
            return tag is int ? (int)tag : -1;
        }

        private void SetStatus(string message)
        {
            toolStripStatusLabel1.Text = string.Format("[{0}] {1}", DateTime.Now.ToString("HH:mm:ss"), message);
        }

        private void LaunchTool(string fileName, string arguments, string friendlyName)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = fileName;
                if (!string.IsNullOrEmpty(arguments))
                {
                    psi.Arguments = arguments;
                }
                psi.UseShellExecute = true;
                Process.Start(psi);
                SetStatus("Launched " + friendlyName);
            }
            catch (Exception ex)
            {
                SetStatus("Failed to launch " + friendlyName);
                MessageBox.Show(
                    "Windows cannot find or start '" + friendlyName + "'.\n\n" + ex.Message,
                    "Terminal Services Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RunHiddenCommand(string fileName, string arguments, string friendlyName)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = fileName;
                psi.Arguments = arguments;
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                using (Process p = Process.Start(psi))
                {
                    if (p != null)
                    {
                        p.WaitForExit(4000);
                    }
                }
                SetStatus(friendlyName + " completed");
            }
            catch (Exception ex)
            {
                SetStatus(friendlyName + " failed");
                MessageBox.Show(
                    friendlyName + " failed:\n\n" + ex.Message,
                    "Terminal Services Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HideToTray()
        {
            this.Hide();
            notifyIcon.ShowBalloonTip(1500, "Terminal Services Manager", "Minimized to the notification area. Double-click the icon to restore.", ToolTipIcon.Info);
        }

        private void RestoreFromTray()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        // --- Session & Power Handlers ---

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (!Win32.DisconnectCurrentSession())
            {
                SetStatus("Disconnect failed (local console session)");
                MessageBox.Show(
                    "Unable to disconnect the current session. This action applies to Remote Desktop sessions.",
                    "Terminal Services Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (!Win32.LockSession())
            {
                SetStatus("Lock workstation failed");
            }
            else
            {
                SetStatus("Workstation locked");
            }
        }

        private void LogOffButton_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Are you sure you want to log off the current Windows session?",
                "Log Off Windows",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                Win32.LogOff(false);
            }
        }

        private void btnForceLogOff_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Force log off immediately? Any unsaved data in open programs will be lost.",
                "Force Log Off",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                Win32.LogOff(true);
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Are you sure you want to restart this computer now?",
                "Restart Computer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                RunHiddenCommand("shutdown.exe", "/r /t 0", "System Restart");
            }
        }

        private void btnShutdown_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Are you sure you want to shut down this computer now? You will not be able to reconnect via Remote Desktop until it is powered back on.",
                "Shut Down Computer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                RunHiddenCommand("shutdown.exe", "/s /t 0", "System Shutdown");
            }
        }

        private void btnRestartExplorer_Click(object sender, EventArgs e)
        {
            try
            {
                Process[] explorers = Process.GetProcessesByName("explorer");
                foreach (Process p in explorers)
                {
                    try
                    {
                        p.Kill();
                        p.WaitForExit(2000);
                    }
                    catch
                    {
                    }
                    finally
                    {
                        p.Dispose();
                    }
                }

                string explorerPath = Environment.ExpandEnvironmentVariables("%windir%\\explorer.exe");
                Process.Start(explorerPath);
                SetStatus("Windows Explorer restarted");
            }
            catch (Exception ex)
            {
                SetStatus("Failed to restart Windows Explorer");
                MessageBox.Show("Could not restart Explorer:\n\n" + ex.Message, "Terminal Services Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Admin Tools & Quick Run Handlers ---

        private void RunQuickCommand()
        {
            string input = txtQuickRun.Text;
            if (string.IsNullOrEmpty(input) || input.Trim().Length == 0)
            {
                return;
            }

            string trimmed = input.Trim();
            LaunchTool(trimmed, string.Empty, trimmed);
        }

        private void btnQuickRun_Click(object sender, EventArgs e)
        {
            RunQuickCommand();
        }

        private void txtQuickRun_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RunQuickCommand();
            }
        }

        private void btnTaskMgr_Click(object sender, EventArgs e)
        {
            LaunchTool("taskmgr.exe", string.Empty, "Task Manager");
        }

        private void btnCmd_Click(object sender, EventArgs e)
        {
            LaunchTool("cmd.exe", string.Empty, "Command Prompt");
        }

        private void btnPowerShell_Click(object sender, EventArgs e)
        {
            LaunchTool("powershell.exe", string.Empty, "Windows PowerShell");
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            LaunchTool("services.msc", string.Empty, "Services");
        }

        private void btnRegedit_Click(object sender, EventArgs e)
        {
            LaunchTool("regedit.exe", string.Empty, "Registry Editor");
        }

        private void btnEventVwr_Click(object sender, EventArgs e)
        {
            LaunchTool("eventvwr.msc", string.Empty, "Event Viewer");
        }

        private void btnDevMgmt_Click(object sender, EventArgs e)
        {
            LaunchTool("devmgmt.msc", string.Empty, "Device Manager");
        }

        private void btnCompMgmt_Click(object sender, EventArgs e)
        {
            LaunchTool("compmgmt.msc", string.Empty, "Computer Management");
        }

        private void btnNetConn_Click(object sender, EventArgs e)
        {
            LaunchTool("ncpa.cpl", string.Empty, "Network Connections");
        }

        private void btnSysProps_Click(object sender, EventArgs e)
        {
            LaunchTool("sysdm.cpl", string.Empty, "System Properties");
        }

        private void btnRdpClip_Click(object sender, EventArgs e)
        {
            try
            {
                Process[] clips = Process.GetProcessesByName("rdpclip");
                foreach (Process p in clips)
                {
                    try
                    {
                        p.Kill();
                        p.WaitForExit(1500);
                    }
                    catch
                    {
                    }
                    finally
                    {
                        p.Dispose();
                    }
                }

                string rdpClipPath = Path.Combine(Environment.SystemDirectory, "rdpclip.exe");
                if (File.Exists(rdpClipPath))
                {
                    Process.Start(rdpClipPath);
                    SetStatus("Restarted rdpclip.exe");
                }
                else
                {
                    LaunchTool("rdpclip.exe", string.Empty, "rdpclip.exe");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Failed to restart rdpclip.exe");
                MessageBox.Show("Could not restart rdpclip.exe:\n\n" + ex.Message, "Terminal Services Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFlushDns_Click(object sender, EventArgs e)
        {
            RunHiddenCommand("ipconfig.exe", "/flushdns", "DNS resolver cache flush");
        }

        // --- Diagnostics & Sessions Handlers ---

        private void btnCopyInfo_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Host / OS: " + lblHostOs.Text);
            sb.AppendLine("User: " + Environment.UserDomainName + "\\" + Environment.UserName);
            sb.AppendLine("Local IPv4: " + lblLocalIp.Text);
            sb.AppendLine("RDP Client: " + lblRdpClient.Text);
            sb.AppendLine("Display / Session: " + lblDisplay.Text);
            sb.AppendLine("Memory Used: " + lblMemoryVal.Text);
            sb.AppendLine("System Disk: " + lblDiskVal.Text);
            sb.AppendLine("System Uptime: " + lblUptime.Text);

            Clipboard.SetText(sb.ToString());
            SetStatus("Copied system diagnostics to clipboard");
        }

        private void btnRefreshSessions_Click(object sender, EventArgs e)
        {
            RefreshSessionsList();
            SetStatus("Session list refreshed");
        }

        private void btnSessDisconnect_Click(object sender, EventArgs e)
        {
            int sid = GetSelectedSessionId();
            if (sid < 0)
            {
                SetStatus("Select a session first");
                return;
            }

            if (Win32.DisconnectSession(sid))
            {
                SetStatus("Disconnected session #" + sid);
                RefreshSessionsList();
            }
            else
            {
                SetStatus("Failed to disconnect session #" + sid);
                MessageBox.Show("Unable to disconnect session #" + sid + ".", "Terminal Services Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSessLogoff_Click(object sender, EventArgs e)
        {
            int sid = GetSelectedSessionId();
            if (sid < 0)
            {
                SetStatus("Select a session first");
                return;
            }

            DialogResult res = MessageBox.Show(
                "Are you sure you want to log off session #" + sid + "?",
                "Confirm Session Log Off",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                if (Win32.LogoffSession(sid))
                {
                    SetStatus("Logged off session #" + sid);
                    RefreshSessionsList();
                }
                else
                {
                    SetStatus("Failed to log off session #" + sid);
                    MessageBox.Show("Unable to log off session #" + sid + ".", "Terminal Services Manager", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // --- Footer & Tray Handlers ---

        private void chkTopMost_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = chkTopMost.Checked;
            SetStatus(this.TopMost ? "Always on top enabled" : "Always on top disabled");
        }

        private void btnMinimizeToTray_Click(object sender, EventArgs e)
        {
            HideToTray();
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void TrayOpen_Click(object sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void TrayExit_Click(object sender, EventArgs e)
        {
            allowExit = true;
            this.Close();
        }
    }
}
