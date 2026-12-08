using System;
using System.Drawing;
using System.Windows.Forms;
using DualMotorHmi.Protocol;

namespace DualMotorHmi.Controls
{
    /// <summary>
    /// 드라이버 A - 수동 PWM 속도 제어 화면 (A 담당)
    /// 화면은 명령 문자열만 만들어 CommandRequested로 올리고, 실제 송신은 MainForm이 한다.
    /// </summary>
    public partial class DriverAControl : UserControl
    {
        /// <summary>보드로 보낼 명령 (MainForm이 SerialLink로 송신)</summary>
        public event Action<string> CommandRequested;

        private bool _syncing;        // 슬라이더 ↔ 숫자 상자 동기화 중 재진입 방지
        private int _pendingDuty = -1;

        public DriverAControl()
        {
            InitializeComponent();
            UpdateSetDutyLabel();
            SetAvailability(false, false);
        }

        /// <summary>현재 화면에서 설정한 듀티비</summary>
        public int Duty { get { return trkDuty.Value; } }

        /// <summary>연결 상태·오류 잠금에 따라 버튼 활성화</summary>
        public void SetAvailability(bool online, bool locked)
        {
            grpControl.Enabled = online;
            btnStart.Enabled = online && !locked;
            btnStop.Enabled = online;
            if (!online) ShowUnknownState();
        }

        /// <summary>보드 상태 보고 반영</summary>
        public void ApplyStatus(AStateMessage s)
        {
            ledRun.On = s.Running;
            lblState.Text = s.Running ? "운전 중" : "정지";
            lblState.ForeColor = s.Running ? Color.ForestGreen : Color.DimGray;
            int output = s.Running ? s.Duty : 0;   // 실제 출력 듀티 (정지 중이면 0)
            lblReportedDuty.Text = output + "%";
            lblBoardSetpoint.Text = "보드 설정값 " + s.Duty + "%";
            graph.AddSample(output);
        }

        /// <summary>보드가 리셋된 뒤 화면의 설정값을 다시 보낸다</summary>
        public void ResendSetpoint()
        {
            _pendingDuty = -1;
            tmrSend.Stop();
            Raise(Commands.APwm(Duty));
        }

        // ---------------------------------------------------------------

        private void trkDuty_ValueChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            numDuty.Value = trkDuty.Value;
            _syncing = false;
            QueueDuty();
        }

        private void numDuty_ValueChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            _syncing = true;
            trkDuty.Value = (int)numDuty.Value;
            _syncing = false;
            QueueDuty();
        }

        private void btnPreset_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            trkDuty.Value = Convert.ToInt32(btn.Tag);   // ValueChanged → QueueDuty
            FlushDuty();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            FlushDuty();
            Raise(Commands.AStart);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            Raise(Commands.AStop);
        }

        private void btnClearGraph_Click(object sender, EventArgs e)
        {
            graph.Clear();
        }

        private void tmrSend_Tick(object sender, EventArgs e)
        {
            FlushDuty();
        }

        // 슬라이더를 끄는 동안 명령이 쏟아지지 않도록 100ms에 한 번만 송신
        private void QueueDuty()
        {
            UpdateSetDutyLabel();
            _pendingDuty = trkDuty.Value;
            if (!tmrSend.Enabled) tmrSend.Start();
        }

        private void FlushDuty()
        {
            tmrSend.Stop();
            if (_pendingDuty < 0) return;
            int duty = _pendingDuty;
            _pendingDuty = -1;
            Raise(Commands.APwm(duty));
        }

        private void UpdateSetDutyLabel()
        {
            lblSetDuty.Text = trkDuty.Value + "%";
        }

        private void ShowUnknownState()
        {
            ledRun.On = false;
            lblState.Text = "-";
            lblState.ForeColor = Color.DimGray;
            lblReportedDuty.Text = "-";
            lblBoardSetpoint.Text = "보드 설정값 -";
        }

        private void Raise(string command)
        {
            CommandRequested?.Invoke(command);
        }
    }
}
