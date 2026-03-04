using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class BookingForm : Form
    {
        readonly BookingService _svc;
        readonly GuestRepository _guestRepo = new GuestRepository();
        readonly RoomRepository _roomRepo = new RoomRepository();

        ComboBox cboGuest, cboRoom;
        DateTimePicker dtIn, dtOut;
        Button btnCheck, btnCreate;

        List<Room> available = new List<Room>();

        public BookingForm(BookingService svc)
        {
            _svc = svc;

            Text = "Booking";
            Width = 700;
            Height = 320;

            var box = SimpleStyle.Box("Create Booking");
            Controls.Add(box);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 2 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            box.Controls.Add(root);

            root.Controls.Add(new Label { Text = "Guest:" }, 0, 0);
            cboGuest = new ComboBox { Dock = DockStyle.Fill };
            root.Controls.Add(cboGuest, 1, 0);

            root.Controls.Add(new Label { Text = "Check In:" }, 0, 1);
            dtIn = new DateTimePicker { Dock = DockStyle.Left, Width = 250 };
            root.Controls.Add(dtIn, 1, 1);

            root.Controls.Add(new Label { Text = "Check Out:" }, 0, 2);
            dtOut = new DateTimePicker { Dock = DockStyle.Left, Width = 250 };
            root.Controls.Add(dtOut, 1, 2);

            btnCheck = new Button { Text = "Check Availability", Width = 160 };
            root.Controls.Add(btnCheck, 1, 3);

            root.Controls.Add(new Label { Text = "Room:" }, 0, 4);
            cboRoom = new ComboBox { Dock = DockStyle.Fill };
            root.Controls.Add(cboRoom, 1, 4);

            btnCreate = new Button { Text = "Create Booking", Width = 160 };
            root.Controls.Add(btnCreate, 1, 5);

            Load += (_, __) =>
            {
                dtIn.Value = DateTime.Today;
                dtOut.Value = DateTime.Today.AddDays(1);

                var guests = _guestRepo.GetAll();
                cboGuest.DataSource = guests;
                cboGuest.DisplayMember = "FullName";
                cboGuest.ValueMember = "Id";
            };

            btnCheck.Click += (_, __) => Check();
            btnCreate.Click += (_, __) => Create();

            SimpleStyle.Apply(this);
        }

        void Check()
        {
            if (dtOut.Value.Date <= dtIn.Value.Date)
            {
                MessageBox.Show("Check-out must be after Check-in.");
                return;
            }

            available = _roomRepo.GetAvailableRooms(dtIn.Value.Date, dtOut.Value.Date);
            cboRoom.DataSource = available;
            cboRoom.DisplayMember = "RoomNo";
            cboRoom.ValueMember = "Id";

            if (available.Count == 0) MessageBox.Show("No rooms available.");
        }

        void Create()
        {
            if (cboGuest.SelectedValue == null) { MessageBox.Show("Select guest"); return; }
            if (cboRoom.SelectedValue == null) { MessageBox.Show("Select room"); return; }

            int guestId = (int)cboGuest.SelectedValue;
            int roomId = (int)cboRoom.SelectedValue;

            try
            {
                int bookingId = _svc.CreateBooking(roomId, guestId, dtIn.Value.Date, dtOut.Value.Date);
                MessageBox.Show("Booking created ✅ ID=" + bookingId);
                _svc.Notify("Booking changed");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}