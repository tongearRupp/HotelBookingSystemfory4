using System.Linq;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Patterns.Observer;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class DashboardForm : Form, IObserver
    {
        readonly BookingService _svc;
        Label lbl;

        public DashboardForm(BookingService svc)
        {
            _svc = svc;
            _svc.Attach(this);

            Text = "Dashboard";
            Width = 650;
            Height = 300;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            lbl = new Label { Dock = DockStyle.Fill, AutoSize = false };
            root.Controls.Add(lbl, 0, 0);

            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            root.Controls.Add(grid, 0, 1);

            Button Btn(string t) => new Button { Text = t, Dock = DockStyle.Fill };

            var b1 = Btn("Rooms");
            var b2 = Btn("Guests");
            var b3 = Btn("Booking");
            var b4 = Btn("Check In/Out");
            var b5 = Btn("Billing");
            var b6 = Btn("Report");

            grid.Controls.Add(b1, 0, 0);
            grid.Controls.Add(b2, 1, 0);
            grid.Controls.Add(b3, 2, 0);
            grid.Controls.Add(b4, 0, 1);
            grid.Controls.Add(b5, 1, 1);
            grid.Controls.Add(b6, 2, 1);

            b1.Click += (_, __) => new RoomForm(_svc).ShowDialog();
            b2.Click += (_, __) => new GuestForm(_svc).ShowDialog();
            b3.Click += (_, __) => new BookingForm(_svc).ShowDialog();
            b4.Click += (_, __) => new CheckInOutForm(_svc).ShowDialog();
            b5.Click += (_, __) => new BillingForm(_svc).ShowDialog();
            b6.Click += (_, __) => new ReportForm(_svc).ShowDialog();

            SimpleStyle.Apply(this);
            RefreshSummary();
        }

        void RefreshSummary()
        {
            var rooms = new RoomRepository().GetAll();
            int total = rooms.Count;
            int available = rooms.Count(r => r.Status == RoomStatus.Available);
            int occupied = rooms.Count(r => r.Status == RoomStatus.Occupied);
            lbl.Text = $"Rooms: {total} | Available: {available} | Occupied: {occupied}";
        }

        public void Update(string message) => RefreshSummary();

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _svc.Detach(this);
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}