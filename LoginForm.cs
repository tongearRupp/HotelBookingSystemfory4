using System;
using System.Windows.Forms;
using HotelBookingSystem.Services;
using HotelBookingSystem.UI.Theme;

namespace HotelBookingSystem.UI
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;
        Button btnLogin;

        public LoginForm()
        {
            Text = "Login";
            Width = 450;
            Height = 260;

            var box = SimpleStyle.Box("Hotel Booking System - Login");
            Controls.Add(box);

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            box.Controls.Add(panel);

            panel.Controls.Add(new Label { Text = "Username:", AutoSize = true }, 0, 0);
            txtUser = new TextBox { Dock = DockStyle.Fill, Text = "admin" };
            panel.Controls.Add(txtUser, 1, 0);

            panel.Controls.Add(new Label { Text = "Password:", AutoSize = true }, 0, 1);
            txtPass = new TextBox { Dock = DockStyle.Fill, Text = "123", UseSystemPasswordChar = true };
            panel.Controls.Add(txtPass, 1, 1);

            btnLogin = new Button { Text = "Login", Dock = DockStyle.Right, Width = 120 };
            panel.Controls.Add(btnLogin, 1, 2);

            btnLogin.Click += (_, __) =>
            {
                if (txtUser.Text.Trim() == "admin" && txtPass.Text.Trim() == "123")
                {
                    var svc = new BookingService();
                    Hide();
                    new DashboardForm(svc).Show();
                }
                else MessageBox.Show("Wrong username/password");
            };

            SimpleStyle.Apply(this);
        }
    }
}