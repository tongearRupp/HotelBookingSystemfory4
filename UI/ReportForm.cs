using System;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Patterns.Observer;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class ReportForm : Form, IObserver
    {
        readonly BookingService _svc;
        readonly ReportRepository _repo = new ReportRepository();
        readonly BindingSource _bs = new BindingSource();

        DataGridView dgv;
        DateTimePicker dtFrom, dtTo;
        Label lblTotal;

        public ReportForm(BookingService svc)
        {
            _svc = svc;
            _svc.Attach(this);

            Text = "Report";
            Width = 1000;
            Height = 550;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var top = new FlowLayoutPanel { Dock = DockStyle.Fill };
            dtFrom = new DateTimePicker { Width = 160 };
            dtTo = new DateTimePicker { Width = 160 };
            dtFrom.Value = DateTime.Today.AddDays(-7);
            dtTo.Value = DateTime.Today;

            var btnFilter = new Button { Text = "Filter" };
            lblTotal = new Label { Text = "Total: 0.00", AutoSize = true, Padding = new Padding(10, 10, 0, 0) };

            top.Controls.AddRange(new Control[]
            {
                new Label { Text = "From:" }, dtFrom,
                new Label { Text = "To:" }, dtTo,
                btnFilter, lblTotal
            });
            root.Controls.Add(top, 0, 0);

            dgv = new DataGridView();
            SimpleStyle.StyleGrid(dgv);
            dgv.DataSource = _bs;
            root.Controls.Add(dgv, 0, 1);

            btnFilter.Click += (_, __) => LoadReport();

            SimpleStyle.Apply(this);
            LoadReport();
        }

        void LoadReport()
        {
            var data = _repo.GetRevenueReport(dtFrom.Value.Date, dtTo.Value.Date);
            _bs.DataSource = data;

            decimal total = 0m;
            foreach (var r in data) total += r.GrandTotal;
            lblTotal.Text = "Total: " + total.ToString("0.00");
        }

        public void Update(string msg) => LoadReport();

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _svc.Detach(this);
            base.OnFormClosed(e);
        }
    }
}