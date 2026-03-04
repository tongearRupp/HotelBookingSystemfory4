using System;

namespace HotelBookingSystem.Data
{
    public static class DbInitializer
    {
        public static void Init()
        {
            using var conn = Database.Instance.GetConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Rooms (
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  RoomNo TEXT NOT NULL UNIQUE,
  Type TEXT NOT NULL,
  PricePerNight REAL NOT NULL,
  Status TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Guests (
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  FullName TEXT NOT NULL,
  Phone TEXT,
  IdCardOrPassport TEXT
);

CREATE TABLE IF NOT EXISTS Bookings (
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  RoomId INTEGER NOT NULL,
  GuestId INTEGER NOT NULL,
  CheckInDate TEXT NOT NULL,
  CheckOutDate TEXT NOT NULL,
  Status TEXT NOT NULL,
  FOREIGN KEY(RoomId) REFERENCES Rooms(Id),
  FOREIGN KEY(GuestId) REFERENCES Guests(Id)
);

CREATE TABLE IF NOT EXISTS Invoices (
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  BookingId INTEGER NOT NULL,
  Nights INTEGER NOT NULL,
  RoomTotal REAL NOT NULL,
  Discount REAL NOT NULL,
  GrandTotal REAL NOT NULL,
  CreatedAt TEXT NOT NULL,
  FOREIGN KEY(BookingId) REFERENCES Bookings(Id)
);

CREATE TABLE IF NOT EXISTS Payments (
  Id INTEGER PRIMARY KEY AUTOINCREMENT,
  InvoiceId INTEGER NOT NULL,
  Method TEXT NOT NULL,
  Amount REAL NOT NULL,
  PaidAt TEXT NOT NULL,
  FOREIGN KEY(InvoiceId) REFERENCES Invoices(Id)
);
";
            cmd.ExecuteNonQuery();

            // Seed some rooms if empty
            using var check = conn.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Rooms";
            var count = Convert.ToInt32(check.ExecuteScalar());

            if (count == 0)
            {
                using var seed = conn.CreateCommand();
                seed.CommandText = @"
INSERT INTO Rooms(RoomNo,Type,PricePerNight,Status) VALUES
('101','Standard',25.00,'Available'),
('102','Deluxe',35.00,'Available'),
('201','Suite',55.00,'Available');
";
                seed.ExecuteNonQuery();
            }
        }
    }
}