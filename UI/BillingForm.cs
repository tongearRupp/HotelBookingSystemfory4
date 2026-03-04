using System;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Patterns.Factory;
using HotelBookingSystem.Patterns.Strategy;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class BillingForm : Form
    {
        readonly BookingService _svc;

        readonly BookingRepository _bookingRepo = new BookingRepository();
        readonly InvoiceRepository _invoiceRepo = new InvoiceRepository();
        readonly PaymentRepository _paymentRepo = new PaymentRepository();

        readonly BillingService _billing = new BillingService(new NormalPricingStrategy());

        readonly BindingSource _bs = new BindingSource();
        DataGridView dgv;

        ComboBox cboPricing, cboPayment;
        Label lblInvoiceId, lblNights, lblTotal, lblDiscount, lblGrand;
        int invoiceId = 0;
        BookingDetails selected;

        public BillingForm(BookingService svc)
        {
            _svc = svc;

            Text = "Billing";
            Width = 1100;
            Height = 600;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            Controls.Add(root);

            // LEFT: booking list
            var left = SimpleStyle.Box("Select Booking");
            root.Controls.Add(left, 0, 0);

            dgv = new DataGridView();
            SimpleStyle.StyleGrid(dgv);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.DataSource = _bs;
            dgv.CellClick += (_, __) =>
            {
                selected = dgv.CurrentRow?.DataBoundItem as BookingDetails;
                invoiceId = 0;
                lblInvoiceId.Text = "-";
                lblNights.Text = "0";
                lblTotal.Text = "0.00";
                lblDiscount.Text = "0.00";
                lblGrand.Text = "0.00";

                if (selected != null)
                {
                    int nights = (selected.CheckOut.Date - selected.CheckIn.Date).Days;
                    if (nights < 1) nights = 1;
                    lblNights.Text = nights.ToString();
                }
            };
            left.Controls.Add(dgv);

            // RIGHT: invoice/payment
            var right = SimpleStyle.Box("Invoice & Payment");
            root.Controls.Add(right, 1, 0);

            var p = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            right.Controls.Add(p);

            p.Controls.Add(new Label { Text = "Pricing:" }, 0, 0);
            cboPricing = new ComboBox { Dock = DockStyle.Fill };
            cboPricing.Items.AddRange(new object[] { "Normal", "Weekend", "Member" });
            cboPricing.SelectedIndex = 0;
            p.Controls.Add(cboPricing, 1, 0);

            p.Controls.Add(new Label { Text = "Payment:" }, 0, 1);
            cboPayment = new ComboBox { Dock = DockStyle.Fill };
            cboPayment.Items.AddRange(new object[] { "Cash", "Card", "QR" });
            cboPayment.SelectedIndex = 0;
            p.Controls.Add(cboPayment, 1, 1);

            p.Controls.Add(new Label { Text = "Invoice ID:" }, 0, 2);
            lblInvoiceId = new Label { Text = "-", AutoSize = true };
            p.Controls.Add(lblInvoiceId, 1, 2);

            p.Controls.Add(new Label { Text = "Nights:" }, 0, 3);
            lblNights = new Label { Text = "0", AutoSize = true };
            p.Controls.Add(lblNights, 1, 3);

            p.Controls.Add(new Label { Text = "Room Total:" }, 0, 4);
            lblTotal = new Label { Text = "0.00", AutoSize = true };
            p.Controls.Add(lblTotal, 1, 4);

            p.Controls.Add(new Label { Text = "Discount:" }, 0, 5);
            lblDiscount = new Label { Text = "0.00", AutoSize = true };
            p.Controls.Add(lblDiscount, 1, 5);

            p.Controls.Add(new Label { Text = "Grand Total:" }, 0, 6);
            lblGrand = new Label { Text = "0.00", AutoSize = true };
            p.Controls.Add(lblGrand, 1, 6);

            var btnRow = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var btnReload = new Button { Text = "Reload" };
            var btnInvoice = new Button { Text = "Generate Invoice" };
            var btnPay = new Button { Text = "Pay" };
            btnRow.Controls.AddRange(new Control[] { btnReload, btnInvoice, btnPay });
            p.Controls.Add(btnRow, 0, 7);
            p.SetColumnSpan(btnRow, 2);

            btnReload.Click += (_, __) => LoadData();
            btnInvoice.Click += (_, __) => GenerateInvoice();
            btnPay.Click += (_, __) => Pay();

            SimpleStyle.Apply(this);
            LoadData();
        }

        void LoadData()
        {
            _bs.DataSource = _bookingRepo.GetActiveBookingDetails();
            selected = null;
            dgv.AutoResizeColumns();

            invoiceId = 0;
            lblInvoiceId.Text = "-";
            lblNights.Text = "0";
            lblTotal.Text = "0.00";
            lblDiscount.Text = "0.00";
            lblGrand.Text = "0.00";
        }

        IPricingStrategy GetStrategy()
        {
            if (cboPricing.Text == "Weekend") return new WeekendPricingStrategy();
            if (cboPricing.Text == "Member") return new MemberPricingStrategy();
            return new NormalPricingStrategy();
        }

        void GenerateInvoice()
        {
            if (selected == null) { MessageBox.Show("Select booking first"); return; }

            int nights = (selected.CheckOut.Date - selected.CheckIn.Date).Days;
            if (nights < 1) nights = 1;

            var room = new Room
            {
                Id = selected.RoomId,
                RoomNo = selected.RoomNo,
                Type = selected.RoomType,
                PricePerNight = selected.PricePerNight
            };

            _billing.SetStrategy(GetStrategy());
            var invoice = _billing.GenerateInvoice(selected.BookingId, room, nights);
            invoiceId = _invoiceRepo.Add(invoice);

            lblInvoiceId.Text = invoiceId.ToString();
            lblTotal.Text = invoice.RoomTotal.ToString("0.00");
            lblDiscount.Text = invoice.Discount.ToString("0.00");
            lblGrand.Text = invoice.GrandTotal.ToString("0.00");

            MessageBox.Show("Invoice generated ✅ ID=" + invoiceId);
        }

        void Pay()
        {
            if (selected == null) { MessageBox.Show("Select booking first"); return; }
            if (invoiceId == 0) { MessageBox.Show("Generate invoice first"); return; }

            decimal amount;
            if (!decimal.TryParse(lblGrand.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Invalid grand total");
                return;
            }

            var payment = PaymentFactory.Create(cboPayment.Text);
            if (!payment.Pay(amount))
            {
                MessageBox.Show("Payment failed");
                return;
            }

            _paymentRepo.Add(new PaymentRecord
            {
                InvoiceId = invoiceId,
                Method = payment.Name,
                Amount = amount,
                PaidAt = DateTime.Now
            });

            _svc.Notify("Payment saved");
            MessageBox.Show("Payment successful ✅");
        }
    }
}