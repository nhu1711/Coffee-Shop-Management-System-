using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CoffeeShopManagement.BS.Order;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Singleton;
using CoffeeShopManagement.Presentation.Payment;
using CoffeeShopManagement.Patterns.Observer;

namespace CoffeeShopManagement.Presentation.Cashier
{
    public partial class frmCashier : Form
    {
        private BSOrder _bsOrder;
        private DataTable _cartTable;
        private decimal _subtotal = 0;

        private OrderService _orderService;
        private CashierObserver _observer;

        public frmCashier()
        {
            InitializeComponent();

            _bsOrder = new BSOrder();

            _orderService = OrderService.Instance;
            _observer = new CashierObserver(this, OnOrderStatusChanged);
            _orderService.Attach(_observer);

            InitializeForm();
            LoadCategories();
            LoadCartDataGridView();
            SetInitialState();
        }

        private void InitializeForm()
        {
            txtCashierName.Text = string.IsNullOrWhiteSpace(CurrentUserSession.Instance.FullName)
                ? "Cashier User"
                : CurrentUserSession.Instance.FullName;

            txtDateandTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            txtCashierName.ReadOnly = true;
            txtDateandTime.ReadOnly = true;
            txtSubTotal.ReadOnly = true;
        }

        private void SetInitialState()
        {
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            cmbCategory.Enabled = true;
        }

        private void LoadCategories()
        {
            DataTable categories = _bsOrder.GetCategories();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.SelectedIndex = -1;
        }

        private void LoadCartDataGridView()
        {
            _cartTable = new DataTable();

            _cartTable.Columns.Add("ProductID", typeof(int));
            _cartTable.Columns.Add("ProductName", typeof(string));
            _cartTable.Columns.Add("Quantity", typeof(int));
            _cartTable.Columns.Add("SizeId", typeof(int));
            _cartTable.Columns.Add("Size", typeof(string));
            _cartTable.Columns.Add("AddOns", typeof(string));
            _cartTable.Columns.Add("AddOnsDetail", typeof(object));
            _cartTable.Columns.Add("UnitPrice", typeof(decimal));
            _cartTable.Columns.Add("TotalPrice", typeof(decimal));
            _cartTable.Columns.Add("Note", typeof(string));

            dgvProducts.DataSource = _cartTable;

            dgvProducts.Columns["ProductID"].Visible = false;
            dgvProducts.Columns["SizeId"].Visible = false;
            dgvProducts.Columns["AddOnsDetail"].Visible = false;

            dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
            dgvProducts.Columns["Quantity"].HeaderText = "Qty";
            dgvProducts.Columns["Size"].HeaderText = "Size";
            dgvProducts.Columns["AddOns"].HeaderText = "AddOns";
            dgvProducts.Columns["UnitPrice"].HeaderText = "Unit Price";
            dgvProducts.Columns["TotalPrice"].HeaderText = "Total Price";
            dgvProducts.Columns["Note"].HeaderText = "Note";

            dgvProducts.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            dgvProducts.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = (int)cmbCategory.SelectedValue;

            frmCashier_Product frmProduct = new frmCashier_Product(categoryId);
            frmProduct.ProductsSelected += FrmProduct_ProductsSelected;
            frmProduct.ShowDialog();
        }

        private void FrmProduct_ProductsSelected(object sender, List<DataRow> selectedProducts)
        {
            foreach (DataRow product in selectedProducts)
            {
                frmCashier_DetailProduct frmDetail = new frmCashier_DetailProduct(product, _bsOrder);

                if (frmDetail.ShowDialog() == DialogResult.OK)
                {
                    CartItem newItem = frmDetail.GetCartItem();
                    AddToCart(newItem);
                }
            }

            UpdateTotal();
        }

        private void AddToCart(CartItem item)
        {
            DataRow newRow = _cartTable.NewRow();

            newRow["ProductID"] = item.ProductId;
            newRow["ProductName"] = item.ProductName;
            newRow["Quantity"] = item.Quantity;
            newRow["SizeId"] = (object)item.SizeId ?? DBNull.Value;
            newRow["Size"] = string.IsNullOrEmpty(item.SizeName) ? "Default" : item.SizeName;
            newRow["AddOns"] = item.DisplayAddOns;
            newRow["AddOnsDetail"] = item.AddOns;
            newRow["UnitPrice"] = item.UnitPrice;
            newRow["TotalPrice"] = item.TotalPrice;
            newRow["Note"] = item.Note ?? "";

            _cartTable.Rows.Add(newRow);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
                return;

            DataRow selectedRow = ((DataRowView)dgvProducts.CurrentRow.DataBoundItem).Row;

            CartItem item = new CartItem
            {
                ProductId = (int)selectedRow["ProductID"],
                ProductName = selectedRow["ProductName"].ToString(),
                Quantity = (int)selectedRow["Quantity"],
                SizeId = selectedRow["SizeId"] == DBNull.Value ? (int?)null : Convert.ToInt32(selectedRow["SizeId"]),
                SizeName = selectedRow["Size"].ToString(),
                AddOns = (List<AddOnSelection>)selectedRow["AddOnsDetail"],
                Note = selectedRow["Note"]?.ToString(),
                UnitPrice = Convert.ToDecimal(selectedRow["UnitPrice"])
            };

            frmCashier_DetailProduct frmDetail = new frmCashier_DetailProduct(item, _bsOrder);

            if (frmDetail.ShowDialog() == DialogResult.OK)
            {
                CartItem updatedItem = frmDetail.GetCartItem();

                selectedRow["Quantity"] = updatedItem.Quantity;
                selectedRow["SizeId"] = (object)updatedItem.SizeId ?? DBNull.Value;
                selectedRow["Size"] = string.IsNullOrEmpty(updatedItem.SizeName) ? "Default" : updatedItem.SizeName;
                selectedRow["AddOns"] = updatedItem.DisplayAddOns;
                selectedRow["AddOnsDetail"] = updatedItem.AddOns;
                selectedRow["UnitPrice"] = updatedItem.UnitPrice;
                selectedRow["TotalPrice"] = updatedItem.TotalPrice;
                selectedRow["Note"] = updatedItem.Note ?? "";

                UpdateTotal();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
                return;

            if (MessageBox.Show("Delete this item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cartTable.Rows.RemoveAt(dgvProducts.CurrentRow.Index);
                UpdateTotal();

                if (_cartTable.Rows.Count == 0)
                {
                    btnUpdate.Enabled = false;
                    btnDelete.Enabled = false;
                }
            }
        }

        private void UpdateTotal()
        {
            _subtotal = 0;

            foreach (DataRow row in _cartTable.Rows)
                _subtotal += Convert.ToDecimal(row["TotalPrice"]);

            txtSubTotal.Text = $"{_subtotal:N0} VND";
        }

        private List<CartItem> GetCartItems()
        {
            var items = new List<CartItem>();

            foreach (DataRow row in _cartTable.Rows)
            {
                items.Add(new CartItem
                {
                    ProductId = (int)row["ProductID"],
                    ProductName = row["ProductName"].ToString(),
                    Quantity = (int)row["Quantity"],
                    SizeId = row["SizeId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["SizeId"]),
                    SizeName = row["Size"].ToString(),
                    AddOns = (List<AddOnSelection>)row["AddOnsDetail"],
                    Note = row["Note"]?.ToString(),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"])
                });
            }

            return items;
        }

        private void btnPaymentRequest_Click(object sender, EventArgs e)
        {
            List<CartItem> cartItems = GetCartItems();

            if (cartItems == null || cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string error = "";
            int cashierId = CurrentUserSession.Instance.UserId;

            if (cashierId <= 0)
            {
                MessageBox.Show("Invalid cashier session!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int orderId = _bsOrder.SaveOrder(cashierId, _subtotal, cartItems, ref error);

            if (orderId <= 0)
            {
                MessageBox.Show(
                    string.IsNullOrEmpty(error) ? "Cannot save order." : error,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            List<OrderItemViewModel> paymentItems = new List<OrderItemViewModel>();

            foreach (var item in cartItems)
            {
                paymentItems.Add(new OrderItemViewModel
                {
                    Description = item.ProductName
                                  + (string.IsNullOrEmpty(item.SizeName) ? "" : $" ({item.SizeName})")
                                  + (string.IsNullOrEmpty(item.DisplayAddOns) ? "" : $" + {item.DisplayAddOns}"),
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice
                });
            }

            frmPayment f = new frmPayment(paymentItems);
            f.ShowDialog();

            // Sau khi thanh toán xong thì xóa cart trên form cashier
            _cartTable.Clear();
            UpdateTotal();
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_cartTable.Rows.Count > 0)
            {
                if (MessageBox.Show("Cancel current order? All data will be lost!", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _cartTable.Clear();
                    UpdateTotal();
                    btnUpdate.Enabled = false;
                    btnDelete.Enabled = false;
                }
            }
            else
            {
                this.Close();
            }
        }

        private void OnOrderStatusChanged(OrderEvent orderEvent)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnOrderStatusChanged(orderEvent)));
                return;
            }

            string statusText = orderEvent.NewStatus;
            switch (orderEvent.NewStatus)
            {
                case "Preparing":
                    statusText = "PREPARING";
                    break;
                case "Completed":
                    statusText = "COMPLETED";
                    break;
            }

            MessageBox.Show(
                $"Order {orderEvent.OrderCode} has changed to: {statusText}",
                "Order Update",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_observer != null && _orderService != null)
            {
                _orderService.Detach(_observer);
            }

            base.OnFormClosing(e);
        }

    }
}



//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using CoffeeShopManagement.BS.Order;
//using CoffeeShopManagement.Models.DTO;
////using CoffeeShopManagement.Patterns.Singleton;

//namespace CoffeeShopManagement.Presentation.Cashier
//{
//    public partial class frmCashier : Form
//    {
//        private BSOrder _bsOrder;
//        private DataTable _cartTable;
//        private decimal _subtotal = 0;
//        public frmCashier()
//        {
//            InitializeComponent();
//            _bsOrder = new BSOrder();
//            InitializeForm();
//            LoadCategories();
//            LoadCartDataGridView();
//            SetInitialState();
//        }
//        private void InitializeForm()
//        {
//            txtCashierName.Text = "Cashier User";
//            txtDateandTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
//            txtCashierName.ReadOnly = true;
//            txtDateandTime.ReadOnly = true;
//            txtSubTotal.ReadOnly = true;
//        }
//        private void SetInitialState()
//        {
//            btnUpdate.Enabled = false;
//            btnDelete.Enabled = false;
//            cmbCategory.Enabled = false;
//        }

//        private void LoadCategories()
//        {
//            DataTable categories = _bsOrder.GetCategories();
//            cmbCategory.DataSource = categories;
//            cmbCategory.DisplayMember = "CategoryName";
//            cmbCategory.ValueMember = "CategoryID";
//            cmbCategory.SelectedIndex = -1;
//        }

//        private void LoadCartDataGridView()
//        {
//            _cartTable = new DataTable();
//            _cartTable.Columns.Add("ProductID", typeof(int));
//            _cartTable.Columns.Add("ProductName", typeof(string));
//            _cartTable.Columns.Add("Quantity", typeof(int));
//            _cartTable.Columns.Add("Size", typeof(string));
//            _cartTable.Columns.Add("AddOns", typeof(string));
//            _cartTable.Columns.Add("AddOnsDetail", typeof(object));
//            _cartTable.Columns.Add("UnitPrice", typeof(decimal));
//            _cartTable.Columns.Add("TotalPrice", typeof(decimal));
//            _cartTable.Columns.Add("Note", typeof(string));
//            dgvProducts.DataSource = _cartTable;

//            dgvProducts.Columns["ProductID"].Visible = false;
//            dgvProducts.Columns["AddOnsDetail"].Visible = false;
//            dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
//            dgvProducts.Columns["Quantity"].HeaderText = "Qty";
//            dgvProducts.Columns["Size"].HeaderText = "Size";
//            dgvProducts.Columns["AddOns"].HeaderText = "AddOns";
//            dgvProducts.Columns["UnitPrice"].HeaderText = "Unit Price";
//            dgvProducts.Columns["TotalPrice"].HeaderText = "Total Price";
//            dgvProducts.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
//            dgvProducts.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";
//            dgvProducts.Columns["Note"].HeaderText = "Note";
//            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//            dgvProducts.MultiSelect = false;

//        }

//        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0)
//            {
//                btnUpdate.Enabled = true;
//                btnDelete.Enabled = true;
//            }
//        }

//        private void btnAdd_Click(object sender, EventArgs e)
//        {
//            cmbCategory.Enabled = true;

//            if (cmbCategory.SelectedIndex == -1)
//            {
//                MessageBox.Show("Please select a category first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            int categoryId = (int)cmbCategory.SelectedValue;
//            frmCashier_Product frmProduct = new frmCashier_Product(categoryId);
//            frmProduct.ProductsSelected += FrmProduct_ProductsSelected;
//            frmProduct.ShowDialog();
//        }
//        private void FrmProduct_ProductsSelected(object sender, List<DataRow> selectedProducts)
//        {
//            foreach (DataRow product in selectedProducts)
//            {
//                frmCashier_DetailProduct frmDetail = new frmCashier_DetailProduct(product, _bsOrder);
//                if (frmDetail.ShowDialog() == DialogResult.OK)
//                {
//                    CartItem newItem = frmDetail.GetCartItem();
//                    AddToCart(newItem);
//                }
//            }
//            UpdateTotal();
//        }
//        private void AddToCart(CartItem item)
//        {
//            DataRow newRow = _cartTable.NewRow();
//            newRow["ProductID"] = item.ProductId;
//            newRow["ProductName"] = item.ProductName;
//            newRow["Quantity"] = item.Quantity;
//            newRow["Size"] = string.IsNullOrEmpty(item.SizeName) ? "Default" : item.SizeName;
//            newRow["AddOns"] = item.DisplayAddOns;
//            newRow["AddOnsDetail"] = item.AddOns;
//            newRow["UnitPrice"] = item.UnitPrice;
//            newRow["TotalPrice"] = item.TotalPrice;
//            newRow["Note"] = item.Note;
//            _cartTable.Rows.Add(newRow);
//        }

//        private void btnUpdate_Click(object sender, EventArgs e)
//        {
//            if (dgvProducts.CurrentRow == null) return;

//            DataRow selectedRow = ((DataRowView)dgvProducts.CurrentRow.DataBoundItem).Row;

//            CartItem item = new CartItem
//            {
//                ProductId = (int)selectedRow["ProductID"],
//                ProductName = selectedRow["ProductName"].ToString(),
//                Quantity = (int)selectedRow["Quantity"],
//                SizeName = selectedRow["Size"].ToString(),
//                AddOns = (System.Collections.Generic.List<AddOnSelection>)selectedRow["AddOnsDetail"],
//                Note = ""
//            };

//            frmCashier_DetailProduct frmDetail = new frmCashier_DetailProduct(item, _bsOrder);
//            if (frmDetail.ShowDialog() == DialogResult.OK)
//            {
//                CartItem updatedItem = frmDetail.GetCartItem();
//                selectedRow["Quantity"] = updatedItem.Quantity;
//                selectedRow["Size"] = string.IsNullOrEmpty(updatedItem.SizeName) ? "Default" : updatedItem.SizeName;
//                selectedRow["AddOns"] = updatedItem.DisplayAddOns;
//                selectedRow["AddOnsDetail"] = updatedItem.AddOns;
//                selectedRow["UnitPrice"] = updatedItem.UnitPrice;
//                selectedRow["TotalPrice"] = updatedItem.TotalPrice;
//                UpdateTotal();
//            }
//        }

//        private void btnDelete_Click(object sender, EventArgs e)
//        {
//            if (dgvProducts.CurrentRow == null) return;

//            if (MessageBox.Show("Delete this item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
//            {
//                _cartTable.Rows.RemoveAt(dgvProducts.CurrentRow.Index);
//                UpdateTotal();
//                if (_cartTable.Rows.Count == 0)
//                {
//                    btnUpdate.Enabled = false;
//                    btnDelete.Enabled = false;
//                }
//            }

//        }
//        private void UpdateTotal()
//        {
//            _subtotal = 0;
//            foreach (DataRow row in _cartTable.Rows)
//                _subtotal += (decimal)row["TotalPrice"];
//            txtSubTotal.Text = _subtotal.ToString("N0") + " VND";
//        }

//        private void btnPaymentRequest_Click(object sender, EventArgs e)
//        {

//        }
//        private System.Collections.Generic.List<CartItem> GetCartItems()
//        {
//            var items = new System.Collections.Generic.List<CartItem>();
//            foreach (DataRow row in _cartTable.Rows)
//            {
//                items.Add(new CartItem
//                {
//                    ProductId = (int)row["ProductID"],
//                    ProductName = row["ProductName"].ToString(),
//                    Quantity = (int)row["Quantity"],
//                    SizeName = row["Size"].ToString(),
//                    AddOns = (System.Collections.Generic.List<AddOnSelection>)row["AddOnsDetail"],
//                    UnitPrice = (decimal)row["UnitPrice"]
//                });
//            }
//            return items;
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            if (_cartTable.Rows.Count > 0)
//            {
//                if (MessageBox.Show("Cancel current order? All data will be lost!", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
//                {
//                    _cartTable.Clear();
//                    txtSubTotal.Text = "0 VND";
//                    btnUpdate.Enabled = false;
//                    btnDelete.Enabled = false;
//                }
//            }
//            else
//            {
//                this.Close();
//            }
//        }
//    }
//}
