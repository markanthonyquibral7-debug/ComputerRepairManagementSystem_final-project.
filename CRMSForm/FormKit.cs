#nullable disable
namespace CRMSForm
{
    /// <summary>Small helpers so the pop-up forms are built the same way as the main window.</summary>
    internal static class FormKit
    {
        public static void StyleDialog(Form f, string title, Size clientSize)
        {
            f.AutoScaleDimensions = new SizeF(96F, 96F);
            f.AutoScaleMode = AutoScaleMode.Dpi;
            f.ClientSize = clientSize;
            f.Text = title;
            f.BackColor = Theme.Background;
            f.Font = new Font("Segoe UI", 10F);
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ShowInTaskbar = false;
            f.StartPosition = FormStartPosition.CenterParent;
        }

        public static Label Caption(Control parent, string text, int x, int y)
        {
            var l = new Label
            {
                AutoSize = true,
                Text = text,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Theme.TextMuted,
                BackColor = Color.Transparent,
                Location = new Point(x, y)
            };
            parent.Controls.Add(l);
            return l;
        }

        public static TextBox Input(Control parent, int x, int y, int width, string placeholder = null)
        {
            var t = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(x, y),
                Width = width,
                PlaceholderText = placeholder ?? ""
            };
            parent.Controls.Add(t);
            return t;
        }

        public static ComboBox Combo(Control parent, int x, int y, int width, params string[] items)
        {
            var c = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(x, y),
                Width = width
            };
            c.Items.AddRange(items);
            if (items.Length > 0) c.SelectedIndex = 0;
            parent.Controls.Add(c);
            return c;
        }

        /// <summary>A read-only box for values the system fills in (IDs, dates).</summary>
        public static TextBox ReadOnlyInput(Control parent, int x, int y, int width, string text)
        {
            TextBox t = Input(parent, x, y, width);
            t.ReadOnly = true;
            t.TabStop = false;
            t.BackColor = Color.FromArgb(241, 245, 249);
            t.ForeColor = Theme.Navy;
            t.Font = new Font("Segoe UI Semibold", 10.5F);
            t.Text = text;
            return t;
        }
    }
}
