using System;

namespace DualMotorHmi.Protocol
{
    /// <summary>B 자동 운전 모드</summary>
    public enum BMode { Accel, Decel, Repeat }

    /// <summary>B 자동 운전 진행 단계</summary>
    public enum BPhase { Up, Down, Hold }

    /// <summary>보드가 보고하는 오류 상태</summary>
    public enum DeviceError { None, Comm, Sim }

    /// <summary>
    /// PC → Arduino 명령 문자열. 한 줄에 명령 하나, 줄바꿈은 SerialLink가 붙인다.
    /// 문자열 형식을 바꿀 때는 Arduino 스케치와 README.md 프로토콜 표를 같이 고친다.
    /// </summary>
    public static class Commands
    {
        public const string Ping = "PING";
        public const string Bye = "BYE";
        public const string AllStop = "ALL,STOP";
        public const string SimulateError = "ERR,SIM";
        public const string ResetError = "ERR,RESET";

        // ---- 드라이버 A ----
        public const string AStart = "A,START";
        public const string AStop = "A,STOP";

        public static string APwm(int dutyPercent)
        {
            return "A,PWM," + Clamp(dutyPercent, 0, 100);
        }

        // ---- 드라이버 B ----
        public const string BStop = "B,STOP";

        public static string BStart(BMode mode)
        {
            return "B,START," + ToWire(mode);
        }

        public static string BConfig(int low, int high, int step, int intervalMs)
        {
            return string.Format("B,CFG,{0},{1},{2},{3}", low, high, step, intervalMs);
        }

        public static string ToWire(BMode mode)
        {
            switch (mode)
            {
                case BMode.Accel: return "ACCEL";
                case BMode.Decel: return "DECEL";
                case BMode.Repeat: return "REPEAT";
                default: throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        private static int Clamp(int v, int min, int max)
        {
            return v < min ? min : (v > max ? max : v);
        }
    }
}
