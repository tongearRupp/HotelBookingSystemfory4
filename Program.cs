using System;
using System.Windows.Forms;
using HotelBookingSystem.Data;
using HotelBookingSystem.UI;

namespace HotelBookingSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SQLitePCL.Batteries_V2.Init();
            DbInitializer.Init();

            Application.Run(new LoginForm());
        }
    }
}