using System;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Patterns.Observer;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class RoomForm : Form, IObserver
    {
        readonly BookingService _svc;
        readonly RoomRepository _repo = new RoomRepository();
        readonly BindingSource _bs = new BindingSource();

        DataGridView dgv;
        TextBox txtRoomNo, txtSearch;
        ComboBox cboType, cboStatus;
        NumericUpDown numPrice;
        int selectedId = 0;

        public RoomForm(BookingService svc)
        {
            _svc = svc;
            _svc.Attach(this);

            Text = "Rooms";
            Width = 900;
            Height = 500;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // left
            var left = SimpleStyle.Box("Room Form");
            root.Controls.Add(left, 0, 0);

            var f = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), ColumnCount = 2 };
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            left.Controls.Add(f);

            f.Controls.Add(new Label { Text = "RoomNo" }, 0, 0);
            txtRoomNo = new TextBox { Dock = DockStyle.Fill };
            f.Controls.Add(txtRoomNo, 1, 0);

            f.Controls.Add(new Label { Text = "Type" }, 0, 1);
            cboType = new ComboBox { Dock = DockStyle.Fill };
            cboType.Items.AddRange(new object[] { "Standard", "Deluxe", "Suite" });
            cboType.SelectedIndex = 0;
            f.Controls.Add(cboType, 1, 1);

            f.Controls.Add(new Label { Text = "Price" }, 0, 2);
            numPrice = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Maximum = 1000000, Value = 25 };
            f.Controls.Add(numPrice, 1, 2);

            f.Controls.Add(new Label { Text = "Status" }, 0, 3);
            cboStatus = new ComboBox { Dock = DockStyle.Fill };
            cboStatus.Items.AddRange(Enum.GetNames(typeof(RoomStatus)));
            cboStatus.SelectedItem = RoomStatus.Available.ToString();
            f.Controls.Add(cboStatus, 1, 3);

            var btnRow = new FlowLayoutPanel { Dock = DockStyle.Fill };
            var btnAdd = new Button { Text = "Add", Width = 70 };
            var btnUpdate = new Button { Text = "Update", Width = 70 };
            var btnDelete = new Button { Text = "Delete", Width = 70 };
            var btnClear = new Button { Text = "Clear", Width = 70 };
            btnRow.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            f.Controls.Add(btnRow, 0, 4);
            f.SetColumnSpan(btnRow, 2);

            btnAdd.Click += (_, __) => AddRoom();
            btnUpdate.Click += (_, __) => UpdateRoom();
            btnDelete.Click += (_, __) => DeleteRoom();
            btnClear.Click += (_, __) => Clear();

            // right
            var right = SimpleStyle.Box("Room List");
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
            btnReload.Click += (_, __) => LoadRooms();

            SimpleStyle.Apply(this);
            LoadRooms();
        }

        void LoadRooms() { _bs.DataSource = _repo.GetAll(); selectedId = 0; }
        void Pick()
        {
            var room = dgv.CurrentRow?.DataBoundItem as Room;
            if (room == null) return;
            selectedId = room.Id;
            txtRoomNo.Text = room.RoomNo;
            cboType.SelectedItem = room.Type;
            numPrice.Value = room.PricePerNight;
            cboStatus.SelectedItem = room.Status.ToString();
        }

        void Clear()
        {
            selectedId = 0;
            txtRoomNo.Text = "";
            cboType.SelectedIndex = 0;
            numPrice.Value = 25;
            cboStatus.SelectedItem = RoomStatus.Available.ToString();
        }

        void AddRoom()
        {
            if (txtRoomNo.Text.Trim() == "") { MessageBox.Show("RoomNo required"); return; }
            _repo.Add(new Room
            {
                RoomNo = txtRoomNo.Text.Trim(),
                Type = cboType.Text,
                PricePerNight = numPrice.Value,
                Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), cboStatus.Text)
            });
            _svc.Notify("Room changed");
            LoadRooms();
        }

        void UpdateRoom()
        {
            if (selectedId == 0) { MessageBox.Show("Select a room first"); return; }
            _repo.Update(new Room
            {
                Id = selectedId,
                RoomNo = txtRoomNo.Text.Trim(),
                Type = cboType.Text,
                PricePerNight = numPrice.Value,
                Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), cboStatus.Text)
            });
            _svc.Notify("Room changed");
            LoadRooms();
        }

        void DeleteRoom()
        {
            if (selectedId == 0) { MessageBox.Show("Select a room first"); return; }
            if (MessageBox.Show("Delete this room?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            _repo.Delete(selectedId);
            _svc.Notify("Room changed");
            LoadRooms();
        }

        public void Update(string msg) => LoadRooms();

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _svc.Detach(this);
            base.OnFormClosed(e);
        }
    }
}