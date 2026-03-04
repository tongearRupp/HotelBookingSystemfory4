using HotelBookingSystem.Models;
using System;

namespace HotelBookingSystem.Data
{
    public class PaymentRepository
    {
        public int Add(PaymentRecord pay)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Payments(InvoiceId, Method, Amount, PaidAt)
VALUES(@iid, @m, @a, @paid);
SELECT last_insert_rowid();
";
            cmd.Parameters.AddWithValue("@iid", pay.InvoiceId);
            cmd.Parameters.AddWithValue("@m", pay.Method);
            cmd.Parameters.AddWithValue("@a", pay.Amount);
            cmd.Parameters.AddWithValue("@paid", pay.PaidAt.ToString("yyyy-MM-dd"));
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}