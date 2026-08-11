using System;

namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Payment via bank transfer / QR code.
    /// </summary>
    public class BankTransferPaymentStrategy : IPaymentStrategy
    {
        public string MethodName => "Bank Transfer";

        public string Pay(decimal totalAmount)
        {
            // In a real system this would call the banking API.
            // For demo, we simulate an instant approval.
            string reference = $"BANK-{DateTime.Now:yyyyMMddHHmmss}";
            return reference;
        }
    }
}
