using System;
using System.Drawing;
using System.Windows.Forms;
using DualMotorHmi.Protocol;

namespace DualMotorHmi.Controls
{
    /// <summary>
    /// 드라이버 B - 자동 가속·감속·반복 운전 화면 (B 담당)
    /// 패턴 진행은 Arduino가 하고, 이 화면은 시작/정지/설정 명령과 상태 표시만 담당한다.
    /// </summary>
    public partial class DriverBControl : UserControl
    {
        /// <summary>보드로 보낼 명령 (MainForm이 SerialLink로 송신)</summary>
        public event Action<string> CommandRequested;

        private bool _online;
        private bool _locked;
        private bool _running;

        public DriverBControl()
        {
            InitializeComponent();
            UpdatePatternTexts();
            SetAvailability(false, false);
        }

        public void SetAvailability(bool online, bool locked)
        {
            _online = online;
            _locked = locked;
            if (!online)
            {
                _running = false;
                ShowUnknownState();
            }
            UpdateButtons();
        }

        public void ApplyStatus(BStateMessage s)
        {
            _running = s.Running;
            ledRun.On = s.Running;
            lblState.Text = s.Running ? "운전 중" : "정지";
            lblState.ForeColor = s.Running ? Color.RoyalBlue : Color.DimGray;
            lblMode.Text = s.Running ? ModeText(s.Mode) + " / " + PhaseText(s.Phase) : "-";
            lblDuty.Text = s.Duty + "%";
            prgDuty.Value = Math.Max(prgDuty.Minimum, Math.Min(prgDuty.Maximum, s.Duty));
            graph.AddSample(s.Duty);
            UpdateButtons();
        }

        public void ApplyDeviceConfig(BConfigMessage c)
        {
            lblDeviceCfg.Text = string.Format("보드 설정: {0}% ↔ {1}%, {2}%씩, {3}ms 간격",
                                              c.Low, c.High, c.Step, c.IntervalMs);
        }

        /// <summary>보드가 리셋된 뒤 화면의 패턴 설정을 다시 보낸다</summary>
        public void ResendConfig()
        {
            if (TryGetConfig(out string cmd, showError: false)) Raise(cmd);
        }

        // ---------------------------------------------------------------

        private void btnAccel_Click(object sender, EventArgs e) { Raise(Commands.BStart(BMode.Accel)); }
        private void btnDecel_Click(object sender, EventArgs e) { Raise(Commands.BStart(BMode.Decel)); }
        private void btnRepeat_Click(object sender, EventArgs e) { Raise(Commands.BStart(BMode.Repeat)); }
        private void btnStop_Click(object sender, EventArgs e) { Raise(Commands.BStop); }

        private void btnApplyCfg_Click(object sender, EventArgs e)
        {
            if (TryGetConfig(out string cmd, showError: true)) Raise(cmd);
        }

        private void btnClearGraph_Click(object sender, EventArgs e)
        {
            graph.Clear();
        }

        private void cfg_ValueChanged(object sender, EventArgs e)
        {
            UpdatePatternTexts();
        }

        private bool TryGetConfig(out string command, bool showError)
        {
            int low = (int)numLow.Value, high = (int)numHigh.Value;
            command = null;
            if (low >= high)
            {
                if (showError)
                    MessageBox.Show(this, "하한 PWM은 상한 PWM보다 작아야 합니다.", "패턴 설정",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            command = Commands.BConfig(low, high, (int)numStep.Value, (int)numInterval.Value);
            return true;
        }

        private void UpdatePatternTexts()
        {
            int low = (int)numLow.Value, high = (int)numHigh.Value;
            int step = (int)numStep.Value, interval = (int)numInterval.Value;

            btnAccel.Text = string.Format("가속  {0}→{1}%", low, high);
            btnDecel.Text = string.Format("감속  {0}→{1}%", high, low);

            if (low < high)
            {
                int steps = (high - low + step - 1) / step;
                lblEstimate.Text = string.Format("한 구간 {0}단계, 약 {1:0.0}초", steps, steps * interval / 1000.0);
            }
            else
            {
                lblEstimate.Text = "하한 < 상한 이어야 합니다";
            }
        }

        private void UpdateButtons()
        {
            bool canStart = _online && !_locked;
            btnAccel.Enabled = canStart;
            btnDecel.Enabled = canStart;
            btnRepeat.Enabled = canStart;
            btnStop.Enabled = _online;
            grpConfig.Enabled = _online && !_running;   // 운전 중에는 보드가 설정 변경을 거부하므로 잠금
        }

        private void ShowUnknownState()
        {
            ledRun.On = false;
            lblState.Text = "-";
            lblState.ForeColor = Color.DimGray;
            lblMode.Text = "-";
            lblDuty.Text = "-";
            prgDuty.Value = 0;
            lblDeviceCfg.Text = "보드 설정: -";
        }

        private static string ModeText(BMode m)
        {
            switch (m)
            {
                case BMode.Accel: return "가속";
                case BMode.Decel: return "감속";
                default: return "반복";
            }
        }

        private static string PhaseText(BPhase p)
        {
            switch (p)
            {
                case BPhase.Up: return "상승 중";
                case BPhase.Down: return "하강 중";
                default: return "목표 도달·유지";
            }
        }

        private void Raise(string command)
        {
            CommandRequested?.Invoke(command);
        }
    }
}
