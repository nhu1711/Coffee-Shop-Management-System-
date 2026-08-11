namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Strategy interface for discount calculation.
    /// </summary>
    public interface IDiscountStrategy
    {
        /// <summary>
        /// Calculate the discount amount given the subtotal.
        /// </summary>
        decimal Calculate(decimal subtotal);

        /// <summary>
        /// Human-readable description of this strategy (shown in UI).
        /// </summary>
        string Description { get; }
    }
}
