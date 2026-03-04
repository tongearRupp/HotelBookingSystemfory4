using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Data
{
    public class BookingRepository
    {
        public int Add(Booking b)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Bookings(RoomId,GuestId,CheckInDate,CheckOutDate,Status)
VALUES(@roomId,@guestId,@in,@out,@status);
SELECT last_insert_rowid();
";
            cmd.Parameters.AddWithValue("@roomId", b.RoomId);
            cmd.Parameters.AddWithValue("@guestId", b.GuestId);
            cmd.Parameters.AddWithValue("@in", b.CheckInDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@out", b.CheckOutDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@status", b.Status.ToString());
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateStatus(int bookingId, BookingStatus status)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Bookings SET Status=@s WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", bookingId);
            cmd.Parameters.AddWithValue("@s", status.ToString());
            cmd.ExecuteNonQuery();
        }

        public List<BookingDetails> GetActiveBookingDetails()
        {
            var list = new List<BookingDetails>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT b.Id, b.Status, b.CheckInDate, b.CheckOutDate,
       r.Id, r.RoomNo, r.Type, r.PricePerNight,
       g.Id, g.FullName, g.Phone
FROM Bookings b
JOIN Rooms r ON r.Id = b.RoomId
JOIN Guests g ON g.Id = b.GuestId
WHERE b.Status IN ('Reserved','CheckedIn')
ORDER BY b.Id DESC;
";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new BookingDetails
                {
                    BookingId = rd.GetInt32(0),
                    BookingStatus = rd.GetString(1),
                    CheckIn = DateTime.Parse(rd.GetString(2)),
                    CheckOut = DateTime.Parse(rd.GetString(3)),
                    RoomId = rd.GetInt32(4),
                    RoomNo = rd.GetString(5),
                    RoomType = rd.GetString(6),
                    PricePerNight = Convert.ToDecimal(rd.GetDouble(7)),
                    GuestId = rd.GetInt32(8),
                    GuestName = rd.GetString(9),
                    GuestPhone = rd.IsDBNull(10) ? "" : rd.GetString(10)
                });
            }
            return list;
        }
    }
}