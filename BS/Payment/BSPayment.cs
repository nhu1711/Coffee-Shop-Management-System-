using System;
using System.Collections.Generic;
using System.Data;
using CoffeeShopManagement.DB;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Strategy;

namespace CoffeeShopManagement.BS.Payment
{
    /// <summary>
    /// Business-service layer for the payment workflow.
    /// Responsible for:
    ///   1. Loading promotions from DB and mapping them to IDiscountStrategy.
    ///   2. Applying the chosen discount to compute the final total.
    ///   3. Executing payment via the chosen IPaymentStrategy.
    ///   4. Building the PaymentResultViewModel for frmInvoice.
    /// </summary>
    public class BSPayment
    {
        private readonly DBPayment _dbPayment = new DBPayment();

        // ── Promotion loading ────────────────────────────────────────────────

        /// <summary>
        /// Loads all active promotions from the database as DTOs.
        /// </summary>
        public List<PromotionViewModel> GetActivePromotions()
        {
            DataSet ds = _dbPayment.GetActivePromotions();
            var list = new List<PromotionViewModel>();

            if (ds == null || ds.Tables.Count == 0) return list;

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                list.Add(new PromotionViewModel
                {
                    PromotionID = Convert.ToInt32(row["PromotionID"]),
                    PromotionCode = row["PromotionCode"].ToString(),
                    PromotionName = row["PromotionName"].ToString(),
                    DiscountType = row["DiscountType"].ToString(),
                    DiscountValue = Convert.ToDecimal(row["DiscountValue"]),
                    MinOrderAmount = Convert.ToDecimal(row["MinOrderAmount"]),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    EndDate = Convert.ToDateTime(row["EndDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }

            return list;
        }

        // ── Strategy factories ───────────────────────────────────────────────

        /// <summary>
        /// Creates the appropriate IDiscountStrategy for a PromotionViewModel.
        /// </summary>
        public IDiscountStrategy CreateDiscountStrategy(PromotionViewModel promo)
        {
            if (promo == null || promo.DiscountValue == 0)
                return new NoDiscountStrategy();

            switch (promo.DiscountType)
            {
                case "Percentage":
                    return new PercentageDiscountStrategy(promo.DiscountValue);
                case "FixedAmount":
                    return new FixedAmountDiscountStrategy(promo.DiscountValue);
                default:
                    return new NoDiscountStrategy();
            }
        }

        /// <summary>
        /// Creates the appropriate IPaymentStrategy for a method name string.
        /// Accepted values: "Cash", "Bank Transfer", "E-Wallet"
        /// </summary>
        public IPaymentStrategy CreatePaymentStrategy(string methodName)
        {
            switch (methodName)
            {
                case "Bank Transfer":
                    return new BankTransferPaymentStrategy();
                case "E-Wallet":
                    return new EWalletPaymentStrategy();
                default:
                    return new CashPaymentStrategy();
            }
        }

        // ── Core payment processing ──────────────────────────────────────────

        /// <summary>
        /// Calculates the order totals and executes payment.
        /// Returns a fully populated PaymentResultViewModel ready for frmInvoice.
        /// </summary>
        public PaymentResultViewModel ProcessPayment(
            List<OrderItemViewModel> orderItems,
            PromotionViewModel selectedPromotion,
            string paymentMethodName,
            string cashierName)
        {
            // 1. Compute subtotal from Decorator order items
            decimal subtotal = 0m;
            foreach (var item in orderItems)
                subtotal += item.TotalPrice;

            // 2. Apply discount strategy
            IDiscountStrategy discountStrategy = CreateDiscountStrategy(selectedPromotion);
            decimal discountAmount = discountStrategy.Calculate(subtotal);
            decimal totalAmount = subtotal - discountAmount;

            // 3. Execute payment strategy
            IPaymentStrategy paymentStrategy = CreatePaymentStrategy(paymentMethodName);
            string reference = paymentStrategy.Pay(totalAmount);

            // 4. Build result
            return new PaymentResultViewModel
            {
                OrderItems = orderItems,
                Subtotal = subtotal,
                DiscountAmount = discountAmount,
                TotalAmount = totalAmount,
                PromotionCode = selectedPromotion?.PromotionCode ?? "NOCODE",
                PromotionName = selectedPromotion?.PromotionName ?? "No Promotion",
                PaymentMethod = paymentStrategy.MethodName,
                PaymentReference = reference,
                PaymentDate = DateTime.Now,
                CashierName = cashierName
            };
        }
    }
}
