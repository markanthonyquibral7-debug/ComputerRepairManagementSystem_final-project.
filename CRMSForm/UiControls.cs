#nullable disable
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CRMSForm
{
    /// <summary>Page header: the banner picture under a navy gradient so the title text stays readable.</summary>
    internal class BannerPanel : Panel
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image BackgroundPicture { get; set; }

        public BannerPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.NavyDark;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle r = ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;

            Graphics g = e.Graphics;
            if (BackgroundPicture != null)
            {
                // "Cover" fit: fill the whole banner, crop the overflow.
                float scale = Math.Max((float)r.Width / BackgroundPicture.Width, (float)r.Height / BackgroundPicture.Height);
                float w = BackgroundPicture.Width * scale;
                float h = BackgroundPicture.Height * scale;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(BackgroundPicture, (r.Width - w) / 2f, (r.Height - h) / 2f, w, h);
            }

            using (var br = new LinearGradientBrush(r, Color.FromArgb(245, Theme.NavyDark), Color.FromArgb(95, Theme.Navy), 0f))
            {
                g.FillRectangle(br, r);
            }
        }
    }

    /// <summary>White rounded "card" with a thin border. Transparent background so the corners blend in.</summary>
    internal class CardPanel : Panel
    {
        [DefaultValue(12)]
        public int CornerRadius { get; set; } = 12;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            using (var fill = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.Border))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    /// <summary>Flat rounded button with hover / pressed / disabled states.</summary>
    internal class RoundButton : Button
    {
        private bool _hover;
        private bool _down;

        /// <summary>Primary = solid blue. Otherwise a white outlined button.</summary>
        [DefaultValue(true)]
        public bool Primary { get; set; } = true;

        /// <summary>Red variant (for destructive actions like Delete). Used together with Primary.</summary>
        [DefaultValue(false)]
        public bool Danger { get; set; }

        [DefaultValue(8)]
        public int CornerRadius { get; set; } = 8;

        public RoundButton()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 10F);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill, border, text;
            if (!Enabled)
            {
                fill = Primary ? Color.FromArgb(203, 213, 225) : Color.FromArgb(248, 250, 252);
                border = Theme.Border;
                text = Color.FromArgb(148, 163, 184);
            }
            else if (Primary)
            {
                fill = Danger
                    ? (_down ? Color.FromArgb(153, 27, 27) : _hover ? Color.FromArgb(185, 28, 28) : Theme.Danger)
                    : (_down ? Theme.AccentDown : _hover ? Theme.AccentHover : Theme.Accent);
                border = fill;
                text = Color.White;
            }
            else
            {
                fill = _down ? Color.FromArgb(226, 232, 240) : _hover ? Color.FromArgb(241, 245, 249) : Color.White;
                border = Color.FromArgb(203, 213, 225);
                text = Theme.TextPrimary;
            }

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundedRect(r, CornerRadius))
            using (var br = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }

            if (Focused && ShowFocusCues && Enabled)
            {
                var inner = new Rectangle(3, 3, Width - 7, Height - 7);
                using (var path = Theme.RoundedRect(inner, Math.Max(CornerRadius - 3, 0)))
                using (var pen = new Pen(Color.FromArgb(Primary ? 170 : 255, Primary ? Color.White : Theme.Accent), 1.5f))
                {
                    g.DrawPath(pen, path);
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Sidebar navigation entry with an icon glyph and an "active" highlight.</summary>
    internal class NavButton : Button
    {
        private bool _hover;
        private bool _active;

        /// <summary>A Segoe MDL2 Assets glyph, e.g. "\uE77B".</summary>
        [DefaultValue("")]
        public string IconGlyph { get; set; } = "";

        [DefaultValue(false)]
        public bool Active
        {
            get => _active;
            set { _active = value; Invalidate(); }
        }

        public NavButton()
        {
            // Solid (non-transparent) background: a transparent button re-paints its parent's content
            // (e.g. the "CRMS" logo) inside itself and never erases old text, which caused the doubled text.
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Theme.NavyDark;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 10.5F);
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : BackColor);   // erase whatever was drawn before
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Active || _hover)
            {
                using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 10))
                using (var br = new SolidBrush(Color.FromArgb(Active ? 36 : 18, Color.White)))
                {
                    g.FillPath(br, path);
                }
            }

            if (Active)
            {
                using (var path = Theme.RoundedRect(new Rectangle(0, 10, 4, Height - 21), 2))
                using (var br = new SolidBrush(Color.FromArgb(96, 165, 250)))
                {
                    g.FillPath(br, path);
                }
            }

            Color text = !Enabled ? Color.FromArgb(100, 116, 139)
                : Active ? Color.White : Color.FromArgb(190, 204, 228);

            if (!string.IsNullOrEmpty(IconGlyph))
            {
                using (var iconFont = new Font("Segoe MDL2 Assets", 12F))
                {
                    TextRenderer.DrawText(g, IconGlyph, iconFont, new Rectangle(18, 0, 30, Height), text,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(54, 0, Width - 60, Height), text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Colored pill that shows a repair status ("- " placeholder is drawn as plain text).</summary>
    internal class StatusBadge : Label
    {
        private Color _badgeColor = Theme.Neutral;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BadgeColor
        {
            get => _badgeColor;
            set { _badgeColor = value; Invalidate(); }
        }

        public StatusBadge()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            AutoSize = false;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 10F);
            UpdateSize();
        }

        public void SetStatus(string status)
        {
            Text = status;
            BadgeColor = Theme.StatusColor(status);
        }

        private bool IsPlaceholder => string.IsNullOrEmpty(Text) || Text == "-";

        private void UpdateSize()
        {
            if (IsPlaceholder)
            {
                Size = new Size(40, 30);
                return;
            }
            Size textSize = TextRenderer.MeasureText(Text, Font);
            Size = new Size(textSize.Width + 44, 30);
        }

        protected override void OnTextChanged(EventArgs e) { UpdateSize(); base.OnTextChanged(e); }
        protected override void OnFontChanged(EventArgs e) { UpdateSize(); base.OnFontChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (IsPlaceholder)
            {
                TextRenderer.DrawText(g, "-", Font, ClientRectangle, Theme.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Theme.RoundedRect(r, Height / 2))
            using (var br = new SolidBrush(Theme.Tint(_badgeColor)))
            {
                g.FillPath(br, path);
            }

            using (var dot = new SolidBrush(_badgeColor))
            {
                g.FillEllipse(dot, 14, (Height - 8) / 2, 8, 8);
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(28, 0, Width - 30, Height), _badgeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>Four-step progress tracker: Diagnosing -> In Progress -> Awaiting Parts -> Ready for Pickup.</summary>
    internal class StatusStepper : Control
    {
        private int _current = -1;

        /// <summary>Index of the current step, or -1 for none.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Current
        {
            get => _current;
            set { _current = value; Invalidate(); }
        }

        public StatusStepper()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9F);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            string[] steps = Theme.Statuses;
            int n = steps.Length;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int diameter = 24;
            int margin = 70; // room for the first / last label
            if (Width < margin * 2 + 40) margin = Math.Max(Width / 8, 10);
            int cy = diameter / 2 + 2;

            float[] cx = new float[n];
            for (int i = 0; i < n; i++)
            {
                cx[i] = margin + i * (float)(Width - 2 * margin) / (n - 1);
            }

            // connector lines
            for (int i = 0; i < n - 1; i++)
            {
                bool done = i < _current;
                using (var pen = new Pen(done ? Theme.Success : Color.FromArgb(214, 221, 232), 3f))
                {
                    g.DrawLine(pen, cx[i] + diameter / 2f, cy, cx[i + 1] - diameter / 2f, cy);
                }
            }

            // circles + labels
            for (int i = 0; i < n; i++)
            {
                var circle = new RectangleF(cx[i] - diameter / 2f, cy - diameter / 2f, diameter, diameter);
                bool isLast = i == n - 1;
                bool done = _current >= 0 && (i < _current || (i == _current && isLast));
                bool active = i == _current && !done;
                Color stepColor = Theme.StatusColor(steps[i]);

                if (done)
                {
                    using (var br = new SolidBrush(Theme.Success)) g.FillEllipse(br, circle);
                    using (var pen = new Pen(Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        g.DrawLines(pen, new[]
                        {
                            new PointF(cx[i] - 5f, cy),
                            new PointF(cx[i] - 1.5f, cy + 3.5f),
                            new PointF(cx[i] + 5f, cy - 3.5f)
                        });
                    }
                }
                else if (active)
                {
                    using (var halo = new SolidBrush(Theme.Tint(stepColor, 78)))
                    {
                        g.FillEllipse(halo, circle.X - 4, circle.Y - 4, circle.Width + 8, circle.Height + 8);
                    }
                    using (var br = new SolidBrush(stepColor)) g.FillEllipse(br, circle);
                    using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, cx[i] - 4f, cy - 4f, 8f, 8f);
                }
                else
                {
                    using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, circle);
                    using (var pen = new Pen(Color.FromArgb(203, 213, 225), 2f)) g.DrawEllipse(pen, circle);
                }

                Color labelColor = active ? Theme.TextPrimary : done ? Theme.TextPrimary : Theme.TextMuted;
                using (var labelFont = new Font(Font, active ? FontStyle.Bold : FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, steps[i], labelFont,
                        new Rectangle((int)cx[i] - 70, cy + diameter / 2 + 8, 140, 20), labelColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                }
            }
        }
    }
}
