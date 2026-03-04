using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingSystem.UI.Theme
{
    public static class UiStyle
    {
        public static readonly Color Bg = Color.FromArgb(246, 248, 252);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(225, 230, 238);
        public static readonly Color Text = Color.FromArgb(20, 23, 28);
        public static readonly Color Muted = Color.FromArgb(90, 98, 110);

        public static readonly Color Primary = Color.FromArgb(46, 91, 255);
        public static readonly Color PrimaryHover = Color.FromArgb(35, 77, 240);

        public static readonly Font FontNormal = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontTitle = new Font("Segoe UI Semibold", 16f, FontStyle.Bold);
        public static readonly Font FontSection = new Font("Segoe UI Semibold", 11f, FontStyle.Bold);

        public static Panel CardPanel(int padding = 16)
        {
            return new Panel
            {
                BackColor = Card,
                Padding = new Padding(padding),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = FontTitle,
                ForeColor = Text
            };
        }

        public static Label MutedLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = Muted
            };
        }

        public static void Apply(Form form)
        {
            form.BackColor = Bg;
            form.Font = FontNormal;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;

            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.BackColor == Color.Empty) lbl.BackColor = Color.Transparent;
                    if (lbl.ForeColor == Color.Empty) lbl.ForeColor = Text;
                }

                if (c is Button btn) StyleButton(btn);
                if (c is TextBox tb) StyleTextBox(tb);
                if (c is ComboBox cb) StyleComboBox(cb);
                if (c is NumericUpDown nud) StyleNumeric(nud);
                if (c is DateTimePicker dtp) dtp.Font = FontNormal;
                if (c is DataGridView grid) StyleGrid(grid);

                if (c.HasChildren) ApplyToControls(c.Controls);
            }
        }

        public static void StyleButton(Button btn)
        {
            btn.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            // ✅ avoid clipped text
            btn.AutoSize = false;
            btn.Height = Math.Max(btn.Height, 38);
            btn.Width = Math.Max(btn.Width, 120);
            btn.Padding = new Padding(12, 0, 12, 0);

            if (btn.Tag != null && btn.Tag.ToString() == "secondary")
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Text;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Border;
            }
            else
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;

                btn.MouseEnter += (_, __) => btn.BackColor = PrimaryHover;
                btn.MouseLeave += (_, __) => btn.BackColor = Primary;
            }
        }

        public static void StyleTextBox(TextBox tb)
        {
            tb.Font = FontNormal;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.White;
            tb.ForeColor = Text;
        }

        public static void StyleComboBox(ComboBox cb)
        {
            cb.Font = FontNormal;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.BackColor = Color.White;
            cb.ForeColor = Text;
        }

        public static void StyleNumeric(NumericUpDown nud)
        {
            nud.Font = FontNormal;
            nud.BackColor = Color.White;
            nud.ForeColor = Text;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;

            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;

            // default (good for small tables)
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ScrollBars = ScrollBars.Vertical;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersHeight = 42;

            grid.DefaultCellStyle.Font = FontNormal;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 230, 255);
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.DefaultCellStyle.Padding = new Padding(8);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);
        }
    }
}