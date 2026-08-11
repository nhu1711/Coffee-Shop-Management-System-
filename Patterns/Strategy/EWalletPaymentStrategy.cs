using System;

namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Payment via e-wallet (MoMo, ZaloPay, VNPay, etc.).
    /// </summary>
    public class EWalletPaymentStrategy : IPaymentStrategy
    {
        public string MethodName => "E-Wallet";

        public string Pay(decimal totalAmount)
        {
            // In a real system this would call the e-wallet gateway API.
            // For demo, we simulate an instant approval.
            string reference = $"EWALLET-{DateTime.Now:yyyyMMddHHmmss}";
            return reference;
        }
    }
}
