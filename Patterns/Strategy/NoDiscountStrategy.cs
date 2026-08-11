namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// No discount — subtotal stays unchanged.
    /// </summary>
    public class NoDiscountStrategy : IDiscountStrategy
    {
        public string Description => "No Promotion";

        public decimal Calculate(decimal subtotal)
        {
            return 0m;
        }
    }
}
