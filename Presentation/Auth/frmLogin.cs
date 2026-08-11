using System;
using System.Windows.Forms;
using CoffeeShopManagement.BS.Auth;
using CoffeeShopManagement.Patterns.Singleton;
using CoffeeShopManagement.Presentation.Manager;
using CoffeeShopManagement.Presentation.Cashier;
using CoffeeShopManagement.Presentation.Bartender;
using CoffeeShopManagement.Presentation.Warehouse;
// using CoffeeShopManagement.Presentation.Warehouse;

namespace CoffeeShopManagement.Presentation.Auth
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.PasswordChar = '●';

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            lblErrorMsg.Visible = false;
            lblErrorMsg.Text = "";
        }

        private string GetSelectedRole()
        {
            if (rbManager.Checked) return "Manager";
            if (rbCashier.Checked) return "Cashier";
            if (rbBartender.Checked) return "Bartender";
            if (rbWarehouseStaff.Checked) return "WarehouseStaff";

            return string.Empty;
        }



        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '●';
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string roleName = GetSelectedRole();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            if (string.IsNullOrEmpty(roleName))
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            BSLogin loginBS = new BSLogin();
            var user = loginBS.Login(username, password, roleName);

            if (user == null)
            {
                MessageBox.Show("Invalid login information or incorrect role.");
                return;
            }

            CurrentUserSession.Instance.UserId = user.UserId;
            CurrentUserSession.Instance.Username = user.Username;
            CurrentUserSession.Instance.FullName = user.FullName;
            CurrentUserSession.Instance.RoleName = user.RoleName;
            CurrentUserSession.Instance.Email = user.Email;
            CurrentUserSession.Instance.Phone = user.Phone;
            CurrentUserSession.Instance.IsActive = user.IsActive;

            if (user.RoleName == "Manager")
            {
                new frmManager().Show();
            }
            else if (user.RoleName == "Cashier")
            {
                new frmCashierMain().Show();
            }
            else if (user.RoleName == "Bartender")
            {
                new frmBartender().Show();
            }
            else if (user.RoleName == "WarehouseStaff")
            {
                new frmWarehouseStaff().Show();
            }
            else
            {
                MessageBox.Show("Unsupported role.");
                return;
            }

            this.Hide();

        }
    }
}