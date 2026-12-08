using System;
using System.Drawing;
using System.Windows.Forms;
using DualMotorHmi.Comm;
using DualMotorHmi.Protocol;
using LinkState = DualMotorHmi.Comm.LinkState;   // System.Windows.Forms.LinkState와 이름 충돌 방지

namespace DualMotorHmi
{
    /// <summary>
    /// 통합 HMI 메인 화면 (공통 담당)
    /// - 상단: COM 연결, 보드 LED 상태, 비상 정지, 모의 오류/해제
    /// - 탭: 드라이버 A(수동 PWM) / 드라이버 B(자동 가감속)
    /// - 하단: 통신 로그
    /// 탭 화면이 올리는 명령을 SerialLink로 보내고, 수신한 메시지를 각 탭으로 나눠준다.
    /// </summary>
    public partial class MainForm : Form
    {
        private const int MaxLogLines = 500;

        private readonly SerialLink _link;
        private DeviceError _deviceError = DeviceError.None;
        private bool _hasErrorReport;   // 연결 후 ERR,STATE를 한 번이라도 받았는지

        public MainForm()
        {
            InitializeComponent();

            _link = new SerialLink();   // InitializeComponent 이후라 UI 스레드 컨텍스트가 준비됨
            _link.LineReceived += OnLineReceived;
            _link.LineSent += OnLineSent;
            _link.StateChanged += OnLinkStateChanged;
            _link.Faulted += OnLinkFaulted;

            driverA.CommandRequested += SendCommand;
            driverB.CommandRequested += SendCommand;

            RefreshPorts();
            UpdateUi();
        }

        // ================================================================
        // 연결
        // ================================================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_link.IsOpen)
            {
                _link.Disconnect(graceful: true);
                return;
            }

            if (cboPort.SelectedItem == null)
            {
                MessageBox.Show(this, "COM 포트를 선택하세요.", "연결", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string port = cboPort.SelectedItem.ToString();
            try
            {
                _link.Connect(port);
                Log("SYS", port + " 열림 - 보드 응답 대기 중 (Uno 리셋 약 2초)");
            }
            catch (Exception ex)
            {
                Log("SYS", port + " 열기 실패: " + ex.Message);
                MessageBox.Show(this, port + " 포트를 열 수 없습니다.\n\n" + ex.Message +
                                "\n\n시리얼 모니터 등 다른 프로그램이 포트를 쓰고 있는지 확인하세요.",
                                "연결 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshPorts()
        {
            object prev = cboPort.SelectedItem;
            cboPort.Items.Clear();
            cboPort.Items.AddRange(SerialLink.GetPortNames());
            if (prev != null && cboPort.Items.Contains(prev)) cboPort.SelectedItem = prev;
            else if (cboPort.Items.Count > 0) cboPort.SelectedIndex = cboPort.Items.Count - 1;   // 보통 마지막이 Arduino
        }

        private void OnLinkStateChanged(LinkState state)
        {
            switch (state)
            {
                case LinkState.Online:
                    Log("SYS", "보드 통신 정상");
                    break;
                case LinkState.NoResponse:
                    Log("SYS", "보드 응답 없음 - 보드는 1.5초 후 스스로 전체 정지합니다");
                    break;
                case LinkState.Disconnected:
                    Log("SYS", "연결 해제");
                    _hasErrorReport = false;
                    _deviceError = DeviceError.None;
                    ledA.On = ledB.On = ledErr.On = false;
                    break;
            }
            UpdateUi();
        }

        private void OnLinkFaulted(string message)
        {
            Log("SYS", message);
            MessageBox.Show(this, "보드와의 연결이 끊어졌습니다.\n" + message +
                            "\n\nUSB 케이블을 확인한 뒤 다시 연결하세요. 보드는 통신이 끊기면 스스로 모터를 정지합니다.",
                            "통신 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ================================================================
        // 송수신
        // ================================================================

        private void SendCommand(string command)
        {
            if (!_link.Send(command))
                Log("SYS", "송신 불가 (미연결): " + command);
        }

        private void OnLineSent(string line)
        {
            if (chkShowPeriodic.Checked || !MessageParser.IsPeriodic(line))
                Log("TX", line);
        }

        private void OnLineReceived(string line)
        {
            if (chkShowPeriodic.Checked || !MessageParser.IsPeriodic(line))
                Log("RX", line);

            DeviceMessage msg = MessageParser.Parse(line);
            if (msg == null)
            {
                return;   // 모르는 줄은 로그에만 남김 (부팅 잡음 등)
            }

            if (msg is HelloMessage hello)
            {
                Log("SYS", "보드 시작 (펌웨어 v" + hello.Version + ") - 화면 설정값을 보드로 전송");
                driverB.ResendConfig();
                driverA.ResendSetpoint();
            }
            else if (msg is AStateMessage a)
            {
                driverA.ApplyStatus(a);
                ledA.On = a.Running;
            }
            else if (msg is BStateMessage b)
            {
                driverB.ApplyStatus(b);
                ledB.On = b.Running;
            }
            else if (msg is BConfigMessage cfg)
            {
                driverB.ApplyDeviceConfig(cfg);
            }
            else if (msg is ErrorStateMessage err)
            {
                bool changed = !_hasErrorReport || err.Error != _deviceError;
                _hasErrorReport = true;
                _deviceError = err.Error;
                ledErr.On = err.Error != DeviceError.None;
                if (changed) UpdateUi();
            }
            else if (msg is NakMessage nak)
            {
                Log("SYS", "보드가 명령을 거부함: " + NakText(nak.Reason));
            }
        }

        // ================================================================
        // 공통 버튼
        // ================================================================

        private void btnEStop_Click(object sender, EventArgs e)
        {
            SendCommand(Commands.AllStop);
        }

        private void btnSimError_Click(object sender, EventArgs e)
        {
            SendCommand(Commands.SimulateError);
        }

        private void btnResetError_Click(object sender, EventArgs e)
        {
            SendCommand(Commands.ResetError);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 프로그램을 닫을 때 모터를 세우고 보드 워치독을 해제
            if (_link.IsOpen) _link.Disconnect(graceful: true);
            _link.Dispose();
        }

        // ================================================================
        // 화면 갱신
        // ================================================================

        private void UpdateUi()
        {
            LinkState state = _link.State;
            bool open = _link.IsOpen;
            bool online = state == LinkState.Online;
            bool locked = _deviceError != DeviceError.None;

            btnConnect.Text = open ? "연결 해제" : "연결";
            cboPort.Enabled = !open;
            btnRefresh.Enabled = !open;

            switch (state)
            {
                case LinkState.Disconnected:
                    SetLinkLabel("미연결", Color.DimGray);
                    break;
                case LinkState.WaitingForBoard:
                    SetLinkLabel(_link.PortName + " - 보드 응답 대기 중…", Color.DarkOrange);
                    break;
                case LinkState.Online:
                    SetLinkLabel(_link.PortName + " - 통신 정상", Color.ForestGreen);
                    break;
                case LinkState.NoResponse:
                    SetLinkLabel(_link.PortName + " - 응답 없음! (보드 자체 정지)", Color.Red);
                    break;
            }

            if (!online && state != LinkState.NoResponse)
            {
                lblDeviceError.Text = "-";
                lblDeviceError.ForeColor = Color.DimGray;
            }
            else
            {
                switch (_deviceError)
                {
                    case DeviceError.None:
                        lblDeviceError.Text = "정상";
                        lblDeviceError.ForeColor = Color.ForestGreen;
                        break;
                    case DeviceError.Comm:
                        lblDeviceError.Text = "통신 오류로 전체 정지됨 → [오류 해제] 필요";
                        lblDeviceError.ForeColor = Color.Red;
                        break;
                    case DeviceError.Sim:
                        lblDeviceError.Text = "모의 오류로 전체 정지됨 → [오류 해제] 필요";
                        lblDeviceError.ForeColor = Color.Red;
                        break;
                }
            }

            btnEStop.Enabled = open;
            btnSimError.Enabled = online && !locked;
            btnResetError.Enabled = online && locked;

            driverA.SetAvailability(online, locked);
            driverB.SetAvailability(online, locked);
        }

        private void SetLinkLabel(string text, Color color)
        {
            lblLink.Text = text;
            lblLink.ForeColor = color;
        }

        private void Log(string kind, string text)
        {
            string line = DateTime.Now.ToString("HH:mm:ss.fff") + "  " + kind.PadRight(3) + "  " + text;
            lstLog.BeginUpdate();
            lstLog.Items.Add(line);
            while (lstLog.Items.Count > MaxLogLines) lstLog.Items.RemoveAt(0);
            lstLog.TopIndex = lstLog.Items.Count - 1;
            lstLog.EndUpdate();
        }

        private static string NakText(string reason)
        {
            switch (reason)
            {
                case "LOCKED": return "오류 상태라 운전 불가 (오류 해제 필요)";
                case "BUSY": return "B 운전 중에는 설정 변경 불가";
                case "BAD_CFG": return "B 패턴 설정값 범위 오류";
                case "BAD_CMD": return "명령 형식 오류";
                case "UNKNOWN": return "알 수 없는 명령";
                default: return reason;
            }
        }
    }
}
