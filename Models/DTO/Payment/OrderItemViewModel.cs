using System;

namespace CoffeeShopManagement.Models.DTO
{
    /// <summary>
    /// Represents a single line item in an order.
    /// Populated by the Decorator layer (or test data when Decorator is not yet implemented).
    /// </summary>
    public class OrderItemViewModel
    {
        /// <summary>Product name / description (e.g. "Cà phê sữa đá + Extra Shot")</summary>
        public string Description { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        /// <summary>Pre-calculated: UnitPrice × Quantity (Decorator sets this).</summary>
        public decimal TotalPrice { get; set; }
    }
}
