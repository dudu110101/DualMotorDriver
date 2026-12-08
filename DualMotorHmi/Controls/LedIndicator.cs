using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DualMotorHmi.Controls
{
    /// <summary>보드 LED 상태를 화면에 보여주는 원형 표시등</summary>
    public class LedIndicator : Control
    {
        private bool _on;
        private Color _onColor = Color.LimeGreen;
        private Color _offColor = Color.Gainsboro;

        public LedIndicator()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(18, 18);
            TabStop = false;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool On
        {
            get { return _on; }
            set { if (_on != value) { _on = value; Invalidate(); } }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "LimeGreen")]
        public Color OnColor
        {
            get { return _onColor; }
            set { _onColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "Gainsboro")]
        public Color OffColor
        {
            get { return _offColor; }
            set { _offColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int d = System.Math.Min(Width, Height) - 2;
            var rect = new Rectangle((Width - d) / 2, (Height - d) / 2, d, d);
            using (var fill = new SolidBrush(_on ? _onColor : _offColor))
            using (var border = new Pen(Color.DimGray))
            {
                e.Graphics.FillEllipse(fill, rect);
                e.Graphics.DrawEllipse(border, rect);
            }
        }
    }
}
