using System;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class GuestForm : Form
    {
        readonly BookingService _svc;
        readonly GuestRepository _repo = new GuestRepository();
        readonly BindingSource _bs = new BindingSource();

        DataGridView dgv;
        TextBox txtName, txtPhone, txtIdCard, txtSearch;
        int selectedId = 0;

        public GuestForm(BookingService svc)
        {
            _svc = svc;

            Text = "Guests";
            Width = 900;
            Height = 500;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // LEFT
            var left = SimpleStyle.Box("Guest Form");
            root.Controls.Add(left, 0, 0);

            var f = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 2 };
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            left.Controls.Add(f);

            f.Controls.Add(new Label { Text = "Full Name" }, 0, 0);
            txtName = new TextBox { Dock = DockStyle.Fill };
            f.Controls.Add(txtName, 1, 0);

            f.Controls.Add(new Label { Text = "Phone" }, 0, 1);
            txtPhone = new TextBox { Dock = DockStyle.Fill };
            f.Controls.Add(txtPhone, 1, 1);

            f.Controls.Add(new Label { Text = "ID/Passport" }, 0, 2);
            txtIdCard = new TextBox { Dock = DockStyle.Fill };
            f.Controls.Add(txtIdCard, 1, 2);

            var btnRow = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var btnAdd = new Button { Text = "Add", Width = 70 };
            var btnUpdate = new Button { Text = "Update", Width = 70 };
            var btnDelete = new Button { Text = "Delete", Width = 70 };
            var btnClear = new Button { Text = "Clear", Width = 70 };
            btnRow.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            f.Controls.Add(btnRow, 0, 3);
            f.SetColumnSpan(btnRow, 2);

            btnAdd.Click += (_, __) => AddGuest();
            btnUpdate.Click += (_, __) => UpdateGuest();
            btnDelete.Click += (_, __) => DeleteGuest();
            btnClear.Click += (_, __) => Clear();

            // RIGHT
            var right = SimpleStyle.Box("Guest List");
            root.Controls.Add(right, 1, 0);

            var r = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), RowCount = 2 };
            r.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            r.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            right.Controls.Add(r);

            var top = new FlowLayoutPanel { Dock = DockStyle.Fill };
            txtSearch = new TextBox { Width = 220 };
            var btnSearch = new Button { Text = "Search" };
            var btnReload = new Button { Text = "Reload" };
            top.Controls.AddRange(new Control[] { new Label { Text = "Search:" }, txtSearch, btnSearch, btnReload });
            r.Controls.Add(top, 0, 0);

            dgv = new DataGridView();
            SimpleStyle.StyleGrid(dgv);
            dgv.DataSource = _bs;
            dgv.CellClick += (_, __) => Pick();
            r.Controls.Add(dgv, 0, 1);

            btnSearch.Click += (_, __) => _bs.DataSource = _repo.Search(txtSearch.Text.Trim());
            btnReload.Click += (_, __) => LoadGuests();

            SimpleStyle.Apply(this);
            LoadGuests();
        }

        void LoadGuests() { _bs.DataSource = _repo.GetAll(); selectedId = 0; }

        void Pick()
        {
            var g = dgv.CurrentRow?.DataBoundItem as Guest;
            if (g == null) return;
            selectedId = g.Id;
            txtName.Text = g.FullName;
            txtPhone.Text = g.Phone;
            txtIdCard.Text = g.IdCardOrPassport;
        }

        void Clear()
        {
            selectedId = 0;
            txtName.Text = "";
            txtPhone.Text = "";
            txtIdCard.Text = "";
        }

        void AddGuest()
        {
            if (txtName.Text.Trim() == "") { MessageBox.Show("Full name required"); return; }

            _repo.Add(new Guest
            {
                FullName = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                IdCardOrPassport = txtIdCard.Text.Trim()
            });

            _svc.Notify("Guest changed");
            LoadGuests();
        }

        void UpdateGuest()
        {
            if (selectedId == 0) { MessageBox.Show("Select a guest first"); return; }

            _repo.Update(new Guest
            {
                Id = selectedId,
                FullName = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                IdCardOrPassport = txtIdCard.Text.Trim()
            });

            _svc.Notify("Guest changed");
            LoadGuests();
        }

        void DeleteGuest()
        {
            if (selectedId == 0) { MessageBox.Show("Select a guest first"); return; }
            if (MessageBox.Show("Delete this guest?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            _repo.Delete(selectedId);
            _svc.Notify("Guest changed");
            LoadGuests();
        }
    }
}