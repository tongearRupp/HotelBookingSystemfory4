using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Data
{
    public class ReportRepository
    {
        public List<(int InvoiceId, string Date, string RoomNo, string GuestName, int Nights, decimal GrandTotal)>
            GetRevenueReport(DateTime from, DateTime to)
        {
            var list = new List<(int, string, string, string, int, decimal)>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT i.Id,
       i.CreatedAt,
       r.RoomNo,
       g.FullName,
       i.Nights,
       i.GrandTotal
FROM Invoices i
JOIN Bookings b ON b.Id = i.BookingId
JOIN Rooms r ON r.Id = b.RoomId
JOIN Guests g ON g.Id = b.GuestId
WHERE date(i.CreatedAt) BETWEEN date(@from) AND date(@to)
ORDER BY date(i.CreatedAt) DESC, i.Id DESC;
";
            cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add((
                    rd.GetInt32(0),
                    rd.GetString(1),
                    rd.GetString(2),
                    rd.GetString(3),
                    rd.GetInt32(4),
                    Convert.ToDecimal(rd.GetDouble(5))
                ));
            }
            return list;
        }
    }
}