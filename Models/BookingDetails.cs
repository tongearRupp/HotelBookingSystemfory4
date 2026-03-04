using System;

namespace HotelBookingSystem.Models
{
    public class BookingDetails
    {
        public int BookingId { get; set; }
        public string BookingStatus { get; set; } = "";

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public int RoomId { get; set; }
        public string RoomNo { get; set; } = "";
        public string RoomType { get; set; } = "";
        public decimal PricePerNight { get; set; }

        public int GuestId { get; set; }
        public string GuestName { get; set; } = "";
        public string GuestPhone { get; set; } = "";
    }
}