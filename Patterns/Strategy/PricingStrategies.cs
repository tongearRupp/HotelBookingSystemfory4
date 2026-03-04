using HotelBookingSystem.Models;

namespace HotelBookingSystem.Patterns.Strategy
{
    public interface IPricingStrategy
    {
        decimal CalculateRoomTotal(Room room, int nights);
        decimal CalculateDiscount(decimal roomTotal);
    }

    public class NormalPricingStrategy : IPricingStrategy
    {
        public decimal CalculateRoomTotal(Room room, int nights) => room.PricePerNight * nights;
        public decimal CalculateDiscount(decimal roomTotal) => 0m;
    }

    public class WeekendPricingStrategy : IPricingStrategy
    {
        public decimal CalculateRoomTotal(Room room, int nights) => (room.PricePerNight * 1.10m) * nights;
        public decimal CalculateDiscount(decimal roomTotal) => 0m;
    }

    public class MemberPricingStrategy : IPricingStrategy
    {
        public decimal CalculateRoomTotal(Room room, int nights) => room.PricePerNight * nights;
        public decimal CalculateDiscount(decimal roomTotal) => roomTotal * 0.05m;
    }
}