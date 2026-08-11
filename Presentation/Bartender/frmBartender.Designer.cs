namespace CoffeeShopManagement.Presentation.Bartender
{
    partial class frmBartender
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.lblInitials = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblShopHeader = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnOpenBartenderOrders = new System.Windows.Forms.Button();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlLogoutArea = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlInfoCard = new System.Windows.Forms.Panel();
            this.lblUsernameIcon = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblFullNameIcon = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblEmailIcon = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhoneIcon = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblActiveIcon = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlAvatar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlLogoutArea.SuspendLayout();
            this.pnlInfoCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.pnlSidebar.Controls.Add(this.pnlInfoCard);
            this.pnlSidebar.Controls.Add(this.pnlAvatar);
            this.pnlSidebar.Controls.Add(this.lblWelcome);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.pnlDivider);
            this.pnlSidebar.Controls.Add(this.lblShopHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(515, 692);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // pnlAvatar
            // 
            this.pnlAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.pnlAvatar.Controls.Add(this.lblInitials);
            this.pnlAvatar.Location = new System.Drawing.Point(206, 22);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(88, 88);
            this.pnlAvatar.TabIndex = 0;
            // 
            // lblInitials
            // 
            this.lblInitials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInitials.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblInitials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblInitials.Location = new System.Drawing.Point(0, 0);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(88, 88);
            this.lblInitials.TabIndex = 0;
            this.lblInitials.Text = "B";
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(122, 110);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(260, 46);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "lblWelcome";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            this.lblRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblRole.Location = new System.Drawing.Point(169, 156);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(160, 42);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "BARISTA";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDivider.Location = new System.Drawing.Point(130, 207);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(240, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblShopHeader
            // 
            this.lblShopHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblShopHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(191)))), ((int)(((byte)(216)))));
            this.lblShopHeader.Location = new System.Drawing.Point(120, 220);
            this.lblShopHeader.Name = "lblShopHeader";
            this.lblShopHeader.Size = new System.Drawing.Size(260, 39);
            this.lblShopHeader.TabIndex = 4;
            this.lblShopHeader.Text = "lblShopHeader";
            this.lblShopHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.pnlMain.Controls.Add(this.btnOpenBartenderOrders);
            this.pnlMain.Controls.Add(this.lblMainTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.pnlLogoutArea);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(515, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(848, 692);
            this.pnlMain.TabIndex = 0;
            // 
            // btnOpenBartenderOrders
            // 
            this.btnOpenBartenderOrders.Location = new System.Drawing.Point(323, 281);
            this.btnOpenBartenderOrders.Name = "btnOpenBartenderOrders";
            this.btnOpenBartenderOrders.Size = new System.Drawing.Size(255, 94);
            this.btnOpenBartenderOrders.TabIndex = 4;
            this.btnOpenBartenderOrders.Text = "Open Barista Module";
            this.btnOpenBartenderOrders.UseVisualStyleBackColor = true;
            this.btnOpenBartenderOrders.Click += new System.EventHandler(this.btnOpenBartenderOrders_Click);
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.lblMainTitle.Location = new System.Drawing.Point(40, 22);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(841, 78);
            this.lblMainTitle.TabIndex = 0;
            this.lblMainTitle.Text = "☕  Barista Dashboard\r\n";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(80)))), ((int)(((byte)(60)))));
            this.lblSubtitle.Location = new System.Drawing.Point(163, 100);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 48);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage orders and serve the best coffee experience.";
            // 
            // pnlLogoutArea
            // 
            this.pnlLogoutArea.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLogoutArea.BackColor = System.Drawing.Color.Transparent;
            this.pnlLogoutArea.Controls.Add(this.btnLogout);
            this.pnlLogoutArea.Location = new System.Drawing.Point(0, 580);
            this.pnlLogoutArea.Name = "pnlLogoutArea";
            this.pnlLogoutArea.Size = new System.Drawing.Size(848, 112);
            this.pnlLogoutArea.TabIndex = 2;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(31)))), ((int)(((byte)(14)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnLogout.FlatAppearance.BorderSize = 2;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(335, 26);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(189, 59);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // pnlInfoCard
            // 
            this.pnlInfoCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlInfoCard.Controls.Add(this.lblUsernameIcon);
            this.pnlInfoCard.Controls.Add(this.lblUsername);
            this.pnlInfoCard.Controls.Add(this.lblFullNameIcon);
            this.pnlInfoCard.Controls.Add(this.lblFullName);
            this.pnlInfoCard.Controls.Add(this.lblEmailIcon);
            this.pnlInfoCard.Controls.Add(this.lblEmail);
            this.pnlInfoCard.Controls.Add(this.lblPhoneIcon);
            this.pnlInfoCard.Controls.Add(this.lblPhone);
            this.pnlInfoCard.Controls.Add(this.lblActiveIcon);
            this.pnlInfoCard.Controls.Add(this.lblIsActive);
            this.pnlInfoCard.Location = new System.Drawing.Point(24, 281);
            this.pnlInfoCard.Name = "pnlInfoCard";
            this.pnlInfoCard.Size = new System.Drawing.Size(475, 321);
            this.pnlInfoCard.TabIndex = 8;
            // 
            // lblUsernameIcon
            // 
            this.lblUsernameIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F);
            this.lblUsernameIcon.Location = new System.Drawing.Point(0, 16);
            this.lblUsernameIcon.Name = "lblUsernameIcon";
            this.lblUsernameIcon.Size = new System.Drawing.Size(56, 46);
            this.lblUsernameIcon.TabIndex = 0;
            this.lblUsernameIcon.Text = "👤";
            // 
            // lblUsername
            // 
            this.lblUsername.ForeColor = System.Drawing.Color.White;
            this.lblUsername.Location = new System.Drawing.Point(67, 21);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(391, 30);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "lblUsername";
            // 
            // lblFullNameIcon
            // 
            this.lblFullNameIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F);
            this.lblFullNameIcon.Location = new System.Drawing.Point(0, 77);
            this.lblFullNameIcon.Name = "lblFullNameIcon";
            this.lblFullNameIcon.Size = new System.Drawing.Size(58, 45);
            this.lblFullNameIcon.TabIndex = 2;
            this.lblFullNameIcon.Text = "📋";
            // 
            // lblFullName
            // 
            this.lblFullName.ForeColor = System.Drawing.Color.White;
            this.lblFullName.Location = new System.Drawing.Point(67, 82);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(391, 30);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "lblFullName";
            // 
            // lblEmailIcon
            // 
            this.lblEmailIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F);
            this.lblEmailIcon.Location = new System.Drawing.Point(0, 140);
            this.lblEmailIcon.Name = "lblEmailIcon";
            this.lblEmailIcon.Size = new System.Drawing.Size(54, 41);
            this.lblEmailIcon.TabIndex = 4;
            this.lblEmailIcon.Text = "✉";
            // 
            // lblEmail
            // 
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(64, 145);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(394, 30);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "lblEmail";
            // 
            // lblPhoneIcon
            // 
            this.lblPhoneIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F);
            this.lblPhoneIcon.Location = new System.Drawing.Point(0, 203);
            this.lblPhoneIcon.Name = "lblPhoneIcon";
            this.lblPhoneIcon.Size = new System.Drawing.Size(55, 39);
            this.lblPhoneIcon.TabIndex = 6;
            this.lblPhoneIcon.Text = "📞";
            // 
            // lblPhone
            // 
            this.lblPhone.ForeColor = System.Drawing.Color.White;
            this.lblPhone.Location = new System.Drawing.Point(64, 208);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(394, 30);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "lblPhone";
            // 
            // lblActiveIcon
            // 
            this.lblActiveIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 11F);
            this.lblActiveIcon.Location = new System.Drawing.Point(0, 263);
            this.lblActiveIcon.Name = "lblActiveIcon";
            this.lblActiveIcon.Size = new System.Drawing.Size(55, 42);
            this.lblActiveIcon.TabIndex = 8;
            this.lblActiveIcon.Text = "✅";
            // 
            // lblIsActive
            // 
            this.lblIsActive.ForeColor = System.Drawing.Color.White;
            this.lblIsActive.Location = new System.Drawing.Point(61, 268);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(397, 30);
            this.lblIsActive.TabIndex = 9;
            this.lblIsActive.Text = "lblIsActive";
            // 
            // frmBartender
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 32F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1363, 692);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmBartender";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop — Bartender";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlAvatar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlLogoutArea.ResumeLayout(false);
            this.pnlInfoCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Label lblInitials;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblShopHeader;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlLogoutArea;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnOpenBartenderOrders;
        private System.Windows.Forms.Panel pnlInfoCard;
        private System.Windows.Forms.Label lblUsernameIcon;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblFullNameIcon;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblEmailIcon;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhoneIcon;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblActiveIcon;
        private System.Windows.Forms.Label lblIsActive;
    }
}



//namespace CoffeeShopManagement.Presentation.Bartender
//{
//    partial class frmBartender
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
//            this.lblIsActive = new System.Windows.Forms.Label();
//            this.lblPhone = new System.Windows.Forms.Label();
//            this.lblEmail = new System.Windows.Forms.Label();
//            this.lblFullName = new System.Windows.Forms.Label();
//            this.lblUsername = new System.Windows.Forms.Label();
//            this.lblRole = new System.Windows.Forms.Label();
//            this.lblShopHeader = new System.Windows.Forms.Label();
//            this.lblWelcome = new System.Windows.Forms.Label();
//            this.btnLogout = new System.Windows.Forms.Button();
//            this.SuspendLayout();
//            // 
//            // lblIsActive
//            // 
//            this.lblIsActive.AutoSize = true;
//            this.lblIsActive.Location = new System.Drawing.Point(120, 493);
//            this.lblIsActive.Name = "lblIsActive";
//            this.lblIsActive.Size = new System.Drawing.Size(109, 25);
//            this.lblIsActive.TabIndex = 20;
//            this.lblIsActive.Text = "lblIsActive";
//            // 
//            // lblPhone
//            // 
//            this.lblPhone.AutoSize = true;
//            this.lblPhone.Location = new System.Drawing.Point(120, 430);
//            this.lblPhone.Name = "lblPhone";
//            this.lblPhone.Size = new System.Drawing.Size(96, 25);
//            this.lblPhone.TabIndex = 19;
//            this.lblPhone.Text = "lblPhone";
//            // 
//            // lblEmail
//            // 
//            this.lblEmail.AutoSize = true;
//            this.lblEmail.Location = new System.Drawing.Point(120, 373);
//            this.lblEmail.Name = "lblEmail";
//            this.lblEmail.Size = new System.Drawing.Size(87, 25);
//            this.lblEmail.TabIndex = 18;
//            this.lblEmail.Text = "lblEmail";
//            // 
//            // lblFullName
//            // 
//            this.lblFullName.AutoSize = true;
//            this.lblFullName.Location = new System.Drawing.Point(120, 315);
//            this.lblFullName.Name = "lblFullName";
//            this.lblFullName.Size = new System.Drawing.Size(125, 25);
//            this.lblFullName.TabIndex = 17;
//            this.lblFullName.Text = "lblFullName";
//            // 
//            // lblUsername
//            // 
//            this.lblUsername.AutoSize = true;
//            this.lblUsername.Location = new System.Drawing.Point(120, 260);
//            this.lblUsername.Name = "lblUsername";
//            this.lblUsername.Size = new System.Drawing.Size(132, 25);
//            this.lblUsername.TabIndex = 16;
//            this.lblUsername.Text = "lblUsername";
//            // 
//            // lblRole
//            // 
//            this.lblRole.AutoSize = true;
//            this.lblRole.Location = new System.Drawing.Point(120, 123);
//            this.lblRole.Name = "lblRole";
//            this.lblRole.Size = new System.Drawing.Size(78, 25);
//            this.lblRole.TabIndex = 15;
//            this.lblRole.Text = "lblRole";
//            // 
//            // lblShopHeader
//            // 
//            this.lblShopHeader.AutoSize = true;
//            this.lblShopHeader.Location = new System.Drawing.Point(120, 172);
//            this.lblShopHeader.Name = "lblShopHeader";
//            this.lblShopHeader.Size = new System.Drawing.Size(154, 25);
//            this.lblShopHeader.TabIndex = 14;
//            this.lblShopHeader.Text = "lblShopHeader";
//            // 
//            // lblWelcome
//            // 
//            this.lblWelcome.AutoSize = true;
//            this.lblWelcome.Location = new System.Drawing.Point(120, 73);
//            this.lblWelcome.Name = "lblWelcome";
//            this.lblWelcome.Size = new System.Drawing.Size(123, 25);
//            this.lblWelcome.TabIndex = 13;
//            this.lblWelcome.Text = "lblWelcome";
//            // 
//            // btnLogout
//            // 
//            this.btnLogout.Location = new System.Drawing.Point(434, 469);
//            this.btnLogout.Name = "btnLogout";
//            this.btnLogout.Size = new System.Drawing.Size(209, 70);
//            this.btnLogout.TabIndex = 12;
//            this.btnLogout.Text = "Logout";
//            this.btnLogout.UseVisualStyleBackColor = true;
//            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
//            // 
//            // frmBartender
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(873, 619);
//            this.Controls.Add(this.lblIsActive);
//            this.Controls.Add(this.lblPhone);
//            this.Controls.Add(this.lblEmail);
//            this.Controls.Add(this.lblFullName);
//            this.Controls.Add(this.lblUsername);
//            this.Controls.Add(this.lblRole);
//            this.Controls.Add(this.lblShopHeader);
//            this.Controls.Add(this.lblWelcome);
//            this.Controls.Add(this.btnLogout);
//            this.Name = "frmBartender";
//            this.Text = "frmBartender";
//            this.Load += new System.EventHandler(this.frmBartender_Load_1);
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private System.Windows.Forms.Label lblIsActive;
//        private System.Windows.Forms.Label lblPhone;
//        private System.Windows.Forms.Label lblEmail;
//        private System.Windows.Forms.Label lblFullName;
//        private System.Windows.Forms.Label lblUsername;
//        private System.Windows.Forms.Label lblRole;
//        private System.Windows.Forms.Label lblShopHeader;
//        private System.Windows.Forms.Label lblWelcome;
//        private System.Windows.Forms.Button btnLogout;
//    }
//}