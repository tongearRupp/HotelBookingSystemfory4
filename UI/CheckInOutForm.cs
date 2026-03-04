using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class CheckInOutForm : Form
    {
        readonly BookingService _svc;
        readonly BookingRepository _repo = new BookingRepository();
        readonly BindingSource _bs = new BindingSource();

        DataGridView dgv;
        BookingDetails selected;

        public CheckInOutForm(BookingService svc)
        {
            _svc = svc;

            Text = "Check In / Check Out";
            Width = 1000;
            Height = 550;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var top = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var btnReload = new Button { Text = "Reload" };
            var btnIn = new Button { Text = "Check In" };
            var btnOut = new Button { Text = "Check Out" };
            top.Controls.AddRange(new Control[] { btnReload, btnIn, btnOut });
            root.Controls.Add(top, 0, 0);

            dgv = new DataGridView();
            SimpleStyle.StyleGrid(dgv);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.DataSource = _bs;
            dgv.CellClick += (_, __) => selected = dgv.CurrentRow?.DataBoundItem as BookingDetails;
            root.Controls.Add(dgv, 0, 1);

            btnReload.Click += (_, __) => LoadData();
            btnIn.Click += (_, __) =>
            {
                if (selected == null) { MessageBox.Show("Select booking first"); return; }
                _svc.CheckIn(selected.BookingId, selected.RoomId);
                _svc.Notify("Check-in");
                LoadData();
            };
            btnOut.Click += (_, __) =>
            {
                if (selected == null) { MessageBox.Show("Select booking first"); return; }
                _svc.CheckOut(selected.BookingId, selected.RoomId);
                _svc.Notify("Check-out");
                LoadData();
            };

            SimpleStyle.Apply(this);
            LoadData();
        }

        void LoadData()
        {
            _bs.DataSource = _repo.GetActiveBookingDetails();
            selected = null;
            dgv.AutoResizeColumns();
        }
    }
}