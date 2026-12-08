using System;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using DualMotorHmi.Protocol;

namespace DualMotorHmi.Comm
{
    public enum LinkState
    {
        /// <summary>포트 닫힘</summary>
        Disconnected,
        /// <summary>포트는 열렸고 보드의 첫 메시지를 기다리는 중 (Uno는 포트를 열면 약 2초간 리셋됨)</summary>
        WaitingForBoard,
        /// <summary>정상 통신 중</summary>
        Online,
        /// <summary>포트는 열려 있으나 보드 응답이 끊김</summary>
        NoResponse
    }

    /// <summary>
    /// Arduino와의 USB 시리얼 연결.
    /// - 수신 데이터를 줄 단위로 잘라 UI 스레드에서 LineReceived 이벤트로 전달
    /// - 300ms마다 PING을 보내 보드의 워치독을 유지
    /// - 1초 넘게 수신이 없으면 NoResponse 상태로 전환
    /// 반드시 UI 스레드에서 생성·사용한다.
    /// </summary>
    public sealed class SerialLink : IDisposable
    {
        public const int BaudRate = 115200;
        private const int HeartbeatMs = 300;
        private const int ResponseTimeoutMs = 1000;
        private const int MaxBufferChars = 4096;

        private readonly SynchronizationContext _ui;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly StringBuilder _rx = new StringBuilder();
        private SerialPort _port;
        private DateTime _lastRx;

        public LinkState State { get; private set; } = LinkState.Disconnected;
        public bool IsOpen { get { return _port != null && _port.IsOpen; } }
        public string PortName { get { return _port != null ? _port.PortName : null; } }

        /// <summary>보드에서 한 줄 수신 (UI 스레드)</summary>
        public event Action<string> LineReceived;
        /// <summary>보드로 한 줄 송신함 (로그용)</summary>
        public event Action<string> LineSent;
        public event Action<LinkState> StateChanged;
        /// <summary>포트 오류로 연결이 끊김 (USB 분리 등)</summary>
        public event Action<string> Faulted;

        public SerialLink()
        {
            _ui = SynchronizationContext.Current
                  ?? throw new InvalidOperationException("SerialLink는 UI 스레드에서 생성해야 합니다.");
            _timer = new System.Windows.Forms.Timer { Interval = HeartbeatMs };
            _timer.Tick += OnHeartbeat;
        }

        public static string[] GetPortNames()
        {
            string[] names = SerialPort.GetPortNames();
            Array.Sort(names, StringComparer.OrdinalIgnoreCase);
            return names;
        }

        /// <summary>포트를 연다. 실패하면 예외를 그대로 던진다.</summary>
        public void Connect(string portName)
        {
            if (IsOpen) Disconnect(false);

            var port = new SerialPort(portName, BaudRate, Parity.None, 8, StopBits.One)
            {
                Encoding = Encoding.ASCII,
                NewLine = "\n",
                DtrEnable = true,      // 포트를 열 때 Uno를 리셋해 항상 깨끗한 정지 상태에서 시작
                ReadTimeout = 500,
                WriteTimeout = 500
            };
            port.DataReceived += OnDataReceived;
            port.Open();

            _port = port;
            _rx.Clear();
            _lastRx = DateTime.Now;
            SetState(LinkState.WaitingForBoard);
            _timer.Start();
        }

        /// <param name="graceful">true면 닫기 전에 ALL,STOP / BYE를 보내 보드를 정지시키고 워치독을 해제</param>
        public void Disconnect(bool graceful)
        {
            if (graceful && IsOpen && State != LinkState.WaitingForBoard)
            {
                Send(Commands.AllStop);
                Send(Commands.Bye);
            }
            ClosePort();
            SetState(LinkState.Disconnected);
        }

        public bool Send(string line)
        {
            if (!IsOpen) return false;
            try
            {
                _port.Write(line + "\n");
                LineSent?.Invoke(line);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidOperationException
                                       || ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                Fault("송신 실패: " + ex.Message);
                return false;
            }
        }

        // ---------------------------------------------------------------

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // 백그라운드 스레드: 읽기만 하고 처리는 UI 스레드로 넘긴다
            var port = (SerialPort)sender;
            string chunk;
            try
            {
                chunk = port.ReadExisting();
            }
            catch (Exception)
            {
                return;   // 닫히는 중
            }
            _ui.Post(_ => HandleChunk(port, chunk), null);
        }

        private void HandleChunk(SerialPort from, string chunk)
        {
            if (!ReferenceEquals(from, _port)) return;   // 이미 닫은 포트의 늦은 데이터

            _rx.Append(chunk);
            if (_rx.Length > MaxBufferChars) _rx.Clear();   // 줄바꿈 없는 쓰레기 데이터 방지

            while (true)
            {
                string buf = _rx.ToString();
                int nl = buf.IndexOf('\n');
                if (nl < 0) break;

                string line = buf.Substring(0, nl).Trim('\r', ' ', '\0');
                _rx.Remove(0, nl + 1);
                if (line.Length == 0) continue;

                _lastRx = DateTime.Now;
                if (State != LinkState.Online) SetState(LinkState.Online);
                LineReceived?.Invoke(line);
                if (!ReferenceEquals(from, _port)) return;   // 핸들러 안에서 연결을 끊은 경우
            }
        }

        private void OnHeartbeat(object sender, EventArgs e)
        {
            if (!IsOpen) return;

            // 부트로더가 도는 동안은 아무것도 보내지 않고 보드의 첫 메시지를 기다린다
            if (State == LinkState.WaitingForBoard) return;

            if (!Send(Commands.Ping)) return;

            if (State == LinkState.Online && (DateTime.Now - _lastRx).TotalMilliseconds > ResponseTimeoutMs)
                SetState(LinkState.NoResponse);
        }

        private void Fault(string message)
        {
            ClosePort();
            SetState(LinkState.Disconnected);
            Faulted?.Invoke(message);
        }

        private void ClosePort()
        {
            _timer.Stop();
            SerialPort p = _port;
            _port = null;
            _rx.Clear();
            if (p == null) return;

            p.DataReceived -= OnDataReceived;
            try { p.Close(); } catch (Exception) { /* 이미 분리된 포트 */ }
            p.Dispose();
        }

        private void SetState(LinkState state)
        {
            if (State == state) return;
            State = state;
            StateChanged?.Invoke(state);
        }

        public void Dispose()
        {
            ClosePort();
            _timer.Dispose();
        }
    }
}
