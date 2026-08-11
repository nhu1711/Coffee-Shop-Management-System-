namespace CoffeeShopManagement.Patterns.Strategy
{
    /// <summary>
    /// Strategy interface for payment processing.
    /// </summary>
    public interface IPaymentStrategy
    {
        /// <summary>
        /// Execute the payment for the given total amount.
        /// Returns a payment reference / confirmation string on success.
        /// </summary>
        string Pay(decimal totalAmount);

        /// <summary>
        /// Method label shown in the UI (e.g. "Cash", "Bank Transfer", "E-Wallet").
        /// </summary>
        string MethodName { get; }
    }
}
