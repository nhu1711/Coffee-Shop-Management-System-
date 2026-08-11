// ============================================================
//  frmLogin.Designer.cs  —  Split layout Login Form
//  Left: Branding panel | Right: Login form + Role selector
// ============================================================
namespace CoffeeShopManagement.Presentation.Auth
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlDecoBar = new System.Windows.Forms.Panel();
            this.pnlLogoCircle = new System.Windows.Forms.Panel();
            this.lblLogoIcon = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblBrandTagline = new System.Windows.Forms.Label();
            this.lblBrandDesc = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblSignInTitle = new System.Windows.Forms.Label();
            this.lblSignInSub = new System.Windows.Forms.Label();
            this.lblUsernameLbl = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPasswordLbl = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRoleLbl = new System.Windows.Forms.Label();
            this.pnlRoleCard = new System.Windows.Forms.Panel();
            this.rbManager = new System.Windows.Forms.RadioButton();
            this.rbCashier = new System.Windows.Forms.RadioButton();
            this.rbBartender = new System.Windows.Forms.RadioButton();
            this.rbWarehouseStaff = new System.Windows.Forms.RadioButton();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblErrorMsg = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlLogoCircle.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlRoleCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.pnlLeft.Controls.Add(this.pnlDecoBar);
            this.pnlLeft.Controls.Add(this.pnlLogoCircle);
            this.pnlLeft.Controls.Add(this.lblBrandName);
            this.pnlLeft.Controls.Add(this.lblBrandTagline);
            this.pnlLeft.Controls.Add(this.lblBrandDesc);
            this.pnlLeft.Location = new System.Drawing.Point(0, -20);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(420, 630);
            this.pnlLeft.TabIndex = 0;
            // 
            // pnlDecoBar
            // 
            this.pnlDecoBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.pnlDecoBar.Location = new System.Drawing.Point(0, 0);
            this.pnlDecoBar.Name = "pnlDecoBar";
            this.pnlDecoBar.Size = new System.Drawing.Size(420, 6);
            this.pnlDecoBar.TabIndex = 0;
            // 
            // pnlLogoCircle
            // 
            this.pnlLogoCircle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.pnlLogoCircle.Controls.Add(this.lblLogoIcon);
            this.pnlLogoCircle.Location = new System.Drawing.Point(156, 88);
            this.pnlLogoCircle.Name = "pnlLogoCircle";
            this.pnlLogoCircle.Size = new System.Drawing.Size(110, 119);
            this.pnlLogoCircle.TabIndex = 1;
            // 
            // lblLogoIcon
            // 
            this.lblLogoIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 36F);
            this.lblLogoIcon.Location = new System.Drawing.Point(12, -7);
            this.lblLogoIcon.Name = "lblLogoIcon";
            this.lblLogoIcon.Size = new System.Drawing.Size(98, 137);
            this.lblLogoIcon.TabIndex = 0;
            this.lblLogoIcon.Text = "☕";
            this.lblLogoIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandName
            // 
            this.lblBrandName.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(20, 210);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(380, 72);
            this.lblBrandName.TabIndex = 2;
            this.lblBrandName.Text = "Coffee Shop";
            this.lblBrandName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandTagline
            // 
            this.lblBrandTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandTagline.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblBrandTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.lblBrandTagline.Location = new System.Drawing.Point(20, 286);
            this.lblBrandTagline.Name = "lblBrandTagline";
            this.lblBrandTagline.Size = new System.Drawing.Size(380, 58);
            this.lblBrandTagline.TabIndex = 3;
            this.lblBrandTagline.Text = "Management System";
            this.lblBrandTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandDesc
            // 
            this.lblBrandDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrandDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblBrandDesc.Location = new System.Drawing.Point(39, 362);
            this.lblBrandDesc.Name = "lblBrandDesc";
            this.lblBrandDesc.Size = new System.Drawing.Size(340, 90);
            this.lblBrandDesc.TabIndex = 4;
            this.lblBrandDesc.Text = "Streamline your coffee shop operations.\r\nManage staff, orders, inventory and more" +
    "\r\nfrom one elegant platform.";
            this.lblBrandDesc.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.pnlRight.Controls.Add(this.lblSignInTitle);
            this.pnlRight.Controls.Add(this.lblSignInSub);
            this.pnlRight.Controls.Add(this.lblUsernameLbl);
            this.pnlRight.Controls.Add(this.txtUsername);
            this.pnlRight.Controls.Add(this.lblPasswordLbl);
            this.pnlRight.Controls.Add(this.txtPassword);
            this.pnlRight.Controls.Add(this.lblRoleLbl);
            this.pnlRight.Controls.Add(this.pnlRoleCard);
            this.pnlRight.Controls.Add(this.chkShowPassword);
            this.pnlRight.Controls.Add(this.lblErrorMsg);
            this.pnlRight.Controls.Add(this.btnLogin);
            this.pnlRight.Controls.Add(this.lblFooter);
            this.pnlRight.Location = new System.Drawing.Point(420, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(50, 0, 50, 0);
            this.pnlRight.Size = new System.Drawing.Size(451, 610);
            this.pnlRight.TabIndex = 1;
            // 
            // lblSignInTitle
            // 
            this.lblSignInTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSignInTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblSignInTitle.Location = new System.Drawing.Point(43, 9);
            this.lblSignInTitle.Name = "lblSignInTitle";
            this.lblSignInTitle.Size = new System.Drawing.Size(380, 75);
            this.lblSignInTitle.TabIndex = 0;
            this.lblSignInTitle.Text = "Welcome Back";
            // 
            // lblSignInSub
            // 
            this.lblSignInSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSignInSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(90)))), ((int)(((byte)(60)))));
            this.lblSignInSub.Location = new System.Drawing.Point(50, 90);
            this.lblSignInSub.Name = "lblSignInSub";
            this.lblSignInSub.Size = new System.Drawing.Size(380, 40);
            this.lblSignInSub.TabIndex = 1;
            this.lblSignInSub.Text = "Sign in to your account to continue";
            // 
            // lblUsernameLbl
            // 
            this.lblUsernameLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsernameLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblUsernameLbl.Location = new System.Drawing.Point(50, 141);
            this.lblUsernameLbl.Name = "lblUsernameLbl";
            this.lblUsernameLbl.Size = new System.Drawing.Size(380, 39);
            this.lblUsernameLbl.TabIndex = 2;
            this.lblUsernameLbl.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(30)))), ((int)(((byte)(15)))));
            this.txtUsername.Location = new System.Drawing.Point(51, 183);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(380, 45);
            this.txtUsername.TabIndex = 0;
            // 
            // lblPasswordLbl
            // 
            this.lblPasswordLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasswordLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblPasswordLbl.Location = new System.Drawing.Point(50, 231);
            this.lblPasswordLbl.Name = "lblPasswordLbl";
            this.lblPasswordLbl.Size = new System.Drawing.Size(154, 34);
            this.lblPasswordLbl.TabIndex = 3;
            this.lblPasswordLbl.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(30)))), ((int)(((byte)(15)))));
            this.txtPassword.Location = new System.Drawing.Point(51, 268);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(380, 45);
            this.txtPassword.TabIndex = 1;
            // 
            // lblRoleLbl
            // 
            this.lblRoleLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoleLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblRoleLbl.Location = new System.Drawing.Point(49, 316);
            this.lblRoleLbl.Name = "lblRoleLbl";
            this.lblRoleLbl.Size = new System.Drawing.Size(169, 43);
            this.lblRoleLbl.TabIndex = 4;
            this.lblRoleLbl.Text = "Select Role";
            // 
            // pnlRoleCard
            // 
            this.pnlRoleCard.BackColor = System.Drawing.Color.White;
            this.pnlRoleCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRoleCard.Controls.Add(this.rbManager);
            this.pnlRoleCard.Controls.Add(this.rbCashier);
            this.pnlRoleCard.Controls.Add(this.rbBartender);
            this.pnlRoleCard.Controls.Add(this.rbWarehouseStaff);
            this.pnlRoleCard.Location = new System.Drawing.Point(50, 362);
            this.pnlRoleCard.Name = "pnlRoleCard";
            this.pnlRoleCard.Size = new System.Drawing.Size(380, 102);
            this.pnlRoleCard.TabIndex = 5;
            // 
            // rbManager
            // 
            this.rbManager.AutoSize = true;
            this.rbManager.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbManager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.rbManager.Location = new System.Drawing.Point(16, 12);
            this.rbManager.Name = "rbManager";
            this.rbManager.Size = new System.Drawing.Size(137, 35);
            this.rbManager.TabIndex = 0;
            this.rbManager.TabStop = true;
            this.rbManager.Text = "Manager";
            this.rbManager.UseVisualStyleBackColor = true;
            // 
            // rbCashier
            // 
            this.rbCashier.AutoSize = true;
            this.rbCashier.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbCashier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.rbCashier.Location = new System.Drawing.Point(231, 12);
            this.rbCashier.Name = "rbCashier";
            this.rbCashier.Size = new System.Drawing.Size(120, 35);
            this.rbCashier.TabIndex = 1;
            this.rbCashier.TabStop = true;
            this.rbCashier.Text = "Cashier";
            this.rbCashier.UseVisualStyleBackColor = true;
            // 
            // rbBartender
            // 
            this.rbBartender.AutoSize = true;
            this.rbBartender.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbBartender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.rbBartender.Location = new System.Drawing.Point(231, 58);
            this.rbBartender.Name = "rbBartender";
            this.rbBartender.Size = new System.Drawing.Size(114, 35);
            this.rbBartender.TabIndex = 2;
            this.rbBartender.TabStop = true;
            this.rbBartender.Text = "Barista";
            this.rbBartender.UseVisualStyleBackColor = true;
            // 
            // rbWarehouseStaff
            // 
            this.rbWarehouseStaff.AutoSize = true;
            this.rbWarehouseStaff.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbWarehouseStaff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.rbWarehouseStaff.Location = new System.Drawing.Point(16, 58);
            this.rbWarehouseStaff.Name = "rbWarehouseStaff";
            this.rbWarehouseStaff.Size = new System.Drawing.Size(209, 35);
            this.rbWarehouseStaff.TabIndex = 3;
            this.rbWarehouseStaff.TabStop = true;
            this.rbWarehouseStaff.Text = "Warehouse Staff";
            this.rbWarehouseStaff.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.BackColor = System.Drawing.Color.Transparent;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(70)))), ((int)(((byte)(40)))));
            this.chkShowPassword.Location = new System.Drawing.Point(319, 316);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(112, 30);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UseVisualStyleBackColor = false;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // lblErrorMsg
            // 
            this.lblErrorMsg.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblErrorMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblErrorMsg.Location = new System.Drawing.Point(50, 444);
            this.lblErrorMsg.Name = "lblErrorMsg";
            this.lblErrorMsg.Size = new System.Drawing.Size(380, 34);
            this.lblErrorMsg.TabIndex = 6;
            this.lblErrorMsg.Text = " ";
            this.lblErrorMsg.Visible = false;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(51, 496);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(380, 48);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(120)))), ((int)(((byte)(90)))));
            this.lblFooter.Location = new System.Drawing.Point(51, 562);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(380, 25);
            this.lblFooter.TabIndex = 7;
            this.lblFooter.Text = "© Coffee Shop Management System";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(870, 610);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop Management - Login (GROUP 03)";
            this.pnlLeft.ResumeLayout(false);
            this.pnlLogoCircle.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlRoleCard.ResumeLayout(false);
            this.pnlRoleCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlLogoCircle;
        private System.Windows.Forms.Panel pnlDecoBar;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlRoleCard;

        private System.Windows.Forms.Label lblLogoIcon;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandTagline;
        private System.Windows.Forms.Label lblBrandDesc;
        private System.Windows.Forms.Label lblSignInTitle;
        private System.Windows.Forms.Label lblSignInSub;
        private System.Windows.Forms.Label lblUsernameLbl;
        private System.Windows.Forms.Label lblPasswordLbl;
        private System.Windows.Forms.Label lblRoleLbl;
        private System.Windows.Forms.Label lblErrorMsg;
        private System.Windows.Forms.Label lblFooter;

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;

        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;

        private System.Windows.Forms.RadioButton rbManager;
        private System.Windows.Forms.RadioButton rbCashier;
        private System.Windows.Forms.RadioButton rbBartender;
        private System.Windows.Forms.RadioButton rbWarehouseStaff;
    }
}


//namespace CoffeeShopManagement.Presentation.Auth
//{
//    partial class frmLogin
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.label1 = new System.Windows.Forms.Label();
//            this.label2 = new System.Windows.Forms.Label();
//            this.label3 = new System.Windows.Forms.Label();
//            this.txtUsername = new System.Windows.Forms.TextBox();
//            this.txtPassword = new System.Windows.Forms.TextBox();
//            this.chkShowPassword = new System.Windows.Forms.CheckBox();
//            this.btnLogin = new System.Windows.Forms.Button();
//            this.rbManager = new System.Windows.Forms.RadioButton();
//            this.rbCashier = new System.Windows.Forms.RadioButton();
//            this.rbBartender = new System.Windows.Forms.RadioButton();
//            this.rbWarehouseStaff = new System.Windows.Forms.RadioButton();
//            this.SuspendLayout();
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label1.Location = new System.Drawing.Point(293, 154);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(182, 37);
//            this.label1.TabIndex = 0;
//            this.label1.Text = "Username:";
//            // 
//            // label2
//            // 
//            this.label2.AutoSize = true;
//            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label2.Location = new System.Drawing.Point(299, 230);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(176, 37);
//            this.label2.TabIndex = 1;
//            this.label2.Text = "Password:";
//            // 
//            // label3
//            // 
//            this.label3.AutoSize = true;
//            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label3.Location = new System.Drawing.Point(295, 574);
//            this.label3.Name = "label3";
//            this.label3.Size = new System.Drawing.Size(632, 29);
//            this.label3.TabIndex = 2;
//            this.label3.Text = "Forget your password? Please contact to the adminstrator.\r\n";
//            // 
//            // txtUsername
//            // 
//            this.txtUsername.Location = new System.Drawing.Point(518, 160);
//            this.txtUsername.Name = "txtUsername";
//            this.txtUsername.Size = new System.Drawing.Size(381, 31);
//            this.txtUsername.TabIndex = 3;
//            // 
//            // txtPassword
//            // 
//            this.txtPassword.Location = new System.Drawing.Point(518, 236);
//            this.txtPassword.Name = "txtPassword";
//            this.txtPassword.Size = new System.Drawing.Size(381, 31);
//            this.txtPassword.TabIndex = 4;
//            // 
//            // chkShowPassword
//            // 
//            this.chkShowPassword.AutoSize = true;
//            this.chkShowPassword.Location = new System.Drawing.Point(924, 238);
//            this.chkShowPassword.Name = "chkShowPassword";
//            this.chkShowPassword.Size = new System.Drawing.Size(197, 29);
//            this.chkShowPassword.TabIndex = 5;
//            this.chkShowPassword.Text = "Show Password";
//            this.chkShowPassword.UseVisualStyleBackColor = true;
//            // 
//            // btnLogin
//            // 
//            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.btnLogin.Location = new System.Drawing.Point(587, 434);
//            this.btnLogin.Name = "btnLogin";
//            this.btnLogin.Size = new System.Drawing.Size(208, 69);
//            this.btnLogin.TabIndex = 6;
//            this.btnLogin.Text = "Login";
//            this.btnLogin.UseVisualStyleBackColor = true;
//            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
//            // 
//            // rbManager
//            // 
//            this.rbManager.AutoSize = true;
//            this.rbManager.Location = new System.Drawing.Point(381, 365);
//            this.rbManager.Name = "rbManager";
//            this.rbManager.Size = new System.Drawing.Size(128, 29);
//            this.rbManager.TabIndex = 7;
//            this.rbManager.TabStop = true;
//            this.rbManager.Text = "Manager";
//            this.rbManager.UseVisualStyleBackColor = true;
//            // 
//            // rbCashier
//            // 
//            this.rbCashier.AutoSize = true;
//            this.rbCashier.Location = new System.Drawing.Point(587, 365);
//            this.rbCashier.Name = "rbCashier";
//            this.rbCashier.Size = new System.Drawing.Size(117, 29);
//            this.rbCashier.TabIndex = 8;
//            this.rbCashier.TabStop = true;
//            this.rbCashier.Text = "Cashier";
//            this.rbCashier.UseVisualStyleBackColor = true;
//            // 
//            // rbBartender
//            // 
//            this.rbBartender.AutoSize = true;
//            this.rbBartender.Location = new System.Drawing.Point(762, 365);
//            this.rbBartender.Name = "rbBartender";
//            this.rbBartender.Size = new System.Drawing.Size(137, 29);
//            this.rbBartender.TabIndex = 9;
//            this.rbBartender.TabStop = true;
//            this.rbBartender.Text = "Bartender";
//            this.rbBartender.UseVisualStyleBackColor = true;
//            // 
//            // rbWarehouseStaff
//            // 
//            this.rbWarehouseStaff.AutoSize = true;
//            this.rbWarehouseStaff.Location = new System.Drawing.Point(942, 365);
//            this.rbWarehouseStaff.Name = "rbWarehouseStaff";
//            this.rbWarehouseStaff.Size = new System.Drawing.Size(197, 29);
//            this.rbWarehouseStaff.TabIndex = 10;
//            this.rbWarehouseStaff.TabStop = true;
//            this.rbWarehouseStaff.Text = "WarehouseStaff";
//            this.rbWarehouseStaff.UseVisualStyleBackColor = true;
//            // 
//            // frmLogin
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(1218, 683);
//            this.Controls.Add(this.rbWarehouseStaff);
//            this.Controls.Add(this.rbBartender);
//            this.Controls.Add(this.rbCashier);
//            this.Controls.Add(this.rbManager);
//            this.Controls.Add(this.btnLogin);
//            this.Controls.Add(this.chkShowPassword);
//            this.Controls.Add(this.txtPassword);
//            this.Controls.Add(this.txtUsername);
//            this.Controls.Add(this.label3);
//            this.Controls.Add(this.label2);
//            this.Controls.Add(this.label1);
//            this.Name = "frmLogin";
//            this.Text = "frmLogin";
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.Label label2;
//        private System.Windows.Forms.Label label3;
//        private System.Windows.Forms.TextBox txtUsername;
//        private System.Windows.Forms.TextBox txtPassword;
//        private System.Windows.Forms.CheckBox chkShowPassword;
//        private System.Windows.Forms.Button btnLogin;
//        private System.Windows.Forms.RadioButton rbManager;
//        private System.Windows.Forms.RadioButton rbCashier;
//        private System.Windows.Forms.RadioButton rbBartender;
//        private System.Windows.Forms.RadioButton rbWarehouseStaff;
//    }
//}