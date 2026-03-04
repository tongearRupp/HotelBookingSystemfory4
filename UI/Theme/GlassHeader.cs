using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HotelBookingSystem.UI.Theme
{
    public class GlassHeader : Panel
    {
        public Label TitleLabel { get; }
        public Label SubtitleLabel { get; }
        public FlowLayoutPanel RightArea { get; }

        public string TitleText { get => TitleLabel.Text; set => TitleLabel.Text = value; }
        public string SubtitleText { get => SubtitleLabel.Text; set => SubtitleLabel.Text = value; }

        public GlassHeader()
        {
            DoubleBuffered = true;
            Dock = DockStyle.Top;
            Height = 72;
            Padding = new Padding(18, 12, 18, 12);

            var layout = new TransparentTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            Controls.Add(layout);

            var left = new TransparentTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            TitleLabel = new Label
            {
                AutoSize = true,
                Font = UiStyle.FontTitle,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Text = "Title"
            };

            SubtitleLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(230, 255, 255, 255),
                BackColor = Color.Transparent,
                Text = "Subtitle"
            };

            left.Controls.Add(TitleLabel, 0, 0);
            left.Controls.Add(SubtitleLabel, 0, 1);

            RightArea = new TransparentFlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = false,
                Padding = new Padding(0, 10, 0, 0)
            };

            layout.Controls.Add(left, 0, 0);
            layout.Controls.Add(RightArea, 1, 0);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (var grad = new LinearGradientBrush(
                       rect,
                       Color.FromArgb(255, 55, 120, 255),
                       Color.FromArgb(255, 35, 190, 215),
                       15f))
            {
                g.FillRectangle(grad, rect);
            }

            var sheenRect = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
            using (var sheen = new LinearGradientBrush(
                       sheenRect,
                       Color.FromArgb(85, Color.White),
                       Color.FromArgb(0, Color.White),
                       90f))
            {
                g.FillRectangle(sheen, sheenRect);
            }

            using (var pen = new Pen(Color.FromArgb(70, 0, 0, 0)))
            {
                g.DrawLine(pen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
            }
        }
    }
}