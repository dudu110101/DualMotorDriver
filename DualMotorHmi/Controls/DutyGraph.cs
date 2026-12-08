using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DualMotorHmi.Controls
{
    /// <summary>최근 N초 동안의 PWM 듀티비(0~100%) 변화를 그리는 간단한 실시간 그래프</summary>
    public class DutyGraph : Control
    {
        private struct Sample
        {
            public DateTime Time;
            public int Duty;
        }

        private readonly List<Sample> _samples = new List<Sample>();
        private int _windowSeconds = 30;
        private Color _lineColor = Color.RoyalBlue;

        public DutyGraph()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        [Category("Behavior"), DefaultValue(30)]
        public int WindowSeconds
        {
            get { return _windowSeconds; }
            set { _windowSeconds = Math.Max(5, value); Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "RoyalBlue")]
        public Color LineColor
        {
            get { return _lineColor; }
            set { _lineColor = value; Invalidate(); }
        }

        public void AddSample(int duty)
        {
            DateTime now = DateTime.Now;
            _samples.Add(new Sample { Time = now, Duty = Math.Max(0, Math.Min(100, duty)) });

            DateTime cutoff = now.AddSeconds(-(_windowSeconds + 1));
            int old = _samples.FindIndex(s => s.Time >= cutoff);
            if (old > 0) _samples.RemoveRange(0, old);

            Invalidate();
        }

        public void Clear()
        {
            _samples.Clear();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var plot = new Rectangle(38, 8, Math.Max(10, Width - 38 - 10), Math.Max(10, Height - 8 - 22));

            using (var gridPen = new Pen(Color.FromArgb(225, 225, 225)))
            using (var axisPen = new Pen(Color.Gray))
            using (var textBrush = new SolidBrush(Color.DimGray))
            {
                // 가로 눈금 0~100%
                for (int pct = 0; pct <= 100; pct += 20)
                {
                    int y = plot.Bottom - pct * plot.Height / 100;
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    g.DrawString(pct + "%", Font, textBrush, 2, y - Font.Height / 2);
                }

                // 세로 눈금 (10초 간격)
                for (int sec = 0; sec <= _windowSeconds; sec += 10)
                {
                    int x = plot.Right - sec * plot.Width / _windowSeconds;
                    g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                    string label = sec == 0 ? "현재" : "-" + sec + "s";
                    SizeF sz = g.MeasureString(label, Font);
                    g.DrawString(label, Font, textBrush, x - sz.Width / 2, plot.Bottom + 3);
                }

                g.DrawRectangle(axisPen, plot);
            }

            if (_samples.Count < 2) return;

            DateTime now = DateTime.Now;
            var points = new List<PointF>(_samples.Count);
            foreach (Sample s in _samples)
            {
                double age = (now - s.Time).TotalSeconds;
                if (age > _windowSeconds) continue;
                float x = (float)(plot.Right - age * plot.Width / _windowSeconds);
                float y = plot.Bottom - s.Duty * plot.Height / 100f;
                points.Add(new PointF(x, y));
            }
            if (points.Count < 2) return;

            g.SetClip(plot);
            using (var linePen = new Pen(_lineColor, 2f))
            {
                g.DrawLines(linePen, points.ToArray());
            }
            g.ResetClip();
        }
    }
}
