using System;
using System.Collections.Generic;

namespace CoffeeShopManagement.Models.DTO
{
    /// <summary>
    /// Carries the full billing result from frmPayment to frmInvoice.
    /// </summary>
    public class PaymentResultViewModel
    {
        // ── Order items from Decorator ──────────────────────────────────────
        public List<OrderItemViewModel> OrderItems { get; set; } = new List<OrderItemViewModel>();

        // ── Pricing breakdown ────────────────────────────────────────────────
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        // ── Promotion applied ────────────────────────────────────────────────
        public string PromotionCode { get; set; }
        public string PromotionName { get; set; }

        // ── Payment details ──────────────────────────────────────────────────
        public string PaymentMethod { get; set; }
        public string PaymentReference { get; set; }
        public DateTime PaymentDate { get; set; }

        // ── Cashier ──────────────────────────────────────────────────────────
        public string CashierName { get; set; }
    }
}
