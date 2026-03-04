namespace HotelBookingSystem.Models
{
    public enum RoomStatus { Available, Reserved, Occupied, Maintenance }

    public class Room
    {
        public int Id { get; set; }
        public string RoomNo { get; set; } = "";
        public string Type { get; set; } = "Standard";
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Available;
    }
}