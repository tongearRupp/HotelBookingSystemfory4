using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace HotelBookingSystem.Data
{
    public sealed class Database
    {
        private static readonly Lazy<Database> _instance =
            new Lazy<Database>(() => new Database());

        public static Database Instance => _instance.Value;

        private readonly string _connString;

        private Database()
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");
            _connString = "Data Source=" + dbPath;
        }

        public SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(_connString);
            conn.Open();
            return conn;
        }
    }
}