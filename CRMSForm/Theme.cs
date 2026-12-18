#nullable disable
using System.Drawing.Drawing2D;

namespace CRMSForm
{
    /// <summary>Shared colors and drawing helpers so the whole UI looks consistent.</summary>
    internal static class Theme
    {
        public static readonly Color NavyDark = Color.FromArgb(15, 30, 58);
        public static readonly Color Navy = Color.FromArgb(31, 56, 100);
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentDown = Color.FromArgb(30, 64, 175);

        public static readonly Color Background = Color.FromArgb(244, 246, 251);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 231, 240);

        public static readonly Color TextPrimary = Color.FromArgb(17, 24, 39);
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);

        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Info = Color.FromArgb(37, 99, 235);
        public static readonly Color Neutral = Color.FromArgb(100, 116, 139);

        /// <summary>Repair statuses in workflow order (also used by the progress stepper).</summary>
        public static readonly string[] Statuses = { "Diagnosing", "In Progress", "Awaiting Parts", "Ready for Pickup" };

        public static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Ready for Pickup": return Success;
                case "Awaiting Parts": return Warning;
                case "In Progress": return Info;
                default: return Neutral;
            }
        }

        /// <summary>A very light version of a color, used as a badge background.</summary>
        public static Color Tint(Color c, int percent = 88)
        {
            return Color.FromArgb(
                c.R + (255 - c.R) * percent / 100,
                c.G + (255 - c.G) * percent / 100,
                c.B + (255 - c.B) * percent / 100);
        }

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            if (radius <= 0 || r.Width < d || r.Height < d)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
