namespace DualMotorHmi.Controls
{
    partial class DriverAControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.lblDutyTitle = new System.Windows.Forms.Label();
            this.trkDuty = new System.Windows.Forms.TrackBar();
            this.numDuty = new System.Windows.Forms.NumericUpDown();
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblPresetTitle = new System.Windows.Forms.Label();
            this.btnP30 = new System.Windows.Forms.Button();
            this.btnP50 = new System.Windows.Forms.Button();
            this.btnP70 = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.ledRun = new DualMotorHmi.Controls.LedIndicator();
            this.lblLed = new System.Windows.Forms.Label();
            this.lblStateTitle = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblSetTitle = new System.Windows.Forms.Label();
            this.lblSetDuty = new System.Windows.Forms.Label();
            this.lblReportedTitle = new System.Windows.Forms.Label();
            this.lblReportedDuty = new System.Windows.Forms.Label();
            this.lblBoardSetpoint = new System.Windows.Forms.Label();
            this.grpGraph = new System.Windows.Forms.GroupBox();
            this.graph = new DualMotorHmi.Controls.DutyGraph();
            this.btnClearGraph = new System.Windows.Forms.Button();
            this.tmrSend = new System.Windows.Forms.Timer(this.components);
            this.grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkDuty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuty)).BeginInit();
            this.grpStatus.SuspendLayout();
            this.grpGraph.SuspendLayout();
            this.SuspendLayout();
            //
            // grpControl
            //
            this.grpControl.Controls.Add(this.lblDutyTitle);
            this.grpControl.Controls.Add(this.trkDuty);
            this.grpControl.Controls.Add(this.numDuty);
            this.grpControl.Controls.Add(this.lblPercent);
            this.grpControl.Controls.Add(this.lblPresetTitle);
            this.grpControl.Controls.Add(this.btnP30);
            this.grpControl.Controls.Add(this.btnP50);
            this.grpControl.Controls.Add(this.btnP70);
            this.grpControl.Controls.Add(this.btnStart);
            this.grpControl.Controls.Add(this.btnStop);
            this.grpControl.Controls.Add(this.lblHint);
            this.grpControl.Location = new System.Drawing.Point(12, 8);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(330, 316);
            this.grpControl.TabIndex = 0;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "수동 PWM 속도 설정";
            //
            // lblDutyTitle
            //
            this.lblDutyTitle.AutoSize = true;
            this.lblDutyTitle.Location = new System.Drawing.Point(14, 28);
            this.lblDutyTitle.Name = "lblDutyTitle";
            this.lblDutyTitle.Size = new System.Drawing.Size(117, 15);
            this.lblDutyTitle.TabIndex = 0;
            this.lblDutyTitle.Text = "PWM 듀티비 (0~100%)";
            //
            // trkDuty
            //
            this.trkDuty.LargeChange = 10;
            this.trkDuty.Location = new System.Drawing.Point(10, 50);
            this.trkDuty.Maximum = 100;
            this.trkDuty.Name = "trkDuty";
            this.trkDuty.Size = new System.Drawing.Size(230, 45);
            this.trkDuty.TabIndex = 1;
            this.trkDuty.TickFrequency = 10;
            this.trkDuty.ValueChanged += new System.EventHandler(this.trkDuty_ValueChanged);
            //
            // numDuty
            //
            this.numDuty.Location = new System.Drawing.Point(246, 54);
            this.numDuty.Name = "numDuty";
            this.numDuty.Size = new System.Drawing.Size(56, 23);
            this.numDuty.TabIndex = 2;
            this.numDuty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDuty.ValueChanged += new System.EventHandler(this.numDuty_ValueChanged);
            //
            // lblPercent
            //
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(304, 58);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(17, 15);
            this.lblPercent.TabIndex = 3;
            this.lblPercent.Text = "%";
            //
            // lblPresetTitle
            //
            this.lblPresetTitle.AutoSize = true;
            this.lblPresetTitle.Location = new System.Drawing.Point(14, 106);
            this.lblPresetTitle.Name = "lblPresetTitle";
            this.lblPresetTitle.Size = new System.Drawing.Size(83, 15);
            this.lblPresetTitle.TabIndex = 4;
            this.lblPresetTitle.Text = "시연용 프리셋";
            //
            // btnP30
            //
            this.btnP30.Location = new System.Drawing.Point(14, 128);
            this.btnP30.Name = "btnP30";
            this.btnP30.Size = new System.Drawing.Size(96, 32);
            this.btnP30.TabIndex = 5;
            this.btnP30.Tag = "30";
            this.btnP30.Text = "30%";
            this.btnP30.UseVisualStyleBackColor = true;
            this.btnP30.Click += new System.EventHandler(this.btnPreset_Click);
            //
            // btnP50
            //
            this.btnP50.Location = new System.Drawing.Point(117, 128);
            this.btnP50.Name = "btnP50";
            this.btnP50.Size = new System.Drawing.Size(96, 32);
            this.btnP50.TabIndex = 6;
            this.btnP50.Tag = "50";
            this.btnP50.Text = "50%";
            this.btnP50.UseVisualStyleBackColor = true;
            this.btnP50.Click += new System.EventHandler(this.btnPreset_Click);
            //
            // btnP70
            //
            this.btnP70.Location = new System.Drawing.Point(220, 128);
            this.btnP70.Name = "btnP70";
            this.btnP70.Size = new System.Drawing.Size(96, 32);
            this.btnP70.TabIndex = 7;
            this.btnP70.Tag = "70";
            this.btnP70.Text = "70%";
            this.btnP70.UseVisualStyleBackColor = true;
            this.btnP70.Click += new System.EventHandler(this.btnPreset_Click);
            //
            // btnStart
            //
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(245)))), ((int)(((byte)(220)))));
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnStart.Location = new System.Drawing.Point(14, 178);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(148, 44);
            this.btnStart.TabIndex = 8;
            this.btnStart.Text = "START";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnStop.Location = new System.Drawing.Point(168, 178);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(148, 44);
            this.btnStop.TabIndex = 9;
            this.btnStop.Text = "STOP";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // lblHint
            //
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(14, 238);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(302, 64);
            this.lblHint.TabIndex = 10;
            this.lblHint.Text = "운전 중에 슬라이더를 움직이면 즉시 반영됩니다.\r\n속도는 PWM 듀티비 기반 개방루프 제어입니다.";
            //
            // grpStatus
            //
            this.grpStatus.Controls.Add(this.ledRun);
            this.grpStatus.Controls.Add(this.lblLed);
            this.grpStatus.Controls.Add(this.lblStateTitle);
            this.grpStatus.Controls.Add(this.lblState);
            this.grpStatus.Controls.Add(this.lblSetTitle);
            this.grpStatus.Controls.Add(this.lblSetDuty);
            this.grpStatus.Controls.Add(this.lblReportedTitle);
            this.grpStatus.Controls.Add(this.lblReportedDuty);
            this.grpStatus.Controls.Add(this.lblBoardSetpoint);
            this.grpStatus.Location = new System.Drawing.Point(354, 8);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(510, 140);
            this.grpStatus.TabIndex = 1;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "보드 보고 상태";
            //
            // ledRun
            //
            this.ledRun.Location = new System.Drawing.Point(16, 26);
            this.ledRun.Name = "ledRun";
            this.ledRun.Size = new System.Drawing.Size(20, 20);
            this.ledRun.TabIndex = 0;
            //
            // lblLed
            //
            this.lblLed.AutoSize = true;
            this.lblLed.Location = new System.Drawing.Point(42, 28);
            this.lblLed.Name = "lblLed";
            this.lblLed.Size = new System.Drawing.Size(104, 15);
            this.lblLed.TabIndex = 1;
            this.lblLed.Text = "초록 LED (A 운전)";
            //
            // lblStateTitle
            //
            this.lblStateTitle.AutoSize = true;
            this.lblStateTitle.Location = new System.Drawing.Point(16, 64);
            this.lblStateTitle.Name = "lblStateTitle";
            this.lblStateTitle.Size = new System.Drawing.Size(55, 15);
            this.lblStateTitle.TabIndex = 2;
            this.lblStateTitle.Text = "운전 상태";
            //
            // lblState
            //
            this.lblState.AutoSize = true;
            this.lblState.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblState.Location = new System.Drawing.Point(110, 62);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(14, 19);
            this.lblState.TabIndex = 3;
            this.lblState.Text = "-";
            //
            // lblSetTitle
            //
            this.lblSetTitle.AutoSize = true;
            this.lblSetTitle.Location = new System.Drawing.Point(16, 98);
            this.lblSetTitle.Name = "lblSetTitle";
            this.lblSetTitle.Size = new System.Drawing.Size(82, 15);
            this.lblSetTitle.TabIndex = 4;
            this.lblSetTitle.Text = "화면 설정 PWM";
            //
            // lblSetDuty
            //
            this.lblSetDuty.AutoSize = true;
            this.lblSetDuty.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblSetDuty.Location = new System.Drawing.Point(110, 96);
            this.lblSetDuty.Name = "lblSetDuty";
            this.lblSetDuty.Size = new System.Drawing.Size(28, 19);
            this.lblSetDuty.TabIndex = 5;
            this.lblSetDuty.Text = "0%";
            //
            // lblReportedTitle
            //
            this.lblReportedTitle.AutoSize = true;
            this.lblReportedTitle.Location = new System.Drawing.Point(280, 26);
            this.lblReportedTitle.Name = "lblReportedTitle";
            this.lblReportedTitle.Size = new System.Drawing.Size(82, 15);
            this.lblReportedTitle.TabIndex = 6;
            this.lblReportedTitle.Text = "현재 출력 PWM";
            //
            // lblReportedDuty
            //
            this.lblReportedDuty.AutoSize = true;
            this.lblReportedDuty.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblReportedDuty.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblReportedDuty.Location = new System.Drawing.Point(276, 44);
            this.lblReportedDuty.Name = "lblReportedDuty";
            this.lblReportedDuty.Size = new System.Drawing.Size(31, 45);
            this.lblReportedDuty.TabIndex = 7;
            this.lblReportedDuty.Text = "-";
            //
            // lblBoardSetpoint
            //
            this.lblBoardSetpoint.AutoSize = true;
            this.lblBoardSetpoint.ForeColor = System.Drawing.Color.DimGray;
            this.lblBoardSetpoint.Location = new System.Drawing.Point(280, 100);
            this.lblBoardSetpoint.Name = "lblBoardSetpoint";
            this.lblBoardSetpoint.Size = new System.Drawing.Size(83, 15);
            this.lblBoardSetpoint.TabIndex = 8;
            this.lblBoardSetpoint.Text = "보드 설정값 -";
            //
            // grpGraph
            //
            this.grpGraph.Controls.Add(this.graph);
            this.grpGraph.Controls.Add(this.btnClearGraph);
            this.grpGraph.Location = new System.Drawing.Point(354, 154);
            this.grpGraph.Name = "grpGraph";
            this.grpGraph.Size = new System.Drawing.Size(510, 170);
            this.grpGraph.TabIndex = 2;
            this.grpGraph.TabStop = false;
            this.grpGraph.Text = "PWM 변화 그래프 (최근 30초)";
            //
            // graph
            //
            this.graph.LineColor = System.Drawing.Color.ForestGreen;
            this.graph.Location = new System.Drawing.Point(10, 22);
            this.graph.Name = "graph";
            this.graph.Size = new System.Drawing.Size(420, 140);
            this.graph.TabIndex = 0;
            //
            // btnClearGraph
            //
            this.btnClearGraph.Location = new System.Drawing.Point(438, 22);
            this.btnClearGraph.Name = "btnClearGraph";
            this.btnClearGraph.Size = new System.Drawing.Size(62, 28);
            this.btnClearGraph.TabIndex = 1;
            this.btnClearGraph.Text = "지우기";
            this.btnClearGraph.UseVisualStyleBackColor = true;
            this.btnClearGraph.Click += new System.EventHandler(this.btnClearGraph_Click);
            //
            // tmrSend
            //
            this.tmrSend.Interval = 100;
            this.tmrSend.Tick += new System.EventHandler(this.tmrSend_Tick);
            //
            // DriverAControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpGraph);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Name = "DriverAControl";
            this.Size = new System.Drawing.Size(880, 330);
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkDuty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuty)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpGraph.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Label lblDutyTitle;
        private System.Windows.Forms.TrackBar trkDuty;
        private System.Windows.Forms.NumericUpDown numDuty;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.Label lblPresetTitle;
        private System.Windows.Forms.Button btnP30;
        private System.Windows.Forms.Button btnP50;
        private System.Windows.Forms.Button btnP70;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpStatus;
        private DualMotorHmi.Controls.LedIndicator ledRun;
        private System.Windows.Forms.Label lblLed;
        private System.Windows.Forms.Label lblStateTitle;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblSetTitle;
        private System.Windows.Forms.Label lblSetDuty;
        private System.Windows.Forms.Label lblReportedTitle;
        private System.Windows.Forms.Label lblReportedDuty;
        private System.Windows.Forms.Label lblBoardSetpoint;
        private System.Windows.Forms.GroupBox grpGraph;
        private DualMotorHmi.Controls.DutyGraph graph;
        private System.Windows.Forms.Button btnClearGraph;
        private System.Windows.Forms.Timer tmrSend;
    }
}
