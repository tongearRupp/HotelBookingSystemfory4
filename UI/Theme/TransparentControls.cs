using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingSystem.UI.Theme
{
    public class TransparentTableLayoutPanel : TableLayoutPanel
    {
        public TransparentTableLayoutPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
    }

    public class TransparentFlowLayoutPanel : FlowLayoutPanel
    {
        public TransparentFlowLayoutPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
    }
}