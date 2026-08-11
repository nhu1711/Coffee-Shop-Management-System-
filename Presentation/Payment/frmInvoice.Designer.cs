namespace CoffeeShopManagement.Presentation.Payment
{
    partial class frmInvoice
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblShopAddress = new System.Windows.Forms.Label();
            this.lblShopPhone = new System.Windows.Forms.Label();
            this.lblInvoiceTitle = new System.Windows.Forms.Label();
            this.pnlMeta = new System.Windows.Forms.Panel();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            this.lblPayMethod = new System.Windows.Forms.Label();
            this.lblPayRef = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this.lvItems = new System.Windows.Forms.ListView();
            this.colItem = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colQty = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUnitPr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTotalPr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.lblSubtotalLbl = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblPromoLbl = new System.Windows.Forms.Label();
            this.lblPromo = new System.Windows.Forms.Label();
            this.lblDiscountLbl = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblTotalLbl = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblThankYou = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMeta.SuspendLayout();
            this.pnlTotals.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.pnlHeader.Controls.Add(this.lblShopName);
            this.pnlHeader.Controls.Add(this.lblShopAddress);
            this.pnlHeader.Controls.Add(this.lblShopPhone);
            this.pnlHeader.Controls.Add(this.lblInvoiceTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(840, 164);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblShopName
            // 
            this.lblShopName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(182, 0);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(480, 54);
            this.lblShopName.TabIndex = 0;
            this.lblShopName.Text = "Coffee Shop";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblShopAddress
            // 
            this.lblShopAddress.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblShopAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(190)))), ((int)(((byte)(170)))));
            this.lblShopAddress.Location = new System.Drawing.Point(127, 54);
            this.lblShopAddress.Name = "lblShopAddress";
            this.lblShopAddress.Size = new System.Drawing.Size(576, 76);
            this.lblShopAddress.TabIndex = 1;
            this.lblShopAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblShopPhone
            // 
            this.lblShopPhone.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblShopPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(190)))), ((int)(((byte)(170)))));
            this.lblShopPhone.Location = new System.Drawing.Point(-3, 46);
            this.lblShopPhone.Name = "lblShopPhone";
            this.lblShopPhone.Size = new System.Drawing.Size(480, 42);
            this.lblShopPhone.TabIndex = 2;
            this.lblShopPhone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInvoiceTitle
            // 
            this.lblInvoiceTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblInvoiceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(190)))), ((int)(((byte)(170)))));
            this.lblInvoiceTitle.Location = new System.Drawing.Point(186, 124);
            this.lblInvoiceTitle.Name = "lblInvoiceTitle";
            this.lblInvoiceTitle.Size = new System.Drawing.Size(480, 40);
            this.lblInvoiceTitle.TabIndex = 3;
            this.lblInvoiceTitle.Text = "— RECEIPT —";
            this.lblInvoiceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMeta
            // 
            this.pnlMeta.BackColor = System.Drawing.Color.Transparent;
            this.pnlMeta.Controls.Add(this.lblInvoiceDate);
            this.pnlMeta.Controls.Add(this.lblPayMethod);
            this.pnlMeta.Controls.Add(this.lblPayRef);
            this.pnlMeta.Controls.Add(this.lblCashier);
            this.pnlMeta.Location = new System.Drawing.Point(12, 170);
            this.pnlMeta.Name = "pnlMeta";
            this.pnlMeta.Size = new System.Drawing.Size(828, 155);
            this.pnlMeta.TabIndex = 1;
            this.pnlMeta.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMeta_Paint);
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lblInvoiceDate.Location = new System.Drawing.Point(5, 13);
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Size = new System.Drawing.Size(450, 25);
            this.lblInvoiceDate.TabIndex = 0;
            // 
            // lblPayMethod
            // 
            this.lblPayMethod.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lblPayMethod.Location = new System.Drawing.Point(3, 90);
            this.lblPayMethod.Name = "lblPayMethod";
            this.lblPayMethod.Size = new System.Drawing.Size(450, 24);
            this.lblPayMethod.TabIndex = 2;
            // 
            // lblPayRef
            // 
            this.lblPayRef.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lblPayRef.Location = new System.Drawing.Point(5, 114);
            this.lblPayRef.Name = "lblPayRef";
            this.lblPayRef.Size = new System.Drawing.Size(443, 30);
            this.lblPayRef.TabIndex = 3;
            // 
            // lblCashier
            // 
            this.lblCashier.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lblCashier.Location = new System.Drawing.Point(3, 53);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(450, 25);
            this.lblCashier.TabIndex = 1;
            this.lblCashier.Click += new System.EventHandler(this.lblCashier_Click);
            // 
            // lvItems
            // 
            this.lvItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colItem,
            this.colQty,
            this.colUnitPr,
            this.colTotalPr});
            this.lvItems.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lvItems.FullRowSelect = true;
            this.lvItems.GridLines = true;
            this.lvItems.HideSelection = false;
            this.lvItems.Location = new System.Drawing.Point(8, 331);
            this.lvItems.Name = "lvItems";
            this.lvItems.Size = new System.Drawing.Size(832, 236);
            this.lvItems.TabIndex = 2;
            this.lvItems.UseCompatibleStateImageBehavior = false;
            this.lvItems.View = System.Windows.Forms.View.Details;
            // 
            // colItem
            // 
            this.colItem.Text = "Item";
            this.colItem.Width = 220;
            // 
            // colQty
            // 
            this.colQty.Text = "Qty";
            this.colQty.Width = 40;
            // 
            // colUnitPr
            // 
            this.colUnitPr.Text = "Unit";
            this.colUnitPr.Width = 90;
            // 
            // colTotalPr
            // 
            this.colTotalPr.Text = "Total";
            this.colTotalPr.Width = 90;
            // 
            // pnlTotals
            // 
            this.pnlTotals.BackColor = System.Drawing.Color.Transparent;
            this.pnlTotals.Controls.Add(this.lblSubtotalLbl);
            this.pnlTotals.Controls.Add(this.lblSubtotal);
            this.pnlTotals.Controls.Add(this.lblPromoLbl);
            this.pnlTotals.Controls.Add(this.lblPromo);
            this.pnlTotals.Controls.Add(this.lblDiscountLbl);
            this.pnlTotals.Controls.Add(this.lblDiscount);
            this.pnlTotals.Controls.Add(this.pnlDivider);
            this.pnlTotals.Controls.Add(this.lblTotalLbl);
            this.pnlTotals.Controls.Add(this.lblTotal);
            this.pnlTotals.Location = new System.Drawing.Point(12, 591);
            this.pnlTotals.Name = "pnlTotals";
            this.pnlTotals.Size = new System.Drawing.Size(828, 183);
            this.pnlTotals.TabIndex = 3;
            // 
            // lblSubtotalLbl
            // 
            this.lblSubtotalLbl.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblSubtotalLbl.Location = new System.Drawing.Point(6, 3);
            this.lblSubtotalLbl.Name = "lblSubtotalLbl";
            this.lblSubtotalLbl.Size = new System.Drawing.Size(300, 20);
            this.lblSubtotalLbl.TabIndex = 0;
            this.lblSubtotalLbl.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblSubtotal.Location = new System.Drawing.Point(653, 6);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(158, 20);
            this.lblSubtotal.TabIndex = 1;
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSubtotal.Click += new System.EventHandler(this.lblSubtotal_Click);
            // 
            // lblPromoLbl
            // 
            this.lblPromoLbl.Font = new System.Drawing.Font("Courier New", 8.5F);
            this.lblPromoLbl.Location = new System.Drawing.Point(6, 36);
            this.lblPromoLbl.Name = "lblPromoLbl";
            this.lblPromoLbl.Size = new System.Drawing.Size(155, 23);
            this.lblPromoLbl.TabIndex = 2;
            this.lblPromoLbl.Text = "Promotion:";
            // 
            // lblPromo
            // 
            this.lblPromo.Font = new System.Drawing.Font("Courier New", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblPromo.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblPromo.Location = new System.Drawing.Point(418, 33);
            this.lblPromo.Name = "lblPromo";
            this.lblPromo.Size = new System.Drawing.Size(393, 31);
            this.lblPromo.TabIndex = 3;
            this.lblPromo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountLbl
            // 
            this.lblDiscountLbl.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblDiscountLbl.Location = new System.Drawing.Point(6, 67);
            this.lblDiscountLbl.Name = "lblDiscountLbl";
            this.lblDiscountLbl.Size = new System.Drawing.Size(155, 20);
            this.lblDiscountLbl.TabIndex = 4;
            this.lblDiscountLbl.Text = "Discount:";
            this.lblDiscountLbl.Click += new System.EventHandler(this.lblDiscountLbl_Click);
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblDiscount.ForeColor = System.Drawing.Color.Green;
            this.lblDiscount.Location = new System.Drawing.Point(653, 64);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(158, 20);
            this.lblDiscount.TabIndex = 5;
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDiscount.Click += new System.EventHandler(this.lblDiscount_Click);
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.pnlDivider.Location = new System.Drawing.Point(8, 93);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(816, 10);
            this.pnlDivider.TabIndex = 6;
            // 
            // lblTotalLbl
            // 
            this.lblTotalLbl.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblTotalLbl.Location = new System.Drawing.Point(2, 115);
            this.lblTotalLbl.Name = "lblTotalLbl";
            this.lblTotalLbl.Size = new System.Drawing.Size(149, 48);
            this.lblTotalLbl.TabIndex = 7;
            this.lblTotalLbl.Text = "TOTAL:";
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblTotal.Location = new System.Drawing.Point(566, 115);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(258, 48);
            this.lblTotal.TabIndex = 8;
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblThankYou
            // 
            this.lblThankYou.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblThankYou.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(80)))), ((int)(((byte)(50)))));
            this.lblThankYou.Location = new System.Drawing.Point(182, 777);
            this.lblThankYou.Name = "lblThankYou";
            this.lblThankYou.Size = new System.Drawing.Size(480, 63);
            this.lblThankYou.TabIndex = 4;
            this.lblThankYou.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(12, 843);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(374, 71);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = "Print / Preview";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(462, 843);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(374, 71);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Done";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmInvoice
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(850, 926);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMeta);
            this.Controls.Add(this.lvItems);
            this.Controls.Add(this.pnlTotals);
            this.Controls.Add(this.lblThankYou);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Invoice";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMeta.ResumeLayout(false);
            this.pnlTotals.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblShopAddress;
        private System.Windows.Forms.Label lblShopPhone;
        private System.Windows.Forms.Label lblInvoiceTitle;

        private System.Windows.Forms.Panel pnlMeta;
        private System.Windows.Forms.Label lblInvoiceDate;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.Label lblPayRef;
        private System.Windows.Forms.Label lblPayMethod;

        private System.Windows.Forms.ListView lvItems;
        private System.Windows.Forms.ColumnHeader colItem;
        private System.Windows.Forms.ColumnHeader colQty;
        private System.Windows.Forms.ColumnHeader colUnitPr;
        private System.Windows.Forms.ColumnHeader colTotalPr;

        private System.Windows.Forms.Panel pnlTotals;
        private System.Windows.Forms.Label lblSubtotalLbl;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblPromoLbl;
        private System.Windows.Forms.Label lblPromo;
        private System.Windows.Forms.Label lblDiscountLbl;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblTotalLbl;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.Label lblThankYou;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
    }
}
