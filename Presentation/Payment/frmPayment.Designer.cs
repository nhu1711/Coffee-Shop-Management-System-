namespace CoffeeShopManagement.Presentation.Payment
{
    partial class frmPayment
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
            this.lblShopHeader = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpOrderItems = new System.Windows.Forms.GroupBox();
            this.lvOrderItems = new System.Windows.Forms.ListView();
            this.colDescription = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colQty = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUnit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTotal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpPromotion = new System.Windows.Forms.GroupBox();
            this.lblPromotionLabel = new System.Windows.Forms.Label();
            this.cboPromotion = new System.Windows.Forms.ComboBox();
            this.lblPromoWarning = new System.Windows.Forms.Label();
            this.grpPaymentMethod = new System.Windows.Forms.GroupBox();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.rbBankTransfer = new System.Windows.Forms.RadioButton();
            this.rbEWallet = new System.Windows.Forms.RadioButton();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.lblSubtotalLabel = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountLabel = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnConfirmPayment = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpOrderItems.SuspendLayout();
            this.grpPromotion.SuspendLayout();
            this.grpPaymentMethod.SuspendLayout();
            this.grpSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblShopHeader
            // 
            this.lblShopHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblShopHeader.ForeColor = System.Drawing.Color.Gray;
            this.lblShopHeader.Location = new System.Drawing.Point(71, 53);
            this.lblShopHeader.Name = "lblShopHeader";
            this.lblShopHeader.Size = new System.Drawing.Size(760, 33);
            this.lblShopHeader.TabIndex = 0;
            this.lblShopHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCashier
            // 
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCashier.ForeColor = System.Drawing.Color.Gray;
            this.lblCashier.Location = new System.Drawing.Point(12, 68);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(760, 18);
            this.lblCashier.TabIndex = 2;
            this.lblCashier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblTitle.Location = new System.Drawing.Point(71, -7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(760, 60);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "PAYMENT";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpOrderItems
            // 
            this.grpOrderItems.Controls.Add(this.lvOrderItems);
            this.grpOrderItems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpOrderItems.Location = new System.Drawing.Point(12, 89);
            this.grpOrderItems.Name = "grpOrderItems";
            this.grpOrderItems.Size = new System.Drawing.Size(886, 226);
            this.grpOrderItems.TabIndex = 3;
            this.grpOrderItems.TabStop = false;
            this.grpOrderItems.Text = "Order Items";
            // 
            // lvOrderItems
            // 
            this.lvOrderItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDescription,
            this.colQty,
            this.colUnit,
            this.colTotal});
            this.lvOrderItems.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lvOrderItems.FullRowSelect = true;
            this.lvOrderItems.GridLines = true;
            this.lvOrderItems.HideSelection = false;
            this.lvOrderItems.Location = new System.Drawing.Point(10, 38);
            this.lvOrderItems.Name = "lvOrderItems";
            this.lvOrderItems.Size = new System.Drawing.Size(870, 182);
            this.lvOrderItems.TabIndex = 0;
            this.lvOrderItems.UseCompatibleStateImageBehavior = false;
            this.lvOrderItems.View = System.Windows.Forms.View.Details;
            // 
            // colDescription
            // 
            this.colDescription.Text = "Item Description";
            this.colDescription.Width = 380;
            // 
            // colQty
            // 
            this.colQty.Text = "Qty";
            this.colQty.Width = 50;
            // 
            // colUnit
            // 
            this.colUnit.Text = "Unit Price (VND)";
            this.colUnit.Width = 140;
            // 
            // colTotal
            // 
            this.colTotal.Text = "Total (VND)";
            this.colTotal.Width = 140;
            // 
            // grpPromotion
            // 
            this.grpPromotion.Controls.Add(this.lblPromotionLabel);
            this.grpPromotion.Controls.Add(this.cboPromotion);
            this.grpPromotion.Controls.Add(this.lblPromoWarning);
            this.grpPromotion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPromotion.Location = new System.Drawing.Point(12, 321);
            this.grpPromotion.Name = "grpPromotion";
            this.grpPromotion.Size = new System.Drawing.Size(466, 133);
            this.grpPromotion.TabIndex = 4;
            this.grpPromotion.TabStop = false;
            this.grpPromotion.Text = "Promotion";
            // 
            // lblPromotionLabel
            // 
            this.lblPromotionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPromotionLabel.Location = new System.Drawing.Point(10, 35);
            this.lblPromotionLabel.Name = "lblPromotionLabel";
            this.lblPromotionLabel.Size = new System.Drawing.Size(120, 37);
            this.lblPromotionLabel.TabIndex = 0;
            this.lblPromotionLabel.Text = "Select Promotion:";
            // 
            // cboPromotion
            // 
            this.cboPromotion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPromotion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboPromotion.Location = new System.Drawing.Point(136, 32);
            this.cboPromotion.Name = "cboPromotion";
            this.cboPromotion.Size = new System.Drawing.Size(310, 40);
            this.cboPromotion.TabIndex = 1;
            this.cboPromotion.SelectedIndexChanged += new System.EventHandler(this.cboPromotion_SelectedIndexChanged);
            // 
            // lblPromoWarning
            // 
            this.lblPromoWarning.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblPromoWarning.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblPromoWarning.Location = new System.Drawing.Point(11, 75);
            this.lblPromoWarning.Name = "lblPromoWarning";
            this.lblPromoWarning.Size = new System.Drawing.Size(435, 48);
            this.lblPromoWarning.TabIndex = 2;
            this.lblPromoWarning.Visible = false;
            // 
            // grpPaymentMethod
            // 
            this.grpPaymentMethod.Controls.Add(this.rbCash);
            this.grpPaymentMethod.Controls.Add(this.rbBankTransfer);
            this.grpPaymentMethod.Controls.Add(this.rbEWallet);
            this.grpPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPaymentMethod.Location = new System.Drawing.Point(12, 460);
            this.grpPaymentMethod.Name = "grpPaymentMethod";
            this.grpPaymentMethod.Size = new System.Drawing.Size(466, 89);
            this.grpPaymentMethod.TabIndex = 5;
            this.grpPaymentMethod.TabStop = false;
            this.grpPaymentMethod.Text = "Payment Method";
            // 
            // rbCash
            // 
            this.rbCash.Checked = true;
            this.rbCash.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbCash.Location = new System.Drawing.Point(15, 28);
            this.rbCash.Name = "rbCash";
            this.rbCash.Size = new System.Drawing.Size(110, 40);
            this.rbCash.TabIndex = 0;
            this.rbCash.TabStop = true;
            this.rbCash.Text = "Cash";
            // 
            // rbBankTransfer
            // 
            this.rbBankTransfer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbBankTransfer.Location = new System.Drawing.Point(158, 28);
            this.rbBankTransfer.Name = "rbBankTransfer";
            this.rbBankTransfer.Size = new System.Drawing.Size(146, 40);
            this.rbBankTransfer.TabIndex = 1;
            this.rbBankTransfer.Text = "Bank Transfer";
            // 
            // rbEWallet
            // 
            this.rbEWallet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbEWallet.Location = new System.Drawing.Point(310, 28);
            this.rbEWallet.Name = "rbEWallet";
            this.rbEWallet.Size = new System.Drawing.Size(130, 40);
            this.rbEWallet.TabIndex = 2;
            this.rbEWallet.Text = "E-Wallet";
            // 
            // grpSummary
            // 
            this.grpSummary.Controls.Add(this.lblSubtotalLabel);
            this.grpSummary.Controls.Add(this.lblSubtotal);
            this.grpSummary.Controls.Add(this.lblDiscountLabel);
            this.grpSummary.Controls.Add(this.lblDiscount);
            this.grpSummary.Controls.Add(this.lblTotalLabel);
            this.grpSummary.Controls.Add(this.lblTotal);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSummary.Location = new System.Drawing.Point(488, 321);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(410, 228);
            this.grpSummary.TabIndex = 6;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Bill Summary";
            // 
            // lblSubtotalLabel
            // 
            this.lblSubtotalLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotalLabel.Location = new System.Drawing.Point(10, 35);
            this.lblSubtotalLabel.Name = "lblSubtotalLabel";
            this.lblSubtotalLabel.Size = new System.Drawing.Size(120, 50);
            this.lblSubtotalLabel.TabIndex = 0;
            this.lblSubtotalLabel.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotal.Location = new System.Drawing.Point(266, 35);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(138, 50);
            this.lblSubtotal.TabIndex = 1;
            this.lblSubtotal.Text = "0 VND";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountLabel
            // 
            this.lblDiscountLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiscountLabel.Location = new System.Drawing.Point(10, 92);
            this.lblDiscountLabel.Name = "lblDiscountLabel";
            this.lblDiscountLabel.Size = new System.Drawing.Size(152, 45);
            this.lblDiscountLabel.TabIndex = 2;
            this.lblDiscountLabel.Text = "Discount:";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDiscount.ForeColor = System.Drawing.Color.Green;
            this.lblDiscount.Location = new System.Drawing.Point(266, 87);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(138, 50);
            this.lblDiscount.TabIndex = 3;
            this.lblDiscount.Text = "- 0 VND";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblTotalLabel.Location = new System.Drawing.Point(8, 178);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(120, 40);
            this.lblTotalLabel.TabIndex = 4;
            this.lblTotalLabel.Text = "TOTAL:";
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblTotal.Location = new System.Drawing.Point(221, 174);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(183, 52);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "0 VND";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnConfirmPayment
            // 
            this.btnConfirmPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.btnConfirmPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmPayment.FlatAppearance.BorderSize = 0;
            this.btnConfirmPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnConfirmPayment.ForeColor = System.Drawing.Color.White;
            this.btnConfirmPayment.Location = new System.Drawing.Point(614, 584);
            this.btnConfirmPayment.Name = "btnConfirmPayment";
            this.btnConfirmPayment.Size = new System.Drawing.Size(284, 48);
            this.btnConfirmPayment.TabIndex = 7;
            this.btnConfirmPayment.Text = "Confirm Payment";
            this.btnConfirmPayment.UseVisualStyleBackColor = false;
            this.btnConfirmPayment.Click += new System.EventHandler(this.btnConfirmPayment_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(80)))), ((int)(((byte)(60)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(12, 584);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 48);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // frmPayment
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(910, 657);
            this.Controls.Add(this.lblShopHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblCashier);
            this.Controls.Add(this.grpOrderItems);
            this.Controls.Add(this.grpPromotion);
            this.Controls.Add(this.grpPaymentMethod);
            this.Controls.Add(this.grpSummary);
            this.Controls.Add(this.btnConfirmPayment);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.grpOrderItems.ResumeLayout(false);
            this.grpPromotion.ResumeLayout(false);
            this.grpPaymentMethod.ResumeLayout(false);
            this.grpSummary.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblShopHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCashier;

        private System.Windows.Forms.GroupBox grpOrderItems;
        private System.Windows.Forms.ListView lvOrderItems;
        private System.Windows.Forms.ColumnHeader colDescription;
        private System.Windows.Forms.ColumnHeader colQty;
        private System.Windows.Forms.ColumnHeader colUnit;
        private System.Windows.Forms.ColumnHeader colTotal;

        private System.Windows.Forms.GroupBox grpPromotion;
        private System.Windows.Forms.Label lblPromotionLabel;
        private System.Windows.Forms.ComboBox cboPromotion;
        private System.Windows.Forms.Label lblPromoWarning;

        private System.Windows.Forms.GroupBox grpPaymentMethod;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.RadioButton rbBankTransfer;
        private System.Windows.Forms.RadioButton rbEWallet;

        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.Label lblSubtotalLabel;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscountLabel;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTotalLabel;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.Button btnConfirmPayment;
        private System.Windows.Forms.Button btnCancel;
    }
}
