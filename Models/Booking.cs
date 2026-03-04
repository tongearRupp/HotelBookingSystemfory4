using System;

namespace HotelBookingSystem.Models
{
    public enum BookingStatus { Reserved, CheckedIn, CheckedOut, Cancelled }

    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int GuestId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Reserved;
    }
}