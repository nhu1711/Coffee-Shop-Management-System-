using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeShopManagement.Patterns.Singleton;
using CoffeeShopManagement.Presentation.Auth;

namespace CoffeeShopManagement.Presentation.Bartender
{
    public partial class frmBartender : Form
    {
        public frmBartender()
        {
            InitializeComponent();

            // Không phụ thuộc vào Form_Load nữa
            LoadSessionData();

            // Nối lại event chắc chắn
            btnLogout.Click += btnLogout_Click_1;

            // Giữ style đơn giản, ổn định
            ApplySafeStyling();
        }

        private void LoadSessionData()
        {
            lblWelcome.Text = $"Welcome, {CurrentUserSession.Instance.FullName}";
            lblRole.Text = CurrentUserSession.Instance.RoleName.ToUpper();
            lblShopHeader.Text = SystemConfigManager.Instance.GetHeader();

            lblUsername.Text = $"Username: {CurrentUserSession.Instance.Username}";
            lblFullName.Text = $"Full Name: {CurrentUserSession.Instance.FullName}";
            lblEmail.Text = $"Email: {CurrentUserSession.Instance.Email}";
            lblPhone.Text = $"Phone: {CurrentUserSession.Instance.Phone}";
            lblIsActive.Text = $"Status: {(CurrentUserSession.Instance.IsActive ? "Active" : "Inactive")}";

            // Initials
            string fullName = CurrentUserSession.Instance.FullName ?? "B";
            fullName = fullName.Trim();

            if (string.IsNullOrEmpty(fullName))
            {
                lblInitials.Text = "B";
            }
            else
            {
                string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 2)
                {
                    lblInitials.Text = (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
                }
                else
                {
                    lblInitials.Text = fullName.Substring(0, Math.Min(2, fullName.Length)).ToUpper();
                }
            }

            lblIsActive.ForeColor = CurrentUserSession.Instance.IsActive
                ? Color.FromArgb(100, 220, 130)
                : Color.FromArgb(220, 100, 100);
        }

        private void ApplySafeStyling()
        {
            // Sidebar avatar tròn, nhưng làm kiểu an toàn
            MakeCircle(pnlAvatar);
            pnlAvatar.Resize += (s, e) => MakeCircle(pnlAvatar);

            // Role badge nhẹ nhàng
            lblRole.BackColor = Color.FromArgb(216, 191, 216);
            lblRole.ForeColor = Color.FromArgb(59, 31, 14);

            // Info card
            pnlInfoCard.BackColor = Color.FromArgb(82, 255, 255, 255);

            // Button hover
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(107, 58, 42);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(59, 31, 14);
        }

        private void MakeCircle(Control control)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, control.Width, control.Height);
            control.Region = new Region(path);
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            CurrentUserSession.Instance.Clear();
            new frmLogin().Show();
            this.Close();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOpenBartenderOrders_Click(object sender, EventArgs e)
        {
            frmBartenderOrders frm = new frmBartenderOrders();
            frm.ShowDialog();
        }
    }
}