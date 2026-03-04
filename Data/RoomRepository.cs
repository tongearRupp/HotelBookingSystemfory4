using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Data
{
    public class RoomRepository
    {
        public void Add(Room r)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Rooms(RoomNo,Type,PricePerNight,Status)
                                VALUES(@no,@type,@price,@status)";
            cmd.Parameters.AddWithValue("@no", r.RoomNo);
            cmd.Parameters.AddWithValue("@type", r.Type);
            cmd.Parameters.AddWithValue("@price", r.PricePerNight);
            cmd.Parameters.AddWithValue("@status", r.Status.ToString());
            cmd.ExecuteNonQuery();
        }

        public void Update(Room r)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE Rooms SET RoomNo=@no, Type=@type, PricePerNight=@price, Status=@status
                                WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", r.Id);
            cmd.Parameters.AddWithValue("@no", r.RoomNo);
            cmd.Parameters.AddWithValue("@type", r.Type);
            cmd.Parameters.AddWithValue("@price", r.PricePerNight);
            cmd.Parameters.AddWithValue("@status", r.Status.ToString());
            cmd.ExecuteNonQuery();
        }

        public void UpdateStatus(int roomId, RoomStatus status)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Rooms SET Status=@s WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", roomId);
            cmd.Parameters.AddWithValue("@s", status.ToString());
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Rooms WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Room> GetAll()
        {
            var list = new List<Room>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,RoomNo,Type,PricePerNight,Status FROM Rooms ORDER BY RoomNo";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Room
                {
                    Id = rd.GetInt32(0),
                    RoomNo = rd.GetString(1),
                    Type = rd.GetString(2),
                    PricePerNight = Convert.ToDecimal(rd.GetDouble(3)),
                    Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), rd.GetString(4))
                });
            }
            return list;
        }

        public List<Room> Search(string keyword)
        {
            keyword = keyword.Trim();
            if (keyword.Length == 0) return GetAll();

            var list = new List<Room>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT Id,RoomNo,Type,PricePerNight,Status
                                FROM Rooms
                                WHERE RoomNo LIKE @k OR Type LIKE @k OR Status LIKE @k
                                ORDER BY RoomNo";
            cmd.Parameters.AddWithValue("@k", $"%{keyword}%");
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Room
                {
                    Id = rd.GetInt32(0),
                    RoomNo = rd.GetString(1),
                    Type = rd.GetString(2),
                    PricePerNight = Convert.ToDecimal(rd.GetDouble(3)),
                    Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), rd.GetString(4)), // ✅ add comma
                });
            }
            return list;
        }

        // Availability check (overlap logic)
        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            var list = new List<Room>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT r.Id, r.RoomNo, r.Type, r.PricePerNight, r.Status
FROM Rooms r
WHERE r.Status IN ('Available','Reserved')
AND r.Id NOT IN (
    SELECT b.RoomId
    FROM Bookings b
    WHERE b.Status IN ('Reserved','CheckedIn')
      AND NOT (
        date(b.CheckOutDate) <= date(@in) OR
        date(b.CheckInDate) >= date(@out)
      )
)
ORDER BY r.RoomNo;
";
            cmd.Parameters.AddWithValue("@in", checkIn.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@out", checkOut.ToString("yyyy-MM-dd"));

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Room
                {
                    Id = rd.GetInt32(0),
                    RoomNo = rd.GetString(1),
                    Type = rd.GetString(2),
                    PricePerNight = Convert.ToDecimal(rd.GetDouble(3)),
                    Status = (RoomStatus)Enum.Parse(typeof(RoomStatus), rd.GetString(4)),
                });
            }
            return list;
        }
    }
}