using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopManagement.BS.Payment;
using CoffeeShopManagement.DB;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Singleton;
using CoffeeShopManagement.Patterns.Observer;
using System.Data;


namespace CoffeeShopManagement.Presentation.Payment
{
    /// <summary>
    /// Payment screen — lets cashier:
    ///   • Review the order items (from Decorator — or test data)
    ///   • Select a promotion  → IDiscountStrategy
    ///   • Select payment method → IPaymentStrategy
    ///   • Confirm payment → opens frmInvoice
    /// </summary>
    public partial class frmPayment : Form
    {
        // ── Dependencies ─────────────────────────────────────────────────────
        private readonly BSPayment _bsPayment = new BSPayment();
        private readonly DBPayment _dbPayment = new DBPayment();
        private readonly List<OrderItemViewModel> _orderItems;

        // ── State ────────────────────────────────────────────────────────────
        private List<PromotionViewModel> _promotions;
        private PromotionViewModel _selectedPromotion;
        private string _selectedPaymentMethod = "Cash";
        private int _orderId;
        private decimal _orderTotalFromDB;
        private string _orderCode = "";

        // ── Test constants (thay cho Singleton chưa implement) ───────────────
        private const string TEST_SHOP_HEADER = "☕ Coffee Shop Management";
        private const string TEST_CASHIER_NAME = "Nguyen Van A";

        // ── Constructor ──────────────────────────────────────────────────────
        public frmPayment(List<OrderItemViewModel> orderItems)
        {
            InitializeComponent();
            _orderItems = orderItems ?? new List<OrderItemViewModel>();
            Load += frmPayment_Load;
        }

        // ── Form load ────────────────────────────────────────────────────────
        private void frmPayment_Load(object sender, EventArgs e)
        {
            lblShopHeader.Text = SystemConfigManager.Instance.GetHeader();
            lblCashier.Text = $"Cashier: {CurrentUserSession.Instance.FullName}";

            LoadLatestOrderFromDB();
            LoadOrderItems();
            LoadPromotions();
            SetupPaymentMethodRadios();
            RefreshTotals();
        }

        // ── Order items ───────────────────────────────────────────────────────
        private void LoadOrderItems()
        {
            lvOrderItems.Items.Clear();
            foreach (var item in _orderItems)
            {
                var lvi = new ListViewItem(item.Description);
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add(item.UnitPrice.ToString("N0"));
                lvi.SubItems.Add(item.TotalPrice.ToString("N0"));
                lvOrderItems.Items.Add(lvi);
            }
        }
        /// <summary>
        /// Lấy Order mới nhất từ DB
        /// </summary>
        private void LoadLatestOrderFromDB()
        {
            DataRow order = _dbPayment.GetLatestOrder();

            if (order == null)
            {
                MessageBox.Show("No latest order found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _orderId = Convert.ToInt32(order["OrderID"]);
            _orderCode = order["OrderCode"].ToString();
            _orderTotalFromDB = Convert.ToDecimal(order["TotalAmount"]);
            //try
            //{
            //    var order = _dbPayment.GetLatestOrder();

            //    if (order != null)
            //    {
            //        _orderId = Convert.ToInt32(order["OrderID"]);
            //        _orderTotalFromDB = Convert.ToDecimal(order["TotalAmount"]);

            //        _orderItems.Clear();
            //        _orderItems.AddRange(_dbPayment.GetOrderItems(_orderId));

            //        // (Optional) hiển thị nếu bạn có label
            //        // lblOrderCode.Text = order["OrderCode"].ToString();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Không tìm thấy Order để thanh toán!");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Lỗi khi load Order: " + ex.Message);
            //}
        }

        // ── Promotions ────────────────────────────────────────────────────────
        private void LoadPromotions()
        {
            try
            {
                _promotions = _bsPayment.GetActivePromotions();

                // Nếu DB trả về rỗng, fallback về demo list
                if (_promotions == null || _promotions.Count == 0)
                    _promotions = GetDemoPromotions();
            }
            catch
            {
                // DB chưa kết nối — dùng demo list để test UI
                _promotions = GetDemoPromotions();
            }

            cboPromotion.DataSource = _promotions;
            cboPromotion.DisplayMember = "PromotionName";
            cboPromotion.ValueMember = "PromotionID";
            cboPromotion.SelectedIndex = 0;
            _selectedPromotion = _promotions[0];
        }

        private List<PromotionViewModel> GetDemoPromotions()
        {
            return new List<PromotionViewModel>
            {
                new PromotionViewModel { PromotionID = 1, PromotionCode = "NOCODE",  PromotionName = "No Promotion",     DiscountType = "Percentage",  DiscountValue = 0,     MinOrderAmount = 0 },
                new PromotionViewModel { PromotionID = 2, PromotionCode = "SUMER10", PromotionName = "Summer 10% Off",   DiscountType = "Percentage",  DiscountValue = 10,    MinOrderAmount = 50000 },
                new PromotionViewModel { PromotionID = 3, PromotionCode = "VND20K",  PromotionName = "20,000 VND Off",   DiscountType = "FixedAmount", DiscountValue = 20000, MinOrderAmount = 100000 },
                new PromotionViewModel { PromotionID = 4, PromotionCode = "MEMBER",  PromotionName = "Member 5% Off",    DiscountType = "Percentage",  DiscountValue = 5,     MinOrderAmount = 0 }
            };
        }

        private void cboPromotion_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedPromotion = cboPromotion.SelectedItem as PromotionViewModel;
            RefreshTotals();
        }

        // ── Payment method radios ─────────────────────────────────────────────
        private void SetupPaymentMethodRadios()
        {
            rbCash.Checked = true;
            rbCash.CheckedChanged += PaymentMethod_Changed;
            rbBankTransfer.CheckedChanged += PaymentMethod_Changed;
            rbEWallet.CheckedChanged += PaymentMethod_Changed;
        }

        private void PaymentMethod_Changed(object sender, EventArgs e)
        {
            if (rbCash.Checked)             _selectedPaymentMethod = "Cash";
            else if (rbBankTransfer.Checked) _selectedPaymentMethod = "Bank Transfer";
            else if (rbEWallet.Checked)      _selectedPaymentMethod = "E-Wallet";
        }

        // ── Totals ────────────────────────────────────────────────────────────
        private void RefreshTotals()
        {
            decimal subtotal = 0m;
            //foreach (var item in _orderItems)
            //subtotal += item.TotalPrice;
            foreach (var item in _orderItems)
                subtotal += item.TotalPrice;

            decimal discount = 0m;
            if (_selectedPromotion != null)
            {
                var strategy = _bsPayment.CreateDiscountStrategy(_selectedPromotion);
                discount = strategy.Calculate(subtotal);
            }

            decimal total = subtotal - discount;

            lblSubtotal.Text = $"{subtotal:N0} VND";
            lblDiscount.Text = $"- {discount:N0} VND";
            lblTotal.Text    = $"{total:N0} VND";

            // Cảnh báo nếu chưa đạt MinOrderAmount
            if (_selectedPromotion != null && _selectedPromotion.MinOrderAmount > 0
                && subtotal < _selectedPromotion.MinOrderAmount)
            {
                lblPromoWarning.Text      = $"⚠ Min. order {_selectedPromotion.MinOrderAmount:N0} VND required for this promotion.";
                lblPromoWarning.ForeColor = Color.OrangeRed;
                lblPromoWarning.Visible   = true;
            }
            else
            {
                lblPromoWarning.Visible = false;
            }
        }

        // ── Confirm payment ───────────────────────────────────────────────────
        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            try
            {
                PaymentResultViewModel result = _bsPayment.ProcessPayment(
                    _orderItems,
                    _selectedPromotion,
                    _selectedPaymentMethod,
                    CurrentUserSession.Instance.FullName
                );

                int paymentId = _dbPayment.SavePayment(
                    _orderId,
                    _selectedPaymentMethod,
                    result.TotalAmount,
                    "Completed",
                    result.PaymentReference
                );

                if (paymentId <= 0)
                {
                    MessageBox.Show("Failed to save payment!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool updated = _dbPayment.UpdateOrderStatusToPaid(_orderId);
                if (!updated)
                {
                    MessageBox.Show("Payment saved but failed to update order status to Paid.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Notify bartender: order đã thanh toán xong, sẵn sàng pha chế
                OrderService.Instance.CreateOrder(_orderId, _orderCode);

                frmInvoice frm = new frmInvoice(result);
                frm.ShowDialog();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //            decimal subtotal = 0m;
            //            foreach (var item in _orderItems) subtotal += item.TotalPrice;

            //            if (_selectedPromotion != null && _selectedPromotion.MinOrderAmount > 0
            //                && subtotal < _selectedPromotion.MinOrderAmount)
            //            {
            //                MessageBox.Show(
            //                    $"This promotion requires a minimum order of {_selectedPromotion.MinOrderAmount:N0} VND.\n" +
            //                    $"Current subtotal: {subtotal:N0} VND.\n\nPlease choose a different promotion.",
            //                    "Promotion Not Applicable",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Warning);
            //                return;
            //            }

            //            try
            //            {
            //                // TODO: thay TEST_CASHIER_NAME bằng CurrentUserSession.Instance.FullName khi có Singleton
            //                PaymentResultViewModel result = _bsPayment.ProcessPayment(
            //     _orderItems,
            //     _selectedPromotion,
            //     _selectedPaymentMethod,
            //     CurrentUserSession.Instance.FullName);

            //                int paymentId = _dbPayment.SavePayment(
            //    _orderId,
            //    _selectedPaymentMethod,
            //    result.TotalAmount,
            //    "Completed",
            //    result.PaymentReference
            //);

            //                if (paymentId <= 0)
            //                {
            //                    MessageBox.Show("Lưu Payment thất bại!");
            //                    return;
            //                }

            //                frmInvoice invoice = new frmInvoice(result);
            //                invoice.ShowDialog();
            //                this.Close();
            //            }
            //            catch (Exception ex)
            //            {
            //                MessageBox.Show($"Payment failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancel payment and return to cashier?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
    }
}
