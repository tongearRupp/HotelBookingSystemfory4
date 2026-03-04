namespace HotelBookingSystem.Models
{
    public class Guest
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string IdCardOrPassport { get; set; } = "";
    }
}