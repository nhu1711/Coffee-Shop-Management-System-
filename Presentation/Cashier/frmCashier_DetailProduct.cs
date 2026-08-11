using CoffeeShopManagement.BS.Order;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Decorator;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeShopManagement.Presentation.Cashier
{
    public partial class frmCashier_DetailProduct : Form
    {
        private CartItem _cartItem;
        private BSOrder _bsOrder;
        private DataTable _sizesTable;
        private DataTable _addOnsTable;
        private DataTable _selectedAddOnsTable;
        private IBeverage _currentBeverage;

        public frmCashier_DetailProduct(DataRow product, BSOrder bsOrder) : this()
        {
            _bsOrder = bsOrder;
            _cartItem = new CartItem
            {
                ProductId = (int)product["ProductID"],
                ProductName = product["ProductName"].ToString(),
                Quantity = 1
            };

            txtProductName.Text = _cartItem.ProductName;
            txtProductQuantity.Text = "1";

            LoadSizes();
            LoadAddOns();
            RecalculatePrice();
        }

        public frmCashier_DetailProduct(CartItem existingItem, BSOrder bsOrder) : this()
        {
            _bsOrder = bsOrder;
            _cartItem = existingItem;

            txtProductName.Text = _cartItem.ProductName;
            txtProductQuantity.Text = _cartItem.Quantity.ToString();
            txtNote.Text = _cartItem.Note ?? "";

            LoadSizes();

            if (_cartItem.SizeId.HasValue && cmbSize.DataSource != null)
            {
                cmbSize.SelectedValue = _cartItem.SizeId.Value;
            }

            LoadAddOns();
            LoadSelectedAddOns();
            RecalculatePrice();
        }

        public frmCashier_DetailProduct()
        {
            InitializeComponent();

            SetupSelectedAddOnsGrid();

            txtProductName.ReadOnly = true;
            txtProductName.BackColor = System.Drawing.Color.WhiteSmoke;
        }

        private void LoadSizes()
        {
            _sizesTable = _bsOrder.GetSizesByProduct(_cartItem.ProductId);

            cmbSize.SelectedIndexChanged -= cmbSize_SelectedIndexChanged;

            cmbSize.DataSource = _sizesTable;
            cmbSize.DisplayMember = "SizeName";
            cmbSize.ValueMember = "SizeID";

            if (_sizesTable == null || _sizesTable.Rows.Count == 0)
                cmbSize.SelectedIndex = -1;

            cmbSize.SelectedIndexChanged += cmbSize_SelectedIndexChanged;
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecalculatePrice();
        }

        private void LoadAddOns()
        {
            string sql = "SELECT AddOnID, AddOnName, AddOnType, Price, StockQuantity FROM AddOns WHERE IsActive = 1";
            _addOnsTable = _bsOrder.GetDataTable(sql);

            var addOnTypes = _addOnsTable.AsEnumerable()
                .Select(r => r.Field<string>("AddOnType"))
                .Distinct()
                .ToList();

            cmbAddOnType.SelectedIndexChanged -= CmbAddOnType_SelectedIndexChanged;
            cmbAddOnType.DataSource = addOnTypes;
            cmbAddOnType.SelectedIndexChanged += CmbAddOnType_SelectedIndexChanged;

            if (addOnTypes.Count > 0)
                cmbAddOnType.SelectedIndex = 0;
        }

        private void CmbAddOnType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddOnType.SelectedItem == null)
            {
                cmbAddOnName.DataSource = null;
                return;
            }

            string selectedType = cmbAddOnType.SelectedItem.ToString();

            var rows = _addOnsTable.AsEnumerable()
                .Where(r => r.Field<string>("AddOnType") == selectedType);

            if (!rows.Any())
            {
                cmbAddOnName.DataSource = null;
                return;
            }

            DataTable filteredAddOns = rows.CopyToDataTable();

            cmbAddOnName.DataSource = filteredAddOns;
            cmbAddOnName.DisplayMember = "AddOnName";
            cmbAddOnName.ValueMember = "AddOnID";
        }

        private void SetupSelectedAddOnsGrid()
        {
            _selectedAddOnsTable = new DataTable();
            _selectedAddOnsTable.Columns.Add("AddOnID", typeof(int));
            _selectedAddOnsTable.Columns.Add("AddOnName", typeof(string));
            _selectedAddOnsTable.Columns.Add("AddOnType", typeof(string));
            _selectedAddOnsTable.Columns.Add("Price", typeof(decimal));
            _selectedAddOnsTable.Columns.Add("Quantity", typeof(int));
            _selectedAddOnsTable.Columns.Add("TotalPrice", typeof(decimal));

            dvgSelectedAddOns.DataSource = _selectedAddOnsTable;

            dvgSelectedAddOns.Columns["AddOnID"].Visible = false;
            dvgSelectedAddOns.Columns["AddOnName"].HeaderText = "AddOn Name";
            dvgSelectedAddOns.Columns["AddOnType"].HeaderText = "Type";
            dvgSelectedAddOns.Columns["Price"].HeaderText = "Price";
            dvgSelectedAddOns.Columns["Quantity"].HeaderText = "Qty";
            dvgSelectedAddOns.Columns["TotalPrice"].HeaderText = "Total";
            dvgSelectedAddOns.Columns["Price"].DefaultCellStyle.Format = "N0";
            dvgSelectedAddOns.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";
        }

        private void LoadSelectedAddOns()
        {
            _selectedAddOnsTable.Clear();

            foreach (var addOn in _cartItem.AddOns)
            {
                DataRow row = _selectedAddOnsTable.NewRow();
                row["AddOnID"] = addOn.AddOnId;
                row["AddOnName"] = addOn.Name;
                row["AddOnType"] = addOn.Type;
                row["Price"] = addOn.Price;
                row["Quantity"] = addOn.Quantity;
                row["TotalPrice"] = addOn.Price * addOn.Quantity;
                _selectedAddOnsTable.Rows.Add(row);
            }
        }

        private void btnSaveAddOn_Click(object sender, EventArgs e)
        {
            if (cmbAddOnName.SelectedItem == null)
            {
                MessageBox.Show("Please select an AddOn!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView selectedAddOn = cmbAddOnName.SelectedItem as DataRowView;
            if (selectedAddOn == null) return;

            int addOnId = (int)selectedAddOn["AddOnID"];
            string addOnName = selectedAddOn["AddOnName"].ToString();
            string addOnType = selectedAddOn["AddOnType"].ToString();
            decimal price = (decimal)selectedAddOn["Price"];
            int quantity = (int)nudAddOnQuantity.Value;
            int currentStock = (int)selectedAddOn["StockQuantity"];

            int existingQuantity = 0;
            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);

            if (existing != null)
                existingQuantity = existing.Quantity;

            int totalRequested = existingQuantity + quantity;

            if (totalRequested > currentStock)
            {
                MessageBox.Show(
                    $"Not enough stock for '{addOnName}'!\nAvailable: {currentStock}, Requested: {totalRequested}",
                    "Out of Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
                existing.Quantity += quantity;
            else
            {
                _cartItem.AddOns.Add(new AddOnSelection
                {
                    AddOnId = addOnId,
                    Name = addOnName,
                    Type = addOnType,
                    Price = price,
                    Quantity = quantity
                });
            }

            LoadSelectedAddOns();
            RecalculatePrice();
            nudAddOnQuantity.Value = 0;
        }

        private void btnEditAddOn_Click(object sender, EventArgs e)
        {
            if (dvgSelectedAddOns.CurrentRow == null) return;

            DataRowView row = dvgSelectedAddOns.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;

            int addOnId = (int)row["AddOnID"];
            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);

            if (existing != null)
            {
                foreach (DataRowView item in cmbAddOnName.Items)
                {
                    if ((int)item["AddOnID"] == addOnId)
                    {
                        cmbAddOnName.SelectedItem = item;
                        break;
                    }
                }

                nudAddOnQuantity.Value = existing.Quantity;
                _cartItem.AddOns.Remove(existing);
            }
        }

        private void btnDeleteAddOns_Click(object sender, EventArgs e)
        {
            if (dvgSelectedAddOns.CurrentRow == null) return;

            DataRowView row = dvgSelectedAddOns.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;

            int addOnId = (int)row["AddOnID"];
            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);

            if (existing != null)
            {
                _cartItem.AddOns.Remove(existing);
                LoadSelectedAddOns();
                RecalculatePrice();
            }
        }

        private void RecalculatePrice()
        {
            decimal basePrice = _bsOrder.GetProductBasePrice(_cartItem.ProductId);

            _currentBeverage = new BaseBeverage(_cartItem.ProductId, _cartItem.ProductName, basePrice);

            _cartItem.SizeId = null;
            _cartItem.SizeName = "";
            _cartItem.SizePriceAdjustment = 0;

            if (cmbSize.SelectedItem != null)
            {
                DataRowView selectedSize = cmbSize.SelectedItem as DataRowView;

                if (selectedSize != null)
                {
                    int sizeId = (int)selectedSize["SizeID"];
                    string sizeName = selectedSize["SizeName"].ToString();
                    decimal adjustment = (decimal)selectedSize["PriceAdjustment"];

                    _cartItem.SizeId = sizeId;
                    _cartItem.SizeName = sizeName;
                    _cartItem.SizePriceAdjustment = adjustment;

                    if (adjustment > 0)
                    {
                        _currentBeverage = new LargeSizeDecorator(_currentBeverage, sizeId, sizeName, adjustment);
                    }
                }
            }

            foreach (var addOn in _cartItem.AddOns)
            {
                for (int i = 0; i < addOn.Quantity; i++)
                {
                    switch (addOn.Type)
                    {
                        case "Topping":
                            _currentBeverage = new BobaDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
                            break;
                        case "CheeseFoam":
                            _currentBeverage = new CheeseFoamDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
                            break;
                        case "ExtraShot":
                        case "Syrup":
                            _currentBeverage = new ExtraShotDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
                            break;
                    }
                }
            }

            _cartItem.UnitPrice = _currentBeverage.GetPrice();
        }

        private void btnSaveandClose_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtProductQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _cartItem.Quantity = qty;
            _cartItem.Note = txtNote.Text;

            RecalculatePrice();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public CartItem GetCartItem()
        {
            return _cartItem;
        }
    }
}//using System;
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
 //using CoffeeShopManagement.Patterns.Decorator;
 //namespace CoffeeShopManagement.Presentation.Cashier
 //{
 //    public partial class frmCashier_DetailProduct : Form
 //    {
 //        private CartItem _cartItem;
 //        private BSOrder _bsOrder;
 //        private DataTable _sizesTable;
 //        private DataTable _addOnsTable;
 //        private DataTable _selectedAddOnsTable;
 //        private IBeverage _currentBeverage;
 //        private bool _isEditMode = false;
 //        public frmCashier_DetailProduct(DataRow product, BSOrder bsOrder) : this()
 //        {
 //            _bsOrder = bsOrder;
 //            _cartItem = new CartItem
 //            {
 //                ProductId = (int)product["ProductID"],
 //                ProductName = product["ProductName"].ToString(),
 //                Quantity = 1
 //            };
 //            _isEditMode = false;
 //            txtProductName.Text = _cartItem.ProductName;
 //            txtProductQuantity.Text = "1"; 
 //            txtProductName.BackColor = System.Drawing.Color.White;
 //            LoadSizes();
 //            LoadAddOns();
 //            RecalculatePrice();
 //        }
 //        public frmCashier_DetailProduct(CartItem existingItem, BSOrder bsOrder) : this()
 //        {
 //            _bsOrder = bsOrder;
 //            _cartItem = existingItem;
 //            _isEditMode = true;
 //            txtProductName.Text = _cartItem.ProductName;
 //            txtProductQuantity.Text = _cartItem.Quantity.ToString();
 //            txtNote.Text = _cartItem.Note;


//            txtProductName.BackColor = System.Drawing.Color.LightGray;

//            LoadSizes();
//            if (!string.IsNullOrEmpty(_cartItem.SizeName))
//                cmbSize.SelectedItem = _cartItem.SizeName;
//            LoadAddOns();
//            LoadSelectedAddOns();
//            RecalculatePrice();
//        }

//        public frmCashier_DetailProduct()
//        {
//            InitializeComponent();
//            SetupSelectedAddOnsGrid();

//            txtProductName.ReadOnly = true;
//            txtProductName.BackColor = System.Drawing.Color.WhiteSmoke;
//            txtProductName.BackColor = System.Drawing.Color.White;
//        }

//        private void LoadSizes()
//        {
//            _sizesTable = _bsOrder.GetSizesByProduct(_cartItem.ProductId);
//            cmbSize.DataSource = _sizesTable;
//            cmbSize.DisplayMember = "SizeName";
//            cmbSize.ValueMember = "SizeID";
//            cmbSize.SelectedIndexChanged += (s, e) => RecalculatePrice();
//        }

//        private void LoadAddOns()
//        {
//            // Thêm StockQuantity vào câu lệnh SQL
//            string sql = "SELECT AddOnID, AddOnName, AddOnType, Price, StockQuantity FROM AddOns WHERE IsActive = 1";
//            _addOnsTable = _bsOrder.GetDataTable(sql);  // Cần thêm method này trong BSOrder

//            var addOnTypes = _addOnsTable.AsEnumerable()
//                .Select(r => r.Field<string>("AddOnType"))
//                .Distinct()
//                .ToList();

//            cmbAddOnType.DataSource = addOnTypes;
//            cmbAddOnType.SelectedIndexChanged += CmbAddOnType_SelectedIndexChanged;
//        }

//        private void CmbAddOnType_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            string selectedType = cmbAddOnType.SelectedItem.ToString();
//            var filteredAddOns = _addOnsTable.AsEnumerable().Where(r => r.Field<string>("AddOnType") == selectedType).CopyToDataTable();
//            cmbAddOnName.DataSource = filteredAddOns;
//            cmbAddOnName.DisplayMember = "AddOnName";
//            cmbAddOnName.ValueMember = "AddOnID";
//        }

//        private void SetupSelectedAddOnsGrid()
//        {
//            _selectedAddOnsTable = new DataTable();
//            _selectedAddOnsTable.Columns.Add("AddOnID", typeof(int));
//            _selectedAddOnsTable.Columns.Add("AddOnName", typeof(string));
//            _selectedAddOnsTable.Columns.Add("AddOnType", typeof(string));
//            _selectedAddOnsTable.Columns.Add("Price", typeof(decimal));
//            _selectedAddOnsTable.Columns.Add("Quantity", typeof(int));
//            _selectedAddOnsTable.Columns.Add("TotalPrice", typeof(decimal));
//            dvgSelectedAddOns.DataSource = _selectedAddOnsTable;

//            dvgSelectedAddOns.Columns["AddOnID"].Visible = false;
//            dvgSelectedAddOns.Columns["AddOnName"].HeaderText = "AddOn Name";
//            dvgSelectedAddOns.Columns["AddOnType"].HeaderText = "Type";
//            dvgSelectedAddOns.Columns["Price"].HeaderText = "Price";
//            dvgSelectedAddOns.Columns["Quantity"].HeaderText = "Qty";
//            dvgSelectedAddOns.Columns["TotalPrice"].HeaderText = "Total";
//            dvgSelectedAddOns.Columns["Price"].DefaultCellStyle.Format = "N0";
//            dvgSelectedAddOns.Columns["TotalPrice"].DefaultCellStyle.Format = "N0";
//        }

//        private void LoadSelectedAddOns()
//        {
//            _selectedAddOnsTable.Clear();
//            foreach (var addOn in _cartItem.AddOns)
//            {
//                DataRow row = _selectedAddOnsTable.NewRow();
//                row["AddOnID"] = addOn.AddOnId;
//                row["AddOnName"] = addOn.Name;
//                row["AddOnType"] = addOn.Type;
//                row["Price"] = addOn.Price;
//                row["Quantity"] = addOn.Quantity;
//                row["TotalPrice"] = addOn.Price * addOn.Quantity;
//                _selectedAddOnsTable.Rows.Add(row);
//            }
//        }

//        private void btnSaveAddOn_Click(object sender, EventArgs e)
//        {
//            if (cmbAddOnName.SelectedItem == null)
//            {
//                MessageBox.Show("Please select an AddOn!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            DataRowView selectedAddOn = cmbAddOnName.SelectedItem as DataRowView;
//            if (selectedAddOn == null) return;

//            int addOnId = (int)selectedAddOn["AddOnID"];
//            string addOnName = selectedAddOn["AddOnName"].ToString();
//            string addOnType = selectedAddOn["AddOnType"].ToString();
//            decimal price = (decimal)selectedAddOn["Price"];
//            int quantity = (int)nudAddOnQuantity.Value;
//            int currentStock = (int)selectedAddOn["StockQuantity"];
//            // Tính tổng số lượng đã chọn trước đó của addon này
//            int existingQuantity = 0;
//            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);
//            if (existing != null)
//                existingQuantity = existing.Quantity;

//            int totalRequested = existingQuantity + quantity;

//            // KIỂM TRA TỒN KHO
//            if (totalRequested > currentStock)
//            {
//                MessageBox.Show($"Not enough stock for '{addOnName}'!\n" +
//                               $"Available: {currentStock}, Requested: {totalRequested}",
//                               "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            if (quantity <= 0)
//            {
//                MessageBox.Show("Quantity must be greater than 0!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            //var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);
//            if (existing != null)
//                existing.Quantity += quantity;
//            else
//            {
//                _cartItem.AddOns.Add(new AddOnSelection
//                {
//                    AddOnId = addOnId,
//                    Name = addOnName,
//                    Type = addOnType,
//                    Price = price,
//                    Quantity = quantity
//                });
//            }

//            LoadSelectedAddOns();
//            RecalculatePrice();
//            nudAddOnQuantity.Value = 0;
//        }

//        private void btnEditAddOn_Click(object sender, EventArgs e)
//        {
//            if (dvgSelectedAddOns.CurrentRow == null) return;
//            DataRowView row = dvgSelectedAddOns.CurrentRow.DataBoundItem as DataRowView;
//            if (row == null) return;

//            int addOnId = (int)row["AddOnID"];
//            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);
//            if (existing != null)
//            {
//                foreach (DataRowView item in cmbAddOnName.Items)
//                {
//                    if ((int)item["AddOnID"] == addOnId)
//                    {
//                        cmbAddOnName.SelectedItem = item;
//                        break;
//                    }
//                }
//                nudAddOnQuantity.Value = existing.Quantity;
//                _cartItem.AddOns.Remove(existing);
//            }
//        }

//        private void btnDeleteAddOns_Click(object sender, EventArgs e)
//        {
//            if (dvgSelectedAddOns.CurrentRow == null) return;
//            DataRowView row = dvgSelectedAddOns.CurrentRow.DataBoundItem as DataRowView;
//            if (row == null) return;

//            int addOnId = (int)row["AddOnID"];
//            var existing = _cartItem.AddOns.FirstOrDefault(a => a.AddOnId == addOnId);
//            if (existing != null)
//            {
//                _cartItem.AddOns.Remove(existing);
//                LoadSelectedAddOns();
//                RecalculatePrice();
//            }
//        }
//        private void RecalculatePrice()
//        {
//            decimal basePrice = _bsOrder.GetProductBasePrice(_cartItem.ProductId);
//            _currentBeverage = new BaseBeverage(_cartItem.ProductId, _cartItem.ProductName, basePrice);

//            if (cmbSize.SelectedItem != null)
//            {
//                DataRowView selectedSize = cmbSize.SelectedItem as DataRowView;
//                if (selectedSize != null)
//                {
//                    int sizeId = (int)selectedSize["SizeID"];
//                    string sizeName = selectedSize["SizeName"].ToString();
//                    decimal adjustment = (decimal)selectedSize["PriceAdjustment"];
//                    if (adjustment > 0)
//                    {
//                        _currentBeverage = new LargeSizeDecorator(_currentBeverage, sizeId, sizeName, adjustment);
//                        _cartItem.SizeId = sizeId;
//                        _cartItem.SizeName = sizeName;
//                        _cartItem.SizePriceAdjustment = adjustment;
//                    }
//                }
//            }

//            foreach (var addOn in _cartItem.AddOns)
//            {
//                for (int i = 0; i < addOn.Quantity; i++)
//                {
//                    switch (addOn.Type)
//                    {
//                        case "Topping":
//                            _currentBeverage = new BobaDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
//                            break;
//                        case "CheeseFoam":
//                            _currentBeverage = new CheeseFoamDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
//                            break;
//                        case "ExtraShot":
//                        case "Syrup":
//                            _currentBeverage = new ExtraShotDecorator(_currentBeverage, addOn.AddOnId, addOn.Name, addOn.Price, 1);
//                            break;
//                    }
//                }
//            }

//            _cartItem.UnitPrice = _currentBeverage.GetPrice();
//        }

//        private void btnSaveandClose_Click(object sender, EventArgs e)
//        {
//            if (int.TryParse(txtProductQuantity.Text, out int qty) && qty > 0)
//                _cartItem.Quantity = qty;
//            else
//            {
//                MessageBox.Show("Invalid quantity!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }
//            _cartItem.Note = txtNote.Text;
//            this.DialogResult = DialogResult.OK;
//            this.Close();
//        }

//        private void btnClose_Click(object sender, EventArgs e)
//        {
//            this.DialogResult = DialogResult.Cancel;
//            this.Close();
//        }
//        public CartItem GetCartItem() => _cartItem;
//    }
//}
