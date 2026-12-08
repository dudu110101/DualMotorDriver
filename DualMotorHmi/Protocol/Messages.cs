using System.Globalization;

namespace DualMotorHmi.Protocol
{
    /// <summary>Arduino → PC 메시지 공통 부모</summary>
    public abstract class DeviceMessage
    {
        public string Raw { get; internal set; }
    }

    /// <summary>HELLO,DUAL_DRV,&lt;버전&gt; : 보드 부팅(리셋) 알림</summary>
    public sealed class HelloMessage : DeviceMessage
    {
        public string Version { get; internal set; }
    }

    /// <summary>A,STATE,&lt;RUN|STOP&gt;,&lt;설정 듀티&gt;</summary>
    public sealed class AStateMessage : DeviceMessage
    {
        public bool Running { get; internal set; }
        public int Duty { get; internal set; }
    }

    /// <summary>B,STATE,&lt;RUN|STOP&gt;,&lt;모드&gt;,&lt;단계&gt;,&lt;현재 듀티&gt;</summary>
    public sealed class BStateMessage : DeviceMessage
    {
        public bool Running { get; internal set; }
        public BMode Mode { get; internal set; }
        public BPhase Phase { get; internal set; }
        public int Duty { get; internal set; }
    }

    /// <summary>B,CFG,&lt;하한&gt;,&lt;상한&gt;,&lt;단계&gt;,&lt;간격ms&gt;</summary>
    public sealed class BConfigMessage : DeviceMessage
    {
        public int Low { get; internal set; }
        public int High { get; internal set; }
        public int Step { get; internal set; }
        public int IntervalMs { get; internal set; }
    }

    /// <summary>ERR,STATE,&lt;NONE|COMM|SIM&gt;</summary>
    public sealed class ErrorStateMessage : DeviceMessage
    {
        public DeviceError Error { get; internal set; }
    }

    /// <summary>NAK,&lt;사유&gt; : 보드가 명령을 거부함 (LOCKED, BUSY, BAD_CFG, BAD_CMD, UNKNOWN)</summary>
    public sealed class NakMessage : DeviceMessage
    {
        public string Reason { get; internal set; }
    }

    public static class MessageParser
    {
        /// <summary>한 줄을 해석한다. 모르는 형식이면 null.</summary>
        public static DeviceMessage Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string raw = line.Trim();
            string[] p = raw.ToUpperInvariant().Split(',');

            DeviceMessage msg = null;
            switch (p[0])
            {
                case "HELLO":
                    msg = new HelloMessage { Version = p.Length >= 3 ? p[2] : "?" };
                    break;

                case "A":
                    if (p.Length == 4 && p[1] == "STATE" && TryInt(p[3], out int aDuty))
                        msg = new AStateMessage { Running = p[2] == "RUN", Duty = aDuty };
                    break;

                case "B":
                    if (p.Length == 6 && p[1] == "STATE"
                        && TryMode(p[3], out BMode mode) && TryPhase(p[4], out BPhase phase)
                        && TryInt(p[5], out int bDuty))
                    {
                        msg = new BStateMessage { Running = p[2] == "RUN", Mode = mode, Phase = phase, Duty = bDuty };
                    }
                    else if (p.Length == 6 && p[1] == "CFG"
                        && TryInt(p[2], out int lo) && TryInt(p[3], out int hi)
                        && TryInt(p[4], out int st) && TryInt(p[5], out int iv))
                    {
                        msg = new BConfigMessage { Low = lo, High = hi, Step = st, IntervalMs = iv };
                    }
                    break;

                case "ERR":
                    if (p.Length == 3 && p[1] == "STATE")
                    {
                        DeviceError err = p[2] == "COMM" ? DeviceError.Comm
                                        : p[2] == "SIM" ? DeviceError.Sim
                                        : DeviceError.None;
                        msg = new ErrorStateMessage { Error = err };
                    }
                    break;

                case "NAK":
                    msg = new NakMessage { Reason = p.Length >= 2 ? p[1] : "?" };
                    break;
            }

            if (msg != null) msg.Raw = raw;
            return msg;
        }

        /// <summary>주기적으로 오는 상태 보고·PING인지 (로그 필터용)</summary>
        public static bool IsPeriodic(string line)
        {
            return line.Contains(",STATE,") || line == Commands.Ping;
        }

        private static bool TryInt(string s, out int value)
        {
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryMode(string s, out BMode mode)
        {
            switch (s)
            {
                case "ACCEL": mode = BMode.Accel; return true;
                case "DECEL": mode = BMode.Decel; return true;
                case "REPEAT": mode = BMode.Repeat; return true;
                default: mode = BMode.Accel; return false;
            }
        }

        private static bool TryPhase(string s, out BPhase phase)
        {
            switch (s)
            {
                case "UP": phase = BPhase.Up; return true;
                case "DOWN": phase = BPhase.Down; return true;
                case "HOLD": phase = BPhase.Hold; return true;
                default: phase = BPhase.Hold; return false;
            }
        }
    }
}
