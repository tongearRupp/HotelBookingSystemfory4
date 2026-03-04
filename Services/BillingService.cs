using HotelBookingSystem.Models;
using HotelBookingSystem.Patterns.Strategy;
using System;

namespace HotelBookingSystem.Services
{
    public class BillingService
    {
        private IPricingStrategy _strategy;

        public BillingService(IPricingStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IPricingStrategy strategy) => _strategy = strategy;

        public Invoice GenerateInvoice(int bookingId, Room room, int nights)
        {
            var roomTotal = _strategy.CalculateRoomTotal(room, nights);
            var discount = _strategy.CalculateDiscount(roomTotal);

            return new Invoice
            {
                BookingId = bookingId,
                Nights = nights,
                RoomTotal = roomTotal,
                Discount = discount,
                GrandTotal = roomTotal - discount,
                CreatedAt = DateTime.Now
            };
        }
    }
}