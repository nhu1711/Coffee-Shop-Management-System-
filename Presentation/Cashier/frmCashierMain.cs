using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeShopManagement.Patterns.Singleton;
using CoffeeShopManagement.Presentation.Auth;
using CoffeeShopManagement.Presentation.Bartender;

namespace CoffeeShopManagement.Presentation.Cashier
{
    public partial class frmCashierMain : Form
    {
        private frmCashier _cashierForm;
        private frmBartenderOrders _bartenderDemoForm;

        public frmCashierMain()
        {
            InitializeComponent();

            LoadSessionData();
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

            string fullName = CurrentUserSession.Instance.FullName ?? "C";
            fullName = fullName.Trim();

            if (string.IsNullOrEmpty(fullName))
            {
                lblInitials.Text = "C";
            }
            else
            {
                string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                    lblInitials.Text = (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
                else
                    lblInitials.Text = fullName.Substring(0, Math.Min(2, fullName.Length)).ToUpper();
            }

            lblIsActive.ForeColor = CurrentUserSession.Instance.IsActive
                ? Color.FromArgb(100, 220, 130)
                : Color.FromArgb(220, 100, 100);
        }

        private void ApplySafeStyling()
        {
            MakeCircle(pnlAvatar);
            pnlAvatar.Resize += (s, e) => MakeCircle(pnlAvatar);

            lblRole.BackColor = Color.FromArgb(216, 191, 216);
            lblRole.ForeColor = Color.FromArgb(59, 31, 14);

            pnlInfoCard.BackColor = Color.FromArgb(82, 255, 255, 255);

            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(107, 58, 42);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(59, 31, 14);
        }

        private void MakeCircle(Control control)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, control.Width, control.Height);
            control.Region = new Region(path);
        }

        private void OpenCashierForm()
        {
            try
            {
                if (_cashierForm == null || _cashierForm.IsDisposed)
                {
                    _cashierForm = new frmCashier();
                    _cashierForm.StartPosition = FormStartPosition.Manual;
                    _cashierForm.Location = new Point(50, 50);
                    _cashierForm.Show();
                }
                else
                {
                    _cashierForm.WindowState = FormWindowState.Normal;
                    _cashierForm.BringToFront();
                    _cashierForm.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open Cashier form:\n" + ex.Message);
            }
        }

        private void OpenBartenderDemoForm()
        {
            try
            {
                if (_bartenderDemoForm == null || _bartenderDemoForm.IsDisposed)
                {
                    _bartenderDemoForm = new frmBartenderOrders();
                    _bartenderDemoForm.StartPosition = FormStartPosition.Manual;
                    _bartenderDemoForm.Location = new Point(900, 50);
                    _bartenderDemoForm.Show();
                }
                else
                {
                    _bartenderDemoForm.WindowState = FormWindowState.Normal;
                    _bartenderDemoForm.BringToFront();
                    _bartenderDemoForm.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open Bartender demo form:\n" + ex.Message);
            }
        }

        private void btnOpenCashierModule_Click(object sender, EventArgs e)
        {
            OpenCashierForm();
        }



        private void btnOpenObserverTest_Click(object sender, EventArgs e)
        {
            OpenCashierForm();
            OpenBartenderDemoForm();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUserSession.Instance.Clear();
            new frmLogin().Show();
            this.Close();
        }

        private void btnOpenBaristaDemo_Click_1(object sender, EventArgs e)
        {
            OpenBartenderDemoForm();

        }
    }
}