using HotelBookingSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Data
{
    public class GuestRepository
    {
        public int Add(Guest g)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Guests(FullName, Phone, IdCardOrPassport)
VALUES(@name,@phone,@idcard);
SELECT last_insert_rowid();
";
            cmd.Parameters.AddWithValue("@name", g.FullName);
            cmd.Parameters.AddWithValue("@phone", g.Phone);
            cmd.Parameters.AddWithValue("@idcard", g.IdCardOrPassport);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Guest g)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Guests
SET FullName=@name, Phone=@phone, IdCardOrPassport=@idcard
WHERE Id=@id;
";
            cmd.Parameters.AddWithValue("@id", g.Id);
            cmd.Parameters.AddWithValue("@name", g.FullName);
            cmd.Parameters.AddWithValue("@phone", g.Phone);
            cmd.Parameters.AddWithValue("@idcard", g.IdCardOrPassport);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Guests WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Guest> GetAll()
        {
            var list = new List<Guest>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, FullName, Phone, IdCardOrPassport FROM Guests ORDER BY Id DESC";

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Guest
                {
                    Id = rd.GetInt32(0),
                    FullName = rd.GetString(1),
                    Phone = rd.IsDBNull(2) ? "" : rd.GetString(2),
                    IdCardOrPassport = rd.IsDBNull(3) ? "" : rd.GetString(3)
                });
            }
            return list;
        }

        public List<Guest> Search(string keyword)
        {
            keyword = keyword.Trim();
            if (keyword.Length == 0) return GetAll();

            var list = new List<Guest>();
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT Id, FullName, Phone, IdCardOrPassport
FROM Guests
WHERE FullName LIKE @k OR Phone LIKE @k OR IdCardOrPassport LIKE @k
ORDER BY Id DESC;
";
            cmd.Parameters.AddWithValue("@k", $"%{keyword}%");

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Guest
                {
                    Id = rd.GetInt32(0),
                    FullName = rd.GetString(1),
                    Phone = rd.IsDBNull(2) ? "" : rd.GetString(2),
                    IdCardOrPassport = rd.IsDBNull(3) ? "" : rd.GetString(3)
                });
            }
            return list;
        }
    }
}