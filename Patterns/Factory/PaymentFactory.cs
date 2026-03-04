namespace HotelBookingSystem.Patterns.Factory
{
    public interface IPayment
    {
        string Name { get; }
        bool Pay(decimal amount);
    }

    public class CashPayment : IPayment
    {
        public string Name => "Cash";
        public bool Pay(decimal amount) => true;
    }

    public class CardPayment : IPayment
    {
        public string Name => "Card";
        public bool Pay(decimal amount) => true;
    }

    public class QrPayment : IPayment
    {
        public string Name => "QR";
        public bool Pay(decimal amount) => true;
    }

    public static class PaymentFactory
    {
        public static IPayment Create(string method)
        {
            return method.Trim().ToLower() switch
            {
                "cash" => new CashPayment(),
                "card" => new CardPayment(),
                "qr" or "qrcode" => new QrPayment(),
                _ => new CashPayment()
            };
        }
    }
}