using HotelBookingSystem.Models;
using System;

namespace HotelBookingSystem.Data
{
    public class InvoiceRepository
    {
        public int Add(Invoice inv)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Invoices(BookingId, Nights, RoomTotal, Discount, GrandTotal, CreatedAt)
VALUES(@bid, @n, @rt, @d, @gt, @created);
SELECT last_insert_rowid();
";
            cmd.Parameters.AddWithValue("@bid", inv.BookingId);
            cmd.Parameters.AddWithValue("@n", inv.Nights);
            cmd.Parameters.AddWithValue("@rt", inv.RoomTotal);
            cmd.Parameters.AddWithValue("@d", inv.Discount);
            cmd.Parameters.AddWithValue("@gt", inv.GrandTotal);
            cmd.Parameters.AddWithValue("@created", inv.CreatedAt.ToString("yyyy-MM-dd"));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}