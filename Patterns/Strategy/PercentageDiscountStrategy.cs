using System;

namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Discount by a fixed percentage of the subtotal (e.g. 10% off).
    /// </summary>
    public class PercentageDiscountStrategy : IDiscountStrategy
    {
        private readonly decimal _percentage; // e.g. 10 means 10%

        public string Description => $"{_percentage}% Off";

        public PercentageDiscountStrategy(decimal percentage)
        {
            if (percentage < 0 || percentage > 100)
                throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");
            _percentage = percentage;
        }

        public decimal Calculate(decimal subtotal)
        {
            return Math.Round(subtotal * _percentage / 100m, 0);
        }
    }
}
