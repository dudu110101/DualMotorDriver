namespace DualMotorHmi
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpCommon = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.cboPort = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblLinkTitle = new System.Windows.Forms.Label();
            this.lblLink = new System.Windows.Forms.Label();
            this.ledA = new DualMotorHmi.Controls.LedIndicator();
            this.lblLedA = new System.Windows.Forms.Label();
            this.ledB = new DualMotorHmi.Controls.LedIndicator();
            this.lblLedB = new System.Windows.Forms.Label();
            this.ledErr = new DualMotorHmi.Controls.LedIndicator();
            this.lblLedErr = new System.Windows.Forms.Label();
            this.lblDeviceErrorTitle = new System.Windows.Forms.Label();
            this.lblDeviceError = new System.Windows.Forms.Label();
            this.btnSimError = new System.Windows.Forms.Button();
            this.btnResetError = new System.Windows.Forms.Button();
            this.btnEStop = new System.Windows.Forms.Button();
            this.tabDrivers = new System.Windows.Forms.TabControl();
            this.tabA = new System.Windows.Forms.TabPage();
            this.driverA = new DualMotorHmi.Controls.DriverAControl();
            this.tabB = new System.Windows.Forms.TabPage();
            this.driverB = new DualMotorHmi.Controls.DriverBControl();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.chkShowPeriodic = new System.Windows.Forms.CheckBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.grpCommon.SuspendLayout();
            this.tabDrivers.SuspendLayout();
            this.tabA.SuspendLayout();
            this.tabB.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();
            //
            // grpCommon
            //
            this.grpCommon.Controls.Add(this.lblPort);
            this.grpCommon.Controls.Add(this.cboPort);
            this.grpCommon.Controls.Add(this.btnRefresh);
            this.grpCommon.Controls.Add(this.btnConnect);
            this.grpCommon.Controls.Add(this.lblLinkTitle);
            this.grpCommon.Controls.Add(this.lblLink);
            this.grpCommon.Controls.Add(this.ledA);
            this.grpCommon.Controls.Add(this.lblLedA);
            this.grpCommon.Controls.Add(this.ledB);
            this.grpCommon.Controls.Add(this.lblLedB);
            this.grpCommon.Controls.Add(this.ledErr);
            this.grpCommon.Controls.Add(this.lblLedErr);
            this.grpCommon.Controls.Add(this.lblDeviceErrorTitle);
            this.grpCommon.Controls.Add(this.lblDeviceError);
            this.grpCommon.Controls.Add(this.btnSimError);
            this.grpCommon.Controls.Add(this.btnResetError);
            this.grpCommon.Controls.Add(this.btnEStop);
            this.grpCommon.Location = new System.Drawing.Point(12, 8);
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.Size = new System.Drawing.Size(896, 100);
            this.grpCommon.TabIndex = 0;
            this.grpCommon.TabStop = false;
            this.grpCommon.Text = "연결 / 공통";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(14, 28);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(58, 15);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "COM 포트";
            //
            // cboPort
            //
            this.cboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPort.FormattingEnabled = true;
            this.cboPort.Location = new System.Drawing.Point(80, 24);
            this.cboPort.Name = "cboPort";
            this.cboPort.Size = new System.Drawing.Size(96, 23);
            this.cboPort.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(182, 23);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(70, 26);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "새로고침";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(258, 23);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(80, 26);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "연결";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // lblLinkTitle
            //
            this.lblLinkTitle.AutoSize = true;
            this.lblLinkTitle.Location = new System.Drawing.Point(352, 28);
            this.lblLinkTitle.Name = "lblLinkTitle";
            this.lblLinkTitle.Size = new System.Drawing.Size(34, 15);
            this.lblLinkTitle.TabIndex = 4;
            this.lblLinkTitle.Text = "통신:";
            //
            // lblLink
            //
            this.lblLink.AutoSize = true;
            this.lblLink.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblLink.Location = new System.Drawing.Point(390, 28);
            this.lblLink.Name = "lblLink";
            this.lblLink.Size = new System.Drawing.Size(43, 15);
            this.lblLink.TabIndex = 5;
            this.lblLink.Text = "미연결";
            //
            // ledA
            //
            this.ledA.Location = new System.Drawing.Point(14, 64);
            this.ledA.Name = "ledA";
            this.ledA.Size = new System.Drawing.Size(18, 18);
            this.ledA.TabIndex = 6;
            //
            // lblLedA
            //
            this.lblLedA.AutoSize = true;
            this.lblLedA.Location = new System.Drawing.Point(36, 66);
            this.lblLedA.Name = "lblLedA";
            this.lblLedA.Size = new System.Drawing.Size(71, 15);
            this.lblLedA.TabIndex = 7;
            this.lblLedA.Text = "A 운전(D4)";
            //
            // ledB
            //
            this.ledB.Location = new System.Drawing.Point(122, 64);
            this.ledB.Name = "ledB";
            this.ledB.OnColor = System.Drawing.Color.DodgerBlue;
            this.ledB.Size = new System.Drawing.Size(18, 18);
            this.ledB.TabIndex = 8;
            //
            // lblLedB
            //
            this.lblLedB.AutoSize = true;
            this.lblLedB.Location = new System.Drawing.Point(144, 66);
            this.lblLedB.Name = "lblLedB";
            this.lblLedB.Size = new System.Drawing.Size(71, 15);
            this.lblLedB.TabIndex = 9;
            this.lblLedB.Text = "B 운전(D5)";
            //
            // ledErr
            //
            this.ledErr.Location = new System.Drawing.Point(230, 64);
            this.ledErr.Name = "ledErr";
            this.ledErr.OnColor = System.Drawing.Color.Red;
            this.ledErr.Size = new System.Drawing.Size(18, 18);
            this.ledErr.TabIndex = 10;
            //
            // lblLedErr
            //
            this.lblLedErr.AutoSize = true;
            this.lblLedErr.Location = new System.Drawing.Point(252, 66);
            this.lblLedErr.Name = "lblLedErr";
            this.lblLedErr.Size = new System.Drawing.Size(59, 15);
            this.lblLedErr.TabIndex = 11;
            this.lblLedErr.Text = "오류(D6)";
            //
            // lblDeviceErrorTitle
            //
            this.lblDeviceErrorTitle.AutoSize = true;
            this.lblDeviceErrorTitle.Location = new System.Drawing.Point(352, 66);
            this.lblDeviceErrorTitle.Name = "lblDeviceErrorTitle";
            this.lblDeviceErrorTitle.Size = new System.Drawing.Size(58, 15);
            this.lblDeviceErrorTitle.TabIndex = 12;
            this.lblDeviceErrorTitle.Text = "보드 상태:";
            //
            // lblDeviceError
            //
            this.lblDeviceError.AutoSize = true;
            this.lblDeviceError.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeviceError.Location = new System.Drawing.Point(414, 66);
            this.lblDeviceError.Name = "lblDeviceError";
            this.lblDeviceError.Size = new System.Drawing.Size(12, 15);
            this.lblDeviceError.TabIndex = 13;
            this.lblDeviceError.Text = "-";
            //
            // btnSimError
            //
            this.btnSimError.Location = new System.Drawing.Point(640, 20);
            this.btnSimError.Name = "btnSimError";
            this.btnSimError.Size = new System.Drawing.Size(100, 32);
            this.btnSimError.TabIndex = 14;
            this.btnSimError.Text = "모의 오류";
            this.btnSimError.UseVisualStyleBackColor = true;
            this.btnSimError.Click += new System.EventHandler(this.btnSimError_Click);
            //
            // btnResetError
            //
            this.btnResetError.Location = new System.Drawing.Point(640, 58);
            this.btnResetError.Name = "btnResetError";
            this.btnResetError.Size = new System.Drawing.Size(100, 32);
            this.btnResetError.TabIndex = 15;
            this.btnResetError.Text = "오류 해제";
            this.btnResetError.UseVisualStyleBackColor = true;
            this.btnResetError.Click += new System.EventHandler(this.btnResetError_Click);
            //
            // btnEStop
            //
            this.btnEStop.BackColor = System.Drawing.Color.Firebrick;
            this.btnEStop.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnEStop.ForeColor = System.Drawing.Color.White;
            this.btnEStop.Location = new System.Drawing.Point(750, 20);
            this.btnEStop.Name = "btnEStop";
            this.btnEStop.Size = new System.Drawing.Size(134, 70);
            this.btnEStop.TabIndex = 16;
            this.btnEStop.Text = "비상 정지\r\nALL STOP";
            this.btnEStop.UseVisualStyleBackColor = false;
            this.btnEStop.Click += new System.EventHandler(this.btnEStop_Click);
            //
            // tabDrivers
            //
            this.tabDrivers.Controls.Add(this.tabA);
            this.tabDrivers.Controls.Add(this.tabB);
            this.tabDrivers.Location = new System.Drawing.Point(12, 116);
            this.tabDrivers.Name = "tabDrivers";
            this.tabDrivers.SelectedIndex = 0;
            this.tabDrivers.Size = new System.Drawing.Size(896, 366);
            this.tabDrivers.TabIndex = 1;
            //
            // tabA
            //
            this.tabA.Controls.Add(this.driverA);
            this.tabA.Location = new System.Drawing.Point(4, 24);
            this.tabA.Name = "tabA";
            this.tabA.Padding = new System.Windows.Forms.Padding(3);
            this.tabA.Size = new System.Drawing.Size(888, 338);
            this.tabA.TabIndex = 0;
            this.tabA.Text = "드라이버 A - 수동 PWM 속도 제어";
            this.tabA.UseVisualStyleBackColor = true;
            //
            // driverA
            //
            this.driverA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.driverA.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.driverA.Location = new System.Drawing.Point(3, 3);
            this.driverA.Name = "driverA";
            this.driverA.Size = new System.Drawing.Size(882, 332);
            this.driverA.TabIndex = 0;
            //
            // tabB
            //
            this.tabB.Controls.Add(this.driverB);
            this.tabB.Location = new System.Drawing.Point(4, 24);
            this.tabB.Name = "tabB";
            this.tabB.Padding = new System.Windows.Forms.Padding(3);
            this.tabB.Size = new System.Drawing.Size(888, 338);
            this.tabB.TabIndex = 1;
            this.tabB.Text = "드라이버 B - 자동 가속·감속 제어";
            this.tabB.UseVisualStyleBackColor = true;
            //
            // driverB
            //
            this.driverB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.driverB.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.driverB.Location = new System.Drawing.Point(3, 3);
            this.driverB.Name = "driverB";
            this.driverB.Size = new System.Drawing.Size(882, 332);
            this.driverB.TabIndex = 0;
            //
            // grpLog
            //
            this.grpLog.Controls.Add(this.chkShowPeriodic);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Location = new System.Drawing.Point(12, 488);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(896, 160);
            this.grpLog.TabIndex = 2;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "통신 로그";
            //
            // chkShowPeriodic
            //
            this.chkShowPeriodic.AutoSize = true;
            this.chkShowPeriodic.Location = new System.Drawing.Point(14, 22);
            this.chkShowPeriodic.Name = "chkShowPeriodic";
            this.chkShowPeriodic.Size = new System.Drawing.Size(213, 19);
            this.chkShowPeriodic.TabIndex = 0;
            this.chkShowPeriodic.Text = "주기 메시지 표시 (STATE / PING)";
            this.chkShowPeriodic.UseVisualStyleBackColor = true;
            //
            // btnClearLog
            //
            this.btnClearLog.Location = new System.Drawing.Point(810, 18);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(74, 26);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "지우기";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            //
            // lstLog
            //
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstLog.FormattingEnabled = true;
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.ItemHeight = 14;
            this.lstLog.Location = new System.Drawing.Point(12, 48);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(872, 102);
            this.lstLog.TabIndex = 2;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 660);
            this.Controls.Add(this.grpCommon);
            this.Controls.Add(this.tabDrivers);
            this.Controls.Add(this.grpLog);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "듀얼 DC 모터 드라이버 통합 제어 HMI";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.tabDrivers.ResumeLayout(false);
            this.tabA.ResumeLayout(false);
            this.tabB.ResumeLayout(false);
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpCommon;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cboPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblLinkTitle;
        private System.Windows.Forms.Label lblLink;
        private DualMotorHmi.Controls.LedIndicator ledA;
        private System.Windows.Forms.Label lblLedA;
        private DualMotorHmi.Controls.LedIndicator ledB;
        private System.Windows.Forms.Label lblLedB;
        private DualMotorHmi.Controls.LedIndicator ledErr;
        private System.Windows.Forms.Label lblLedErr;
        private System.Windows.Forms.Label lblDeviceErrorTitle;
        private System.Windows.Forms.Label lblDeviceError;
        private System.Windows.Forms.Button btnSimError;
        private System.Windows.Forms.Button btnResetError;
        private System.Windows.Forms.Button btnEStop;
        private System.Windows.Forms.TabControl tabDrivers;
        private System.Windows.Forms.TabPage tabA;
        private DualMotorHmi.Controls.DriverAControl driverA;
        private System.Windows.Forms.TabPage tabB;
        private DualMotorHmi.Controls.DriverBControl driverB;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.CheckBox chkShowPeriodic;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.ListBox lstLog;
    }
}
