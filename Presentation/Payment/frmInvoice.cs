using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Singleton;

namespace CoffeeShopManagement.Presentation.Payment
{
    public partial class frmInvoice : Form
    {
        private readonly PaymentResultViewModel _result;

        public frmInvoice(PaymentResultViewModel result)
        {
            InitializeComponent();
            _result = result ?? throw new ArgumentNullException(nameof(result));
            Load += frmInvoice_Load;
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            PopulateInvoice();
        }

        private void PopulateInvoice()
        {
            lblShopName.Text = SystemConfigManager.Instance.ShopName;
            lblShopAddress.Text = SystemConfigManager.Instance.Address;
            lblShopPhone.Text = SystemConfigManager.Instance.Phone;

            lblInvoiceDate.Text = $"Date  : {_result.PaymentDate:dd/MM/yyyy HH:mm:ss}";
            lblCashier.Text = $"Cashier: {_result.CashierName}";
            lblPayRef.Text = $"Ref   : {_result.PaymentReference}";
            lblPayMethod.Text = $"Method : {_result.PaymentMethod}";

            lvItems.Items.Clear();
            foreach (var item in _result.OrderItems)
            {
                var lvi = new ListViewItem(item.Description);
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add(item.UnitPrice.ToString("N0"));
                lvi.SubItems.Add(item.TotalPrice.ToString("N0"));
                lvItems.Items.Add(lvi);
            }

            lblSubtotal.Text = $"{_result.Subtotal:N0} VND";
            lblPromo.Text = $"{_result.PromotionName} ({_result.PromotionCode})";
            lblDiscount.Text = $"- {_result.DiscountAmount:N0} VND";
            lblTotal.Text = $"{_result.TotalAmount:N0} VND";

            lblThankYou.Text = "Thank you for your visit! ☕";
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PrintInvoicePage;

            using (PrintPreviewDialog ppd = new PrintPreviewDialog())
            {
                ppd.Document = pd;
                ppd.ShowDialog();
            }
        }

        private void PrintInvoicePage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font hdrFont = new Font("Courier New", 10, FontStyle.Bold);
            Font regFont = new Font("Courier New", 9);
            Font bigFont = new Font("Courier New", 12, FontStyle.Bold);

            float y = 20f;
            float x = 30f;
            float lineH = 18f;

            string shopName = SystemConfigManager.Instance.ShopName;
            string shopAddress = SystemConfigManager.Instance.Address;
            string shopPhone = SystemConfigManager.Instance.Phone;

            g.DrawString(shopName, hdrFont, Brushes.Black, CenterX(shopName, hdrFont, g, e), y); y += lineH;
            g.DrawString(shopAddress, regFont, Brushes.Black, CenterX(shopAddress, regFont, g, e), y); y += lineH;
            g.DrawString(shopPhone, regFont, Brushes.Black, CenterX(shopPhone, regFont, g, e), y); y += lineH * 1.5f;

            g.DrawString("RECEIPT", hdrFont, Brushes.Black, CenterX("RECEIPT", hdrFont, g, e), y); y += lineH * 1.5f;

            g.DrawString($"Date   : {_result.PaymentDate:dd/MM/yyyy HH:mm}", regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"Cashier: {_result.CashierName}", regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"Method : {_result.PaymentMethod}", regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"Ref    : {_result.PaymentReference}", regFont, Brushes.Black, x, y); y += lineH * 1.5f;

            g.DrawString(new string('-', 48), regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"{"Item",-28}{"Qty",3} {"Price",10}", regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString(new string('-', 48), regFont, Brushes.Black, x, y); y += lineH;

            foreach (var item in _result.OrderItems)
            {
                string desc = item.Description.Length > 27
                    ? item.Description.Substring(0, 27)
                    : item.Description;

                g.DrawString($"{desc,-28}{item.Quantity,3} {item.TotalPrice,10:N0}", regFont, Brushes.Black, x, y);
                y += lineH;
            }

            g.DrawString(new string('-', 48), regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"{"Subtotal:",-32}{_result.Subtotal,12:N0}", regFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"{"Discount (" + _result.PromotionCode + "):",-32}{_result.DiscountAmount,12:N0}", regFont, Brushes.Green, x, y); y += lineH;
            g.DrawString(new string('=', 48), hdrFont, Brushes.Black, x, y); y += lineH;
            g.DrawString($"{"TOTAL:",-32}{_result.TotalAmount,12:N0}", bigFont, Brushes.Black, x, y); y += lineH * 2f;
            g.DrawString("Thank you for your visit! ☕", regFont, Brushes.Black,
                CenterX("Thank you for your visit! ☕", regFont, g, e), y);

            hdrFont.Dispose();
            regFont.Dispose();
            bigFont.Dispose();
        }

        private float CenterX(string text, Font font, Graphics g, PrintPageEventArgs e)
        {
            float w = g.MeasureString(text, font).Width;
            return (e.PageBounds.Width - w) / 2f;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblDiscountLbl_Click(object sender, EventArgs e)
        {

        }

        private void pnlMeta_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDiscount_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void lblCashier_Click(object sender, EventArgs e)
        {

        }
    }
}