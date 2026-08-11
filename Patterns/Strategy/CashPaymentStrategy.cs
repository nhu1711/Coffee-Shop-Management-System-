using System;

namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Payment via cash — always succeeds instantly.
    /// </summary>
    public class CashPaymentStrategy : IPaymentStrategy
    {
        public string MethodName => "Cash";

        public string Pay(decimal totalAmount)
        {
            // Cash payment requires no external processing.
            return $"CASH-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
