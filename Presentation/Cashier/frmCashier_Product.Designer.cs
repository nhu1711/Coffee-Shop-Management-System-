namespace CoffeeShopManagement.Presentation.Cashier
{
    partial class frmCashier_Product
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtFindProduct = new System.Windows.Forms.TextBox();
            this.btnDeselect = new System.Windows.Forms.Button();
            this.btnSelectandClose = new System.Windows.Forms.Button();
            this.dgvSelectProduct = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.groupBox1.Controls.Add(this.txtFindProduct);
            this.groupBox1.Controls.Add(this.btnDeselect);
            this.groupBox1.Controls.Add(this.btnSelectandClose);
            this.groupBox1.Controls.Add(this.dgvSelectProduct);
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1162, 688);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Choose a dish";
            // 
            // txtFindProduct
            // 
            this.txtFindProduct.Location = new System.Drawing.Point(770, 20);
            this.txtFindProduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFindProduct.Name = "txtFindProduct";
            this.txtFindProduct.Size = new System.Drawing.Size(382, 31);
            this.txtFindProduct.TabIndex = 3;
            this.txtFindProduct.Text = "What do you want to choose?";
            this.txtFindProduct.TextChanged += new System.EventHandler(this.txtFindProduct_TextChanged);
            // 
            // btnDeselect
            // 
            this.btnDeselect.Location = new System.Drawing.Point(1000, 628);
            this.btnDeselect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDeselect.Name = "btnDeselect";
            this.btnDeselect.Size = new System.Drawing.Size(153, 36);
            this.btnDeselect.TabIndex = 2;
            this.btnDeselect.Text = "Deselect";
            this.btnDeselect.UseVisualStyleBackColor = true;
            this.btnDeselect.Click += new System.EventHandler(this.btnDeselect_Click);
            // 
            // btnSelectandClose
            // 
            this.btnSelectandClose.Location = new System.Drawing.Point(10, 628);
            this.btnSelectandClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSelectandClose.Name = "btnSelectandClose";
            this.btnSelectandClose.Size = new System.Drawing.Size(210, 36);
            this.btnSelectandClose.TabIndex = 1;
            this.btnSelectandClose.Text = "Select and close";
            this.btnSelectandClose.UseVisualStyleBackColor = true;
            this.btnSelectandClose.Click += new System.EventHandler(this.btnSelectandClose_Click);
            // 
            // dgvSelectProduct
            // 
            this.dgvSelectProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSelectProduct.Location = new System.Drawing.Point(10, 64);
            this.dgvSelectProduct.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvSelectProduct.Name = "dgvSelectProduct";
            this.dgvSelectProduct.RowHeadersWidth = 51;
            this.dgvSelectProduct.RowTemplate.Height = 24;
            this.dgvSelectProduct.Size = new System.Drawing.Size(1143, 544);
            this.dgvSelectProduct.TabIndex = 0;
            // 
            // frmCashier_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmCashier_Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCashier_Product";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSelectProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvSelectProduct;
        private System.Windows.Forms.TextBox txtFindProduct;
        private System.Windows.Forms.Button btnDeselect;
        private System.Windows.Forms.Button btnSelectandClose;
    }
}