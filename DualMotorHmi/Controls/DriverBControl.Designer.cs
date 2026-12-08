namespace DualMotorHmi.Controls
{
    partial class DriverBControl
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
            this.grpMode = new System.Windows.Forms.GroupBox();
            this.btnAccel = new System.Windows.Forms.Button();
            this.btnDecel = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblEstimate = new System.Windows.Forms.Label();
            this.grpConfig = new System.Windows.Forms.GroupBox();
            this.lblLow = new System.Windows.Forms.Label();
            this.numLow = new System.Windows.Forms.NumericUpDown();
            this.lblHigh = new System.Windows.Forms.Label();
            this.numHigh = new System.Windows.Forms.NumericUpDown();
            this.lblStep = new System.Windows.Forms.Label();
            this.numStep = new System.Windows.Forms.NumericUpDown();
            this.lblInterval = new System.Windows.Forms.Label();
            this.numInterval = new System.Windows.Forms.NumericUpDown();
            this.btnApplyCfg = new System.Windows.Forms.Button();
            this.lblDeviceCfg = new System.Windows.Forms.Label();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.ledRun = new DualMotorHmi.Controls.LedIndicator();
            this.lblLed = new System.Windows.Forms.Label();
            this.lblStateTitle = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblModeTitle = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblDutyTitle = new System.Windows.Forms.Label();
            this.lblDuty = new System.Windows.Forms.Label();
            this.prgDuty = new System.Windows.Forms.ProgressBar();
            this.grpGraph = new System.Windows.Forms.GroupBox();
            this.graph = new DualMotorHmi.Controls.DutyGraph();
            this.btnClearGraph = new System.Windows.Forms.Button();
            this.grpMode.SuspendLayout();
            this.grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).BeginInit();
            this.grpStatus.SuspendLayout();
            this.grpGraph.SuspendLayout();
            this.SuspendLayout();
            //
            // grpMode
            //
            this.grpMode.Controls.Add(this.btnAccel);
            this.grpMode.Controls.Add(this.btnDecel);
            this.grpMode.Controls.Add(this.btnRepeat);
            this.grpMode.Controls.Add(this.btnStop);
            this.grpMode.Controls.Add(this.lblEstimate);
            this.grpMode.Location = new System.Drawing.Point(12, 8);
            this.grpMode.Name = "grpMode";
            this.grpMode.Size = new System.Drawing.Size(330, 140);
            this.grpMode.TabIndex = 0;
            this.grpMode.TabStop = false;
            this.grpMode.Text = "자동 운전 패턴";
            //
            // btnAccel
            //
            this.btnAccel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnAccel.Location = new System.Drawing.Point(14, 24);
            this.btnAccel.Name = "btnAccel";
            this.btnAccel.Size = new System.Drawing.Size(148, 38);
            this.btnAccel.TabIndex = 0;
            this.btnAccel.Text = "가속";
            this.btnAccel.UseVisualStyleBackColor = false;
            this.btnAccel.Click += new System.EventHandler(this.btnAccel_Click);
            //
            // btnDecel
            //
            this.btnDecel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnDecel.Location = new System.Drawing.Point(168, 24);
            this.btnDecel.Name = "btnDecel";
            this.btnDecel.Size = new System.Drawing.Size(148, 38);
            this.btnDecel.TabIndex = 1;
            this.btnDecel.Text = "감속";
            this.btnDecel.UseVisualStyleBackColor = false;
            this.btnDecel.Click += new System.EventHandler(this.btnDecel_Click);
            //
            // btnRepeat
            //
            this.btnRepeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnRepeat.Location = new System.Drawing.Point(14, 68);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(148, 38);
            this.btnRepeat.TabIndex = 2;
            this.btnRepeat.Text = "반복 (가속↔감속)";
            this.btnRepeat.UseVisualStyleBackColor = false;
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            //
            // btnStop
            //
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnStop.Location = new System.Drawing.Point(168, 68);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(148, 38);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "STOP";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // lblEstimate
            //
            this.lblEstimate.AutoSize = true;
            this.lblEstimate.ForeColor = System.Drawing.Color.DimGray;
            this.lblEstimate.Location = new System.Drawing.Point(14, 114);
            this.lblEstimate.Name = "lblEstimate";
            this.lblEstimate.Size = new System.Drawing.Size(12, 15);
            this.lblEstimate.TabIndex = 4;
            this.lblEstimate.Text = "-";
            //
            // grpConfig
            //
            this.grpConfig.Controls.Add(this.lblLow);
            this.grpConfig.Controls.Add(this.numLow);
            this.grpConfig.Controls.Add(this.lblHigh);
            this.grpConfig.Controls.Add(this.numHigh);
            this.grpConfig.Controls.Add(this.lblStep);
            this.grpConfig.Controls.Add(this.numStep);
            this.grpConfig.Controls.Add(this.lblInterval);
            this.grpConfig.Controls.Add(this.numInterval);
            this.grpConfig.Controls.Add(this.btnApplyCfg);
            this.grpConfig.Controls.Add(this.lblDeviceCfg);
            this.grpConfig.Location = new System.Drawing.Point(12, 154);
            this.grpConfig.Name = "grpConfig";
            this.grpConfig.Size = new System.Drawing.Size(330, 170);
            this.grpConfig.TabIndex = 1;
            this.grpConfig.TabStop = false;
            this.grpConfig.Text = "패턴 설정 (정지 상태에서만 변경)";
            //
            // lblLow
            //
            this.lblLow.AutoSize = true;
            this.lblLow.Location = new System.Drawing.Point(14, 26);
            this.lblLow.Name = "lblLow";
            this.lblLow.Size = new System.Drawing.Size(70, 15);
            this.lblLow.TabIndex = 0;
            this.lblLow.Text = "하한 PWM %";
            //
            // numLow
            //
            this.numLow.Location = new System.Drawing.Point(110, 22);
            this.numLow.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numLow.Name = "numLow";
            this.numLow.Size = new System.Drawing.Size(70, 23);
            this.numLow.TabIndex = 1;
            this.numLow.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numLow.Value = new decimal(new int[] { 20, 0, 0, 0 });
            this.numLow.ValueChanged += new System.EventHandler(this.cfg_ValueChanged);
            //
            // lblHigh
            //
            this.lblHigh.AutoSize = true;
            this.lblHigh.Location = new System.Drawing.Point(14, 54);
            this.lblHigh.Name = "lblHigh";
            this.lblHigh.Size = new System.Drawing.Size(70, 15);
            this.lblHigh.TabIndex = 2;
            this.lblHigh.Text = "상한 PWM %";
            //
            // numHigh
            //
            this.numHigh.Location = new System.Drawing.Point(110, 50);
            this.numHigh.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numHigh.Name = "numHigh";
            this.numHigh.Size = new System.Drawing.Size(70, 23);
            this.numHigh.TabIndex = 3;
            this.numHigh.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numHigh.Value = new decimal(new int[] { 80, 0, 0, 0 });
            this.numHigh.ValueChanged += new System.EventHandler(this.cfg_ValueChanged);
            //
            // lblStep
            //
            this.lblStep.AutoSize = true;
            this.lblStep.Location = new System.Drawing.Point(14, 82);
            this.lblStep.Name = "lblStep";
            this.lblStep.Size = new System.Drawing.Size(70, 15);
            this.lblStep.TabIndex = 4;
            this.lblStep.Text = "단계 증감 %";
            //
            // numStep
            //
            this.numStep.Location = new System.Drawing.Point(110, 78);
            this.numStep.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numStep.Name = "numStep";
            this.numStep.Size = new System.Drawing.Size(70, 23);
            this.numStep.TabIndex = 5;
            this.numStep.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numStep.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numStep.ValueChanged += new System.EventHandler(this.cfg_ValueChanged);
            //
            // lblInterval
            //
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(14, 110);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(78, 15);
            this.lblInterval.TabIndex = 6;
            this.lblInterval.Text = "단계 간격 ms";
            //
            // numInterval
            //
            this.numInterval.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numInterval.Location = new System.Drawing.Point(110, 106);
            this.numInterval.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numInterval.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numInterval.Name = "numInterval";
            this.numInterval.Size = new System.Drawing.Size(70, 23);
            this.numInterval.TabIndex = 7;
            this.numInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numInterval.Value = new decimal(new int[] { 200, 0, 0, 0 });
            this.numInterval.ValueChanged += new System.EventHandler(this.cfg_ValueChanged);
            //
            // btnApplyCfg
            //
            this.btnApplyCfg.Location = new System.Drawing.Point(196, 22);
            this.btnApplyCfg.Name = "btnApplyCfg";
            this.btnApplyCfg.Size = new System.Drawing.Size(120, 107);
            this.btnApplyCfg.TabIndex = 8;
            this.btnApplyCfg.Text = "설정 적용";
            this.btnApplyCfg.UseVisualStyleBackColor = true;
            this.btnApplyCfg.Click += new System.EventHandler(this.btnApplyCfg_Click);
            //
            // lblDeviceCfg
            //
            this.lblDeviceCfg.AutoSize = true;
            this.lblDeviceCfg.ForeColor = System.Drawing.Color.DimGray;
            this.lblDeviceCfg.Location = new System.Drawing.Point(14, 142);
            this.lblDeviceCfg.Name = "lblDeviceCfg";
            this.lblDeviceCfg.Size = new System.Drawing.Size(70, 15);
            this.lblDeviceCfg.TabIndex = 9;
            this.lblDeviceCfg.Text = "보드 설정: -";
            //
            // grpStatus
            //
            this.grpStatus.Controls.Add(this.ledRun);
            this.grpStatus.Controls.Add(this.lblLed);
            this.grpStatus.Controls.Add(this.lblStateTitle);
            this.grpStatus.Controls.Add(this.lblState);
            this.grpStatus.Controls.Add(this.lblModeTitle);
            this.grpStatus.Controls.Add(this.lblMode);
            this.grpStatus.Controls.Add(this.lblDutyTitle);
            this.grpStatus.Controls.Add(this.lblDuty);
            this.grpStatus.Controls.Add(this.prgDuty);
            this.grpStatus.Location = new System.Drawing.Point(354, 8);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(510, 140);
            this.grpStatus.TabIndex = 2;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "보드 보고 상태";
            //
            // ledRun
            //
            this.ledRun.Location = new System.Drawing.Point(16, 26);
            this.ledRun.Name = "ledRun";
            this.ledRun.OnColor = System.Drawing.Color.DodgerBlue;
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
            this.lblLed.Text = "파랑 LED (B 운전)";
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
            this.lblState.Location = new System.Drawing.Point(96, 62);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(14, 19);
            this.lblState.TabIndex = 3;
            this.lblState.Text = "-";
            //
            // lblModeTitle
            //
            this.lblModeTitle.AutoSize = true;
            this.lblModeTitle.Location = new System.Drawing.Point(16, 98);
            this.lblModeTitle.Name = "lblModeTitle";
            this.lblModeTitle.Size = new System.Drawing.Size(60, 15);
            this.lblModeTitle.TabIndex = 4;
            this.lblModeTitle.Text = "모드/단계";
            //
            // lblMode
            //
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblMode.Location = new System.Drawing.Point(96, 96);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(14, 19);
            this.lblMode.TabIndex = 5;
            this.lblMode.Text = "-";
            //
            // lblDutyTitle
            //
            this.lblDutyTitle.AutoSize = true;
            this.lblDutyTitle.Location = new System.Drawing.Point(280, 26);
            this.lblDutyTitle.Name = "lblDutyTitle";
            this.lblDutyTitle.Size = new System.Drawing.Size(82, 15);
            this.lblDutyTitle.TabIndex = 6;
            this.lblDutyTitle.Text = "현재 출력 PWM";
            //
            // lblDuty
            //
            this.lblDuty.AutoSize = true;
            this.lblDuty.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblDuty.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDuty.Location = new System.Drawing.Point(276, 44);
            this.lblDuty.Name = "lblDuty";
            this.lblDuty.Size = new System.Drawing.Size(31, 45);
            this.lblDuty.TabIndex = 7;
            this.lblDuty.Text = "-";
            //
            // prgDuty
            //
            this.prgDuty.Location = new System.Drawing.Point(280, 100);
            this.prgDuty.Name = "prgDuty";
            this.prgDuty.Size = new System.Drawing.Size(212, 20);
            this.prgDuty.TabIndex = 8;
            //
            // grpGraph
            //
            this.grpGraph.Controls.Add(this.graph);
            this.grpGraph.Controls.Add(this.btnClearGraph);
            this.grpGraph.Location = new System.Drawing.Point(354, 154);
            this.grpGraph.Name = "grpGraph";
            this.grpGraph.Size = new System.Drawing.Size(510, 170);
            this.grpGraph.TabIndex = 3;
            this.grpGraph.TabStop = false;
            this.grpGraph.Text = "PWM 변화 그래프 (최근 30초)";
            //
            // graph
            //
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
            // DriverBControl
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpMode);
            this.Controls.Add(this.grpConfig);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.grpGraph);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Name = "DriverBControl";
            this.Size = new System.Drawing.Size(880, 330);
            this.grpMode.ResumeLayout(false);
            this.grpMode.PerformLayout();
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInterval)).EndInit();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.grpGraph.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpMode;
        private System.Windows.Forms.Button btnAccel;
        private System.Windows.Forms.Button btnDecel;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblEstimate;
        private System.Windows.Forms.GroupBox grpConfig;
        private System.Windows.Forms.Label lblLow;
        private System.Windows.Forms.NumericUpDown numLow;
        private System.Windows.Forms.Label lblHigh;
        private System.Windows.Forms.NumericUpDown numHigh;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.NumericUpDown numStep;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numInterval;
        private System.Windows.Forms.Button btnApplyCfg;
        private System.Windows.Forms.Label lblDeviceCfg;
        private System.Windows.Forms.GroupBox grpStatus;
        private DualMotorHmi.Controls.LedIndicator ledRun;
        private System.Windows.Forms.Label lblLed;
        private System.Windows.Forms.Label lblStateTitle;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblModeTitle;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblDutyTitle;
        private System.Windows.Forms.Label lblDuty;
        private System.Windows.Forms.ProgressBar prgDuty;
        private System.Windows.Forms.GroupBox grpGraph;
        private DualMotorHmi.Controls.DutyGraph graph;
        private System.Windows.Forms.Button btnClearGraph;
    }
}
