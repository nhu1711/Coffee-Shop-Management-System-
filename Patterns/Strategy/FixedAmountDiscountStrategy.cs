using System;

namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Discount by a fixed VND amount (e.g. 20,000 VND off).
    /// Discount is capped at the subtotal so it never goes negative.
    /// </summary>
    public class FixedAmountDiscountStrategy : IDiscountStrategy
    {
        private readonly decimal _amount;

        public string Description => $"{_amount:N0} VND Off";

        public FixedAmountDiscountStrategy(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Discount amount cannot be negative.");
            _amount = amount;
        }

        public decimal Calculate(decimal subtotal)
        {
            return Math.Min(_amount, subtotal);
        }
    }
}
