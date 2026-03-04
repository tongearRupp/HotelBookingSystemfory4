using System.Drawing;
using System.Windows.Forms;

namespace HotelBookingSystem.UI.Theme
{
    public static class SimpleStyle
    {
        public static void Apply(Form f)
        {
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Font = new Font("Segoe UI", 10f);
            f.BackColor = Color.WhiteSmoke;
        }

        public static GroupBox Box(string title)
        {
            return new GroupBox
            {
                Text = title,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill;
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}