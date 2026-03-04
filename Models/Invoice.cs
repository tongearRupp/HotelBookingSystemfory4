using System;

namespace HotelBookingSystem.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int Nights { get; set; }
        public decimal RoomTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}