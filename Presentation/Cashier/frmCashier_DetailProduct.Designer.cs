namespace CoffeeShopManagement.Presentation.Cashier
{
    partial class frmCashier_DetailProduct
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbSize = new System.Windows.Forms.ComboBox();
            this.txtProductQuantity = new System.Windows.Forms.TextBox();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnEditAddOn = new System.Windows.Forms.Button();
            this.btnDeleteAddOns = new System.Windows.Forms.Button();
            this.btnSaveAddOn = new System.Windows.Forms.Button();
            this.nudAddOnQuantity = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbAddOnName = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbAddOnType = new System.Windows.Forms.ComboBox();
            this.dvgSelectedAddOns = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSaveandClose = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddOnQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgSelectedAddOns)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(418, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "EDIT PRODUCT";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Product name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Quantity:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(663, 20);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Size:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbSize);
            this.panel1.Controls.Add(this.txtProductQuantity);
            this.panel1.Controls.Add(this.txtProductName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(18, 88);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1164, 120);
            this.panel1.TabIndex = 4;
            // 
            // cmbSize
            // 
            this.cmbSize.FormattingEnabled = true;
            this.cmbSize.Location = new System.Drawing.Point(742, 6);
            this.cmbSize.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbSize.Name = "cmbSize";
            this.cmbSize.Size = new System.Drawing.Size(388, 33);
            this.cmbSize.TabIndex = 6;
            // 
            // txtProductQuantity
            // 
            this.txtProductQuantity.Location = new System.Drawing.Point(172, 50);
            this.txtProductQuantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProductQuantity.Name = "txtProductQuantity";
            this.txtProductQuantity.Size = new System.Drawing.Size(386, 31);
            this.txtProductQuantity.TabIndex = 5;
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(174, 9);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(386, 31);
            this.txtProductName.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnEditAddOn);
            this.groupBox1.Controls.Add(this.btnDeleteAddOns);
            this.groupBox1.Controls.Add(this.btnSaveAddOn);
            this.groupBox1.Controls.Add(this.nudAddOnQuantity);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbAddOnName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.cmbAddOnType);
            this.groupBox1.Controls.Add(this.dvgSelectedAddOns);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(20, 219);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1162, 358);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ADD-ONS";
            // 
            // btnEditAddOn
            // 
            this.btnEditAddOn.Location = new System.Drawing.Point(1018, 77);
            this.btnEditAddOn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditAddOn.Name = "btnEditAddOn";
            this.btnEditAddOn.Size = new System.Drawing.Size(112, 36);
            this.btnEditAddOn.TabIndex = 9;
            this.btnEditAddOn.Text = "Edit";
            this.btnEditAddOn.UseVisualStyleBackColor = true;
            this.btnEditAddOn.Click += new System.EventHandler(this.btnEditAddOn_Click);
            // 
            // btnDeleteAddOns
            // 
            this.btnDeleteAddOns.Location = new System.Drawing.Point(861, 77);
            this.btnDeleteAddOns.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDeleteAddOns.Name = "btnDeleteAddOns";
            this.btnDeleteAddOns.Size = new System.Drawing.Size(112, 36);
            this.btnDeleteAddOns.TabIndex = 8;
            this.btnDeleteAddOns.Text = "Delete";
            this.btnDeleteAddOns.UseVisualStyleBackColor = true;
            this.btnDeleteAddOns.Click += new System.EventHandler(this.btnDeleteAddOns_Click);
            // 
            // btnSaveAddOn
            // 
            this.btnSaveAddOn.Location = new System.Drawing.Point(566, 78);
            this.btnSaveAddOn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSaveAddOn.Name = "btnSaveAddOn";
            this.btnSaveAddOn.Size = new System.Drawing.Size(244, 36);
            this.btnSaveAddOn.TabIndex = 7;
            this.btnSaveAddOn.Text = "Save AddOn";
            this.btnSaveAddOn.UseVisualStyleBackColor = true;
            this.btnSaveAddOn.Click += new System.EventHandler(this.btnSaveAddOn_Click);
            // 
            // nudAddOnQuantity
            // 
            this.nudAddOnQuantity.Location = new System.Drawing.Point(741, 27);
            this.nudAddOnQuantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nudAddOnQuantity.Name = "nudAddOnQuantity";
            this.nudAddOnQuantity.Size = new System.Drawing.Size(180, 31);
            this.nudAddOnQuantity.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(561, 36);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(170, 25);
            this.label8.TabIndex = 5;
            this.label8.Text = "AddOn Quantity:";
            // 
            // cmbAddOnName
            // 
            this.cmbAddOnName.FormattingEnabled = true;
            this.cmbAddOnName.Location = new System.Drawing.Point(172, 78);
            this.cmbAddOnName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbAddOnName.Name = "cmbAddOnName";
            this.cmbAddOnName.Size = new System.Drawing.Size(268, 33);
            this.cmbAddOnName.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 91);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(146, 25);
            this.label6.TabIndex = 3;
            this.label6.Text = "AddOn Name:";
            // 
            // cmbAddOnType
            // 
            this.cmbAddOnType.FormattingEnabled = true;
            this.cmbAddOnType.Location = new System.Drawing.Point(172, 31);
            this.cmbAddOnType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbAddOnType.Name = "cmbAddOnType";
            this.cmbAddOnType.Size = new System.Drawing.Size(268, 33);
            this.cmbAddOnType.TabIndex = 2;
            // 
            // dvgSelectedAddOns
            // 
            this.dvgSelectedAddOns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgSelectedAddOns.Location = new System.Drawing.Point(27, 139);
            this.dvgSelectedAddOns.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dvgSelectedAddOns.Name = "dvgSelectedAddOns";
            this.dvgSelectedAddOns.RowHeadersWidth = 51;
            this.dvgSelectedAddOns.RowTemplate.Height = 24;
            this.dvgSelectedAddOns.Size = new System.Drawing.Size(1104, 209);
            this.dvgSelectedAddOns.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 45);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "AddOn Type:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(18, 611);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 25);
            this.label7.TabIndex = 6;
            this.label7.Text = "Note:";
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(87, 611);
            this.txtNote.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(1062, 96);
            this.txtNote.TabIndex = 7;
            // 
            // btnSaveandClose
            // 
            this.btnSaveandClose.Location = new System.Drawing.Point(20, 738);
            this.btnSaveandClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSaveandClose.Name = "btnSaveandClose";
            this.btnSaveandClose.Size = new System.Drawing.Size(206, 36);
            this.btnSaveandClose.TabIndex = 8;
            this.btnSaveandClose.Text = "Save and Close";
            this.btnSaveandClose.UseVisualStyleBackColor = true;
            this.btnSaveandClose.Click += new System.EventHandler(this.btnSaveandClose_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(976, 738);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(206, 36);
            this.btnClose.TabIndex = 9;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmCashier_DetailProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1200, 792);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveandClose);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmCashier_DetailProduct";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCashier_DetailProduct";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAddOnQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgSelectedAddOns)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbSize;
        private System.Windows.Forms.TextBox txtProductQuantity;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbAddOnType;
        private System.Windows.Forms.DataGridView dvgSelectedAddOns;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnSaveandClose;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.NumericUpDown nudAddOnQuantity;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbAddOnName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSaveAddOn;
        private System.Windows.Forms.Button btnEditAddOn;
        private System.Windows.Forms.Button btnDeleteAddOns;
    }
}