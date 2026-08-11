using System;

namespace CoffeeShopManagement.Models.DTO
{
    /// <summary>
    /// DTO mapping the Promotions table for use in the payment screen.
    /// </summary>
    public class PromotionViewModel
    {
        public int PromotionID { get; set; }
        public string PromotionCode { get; set; }
        public string PromotionName { get; set; }

        /// <summary>"Percentage" or "FixedAmount"</summary>
        public string DiscountType { get; set; }

        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return PromotionName;
        }
    }
}
