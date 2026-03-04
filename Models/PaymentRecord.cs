using System;

namespace HotelBookingSystem.Models
{
    public class PaymentRecord
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string Method { get; set; } = "Cash";
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.Now;
    }
}