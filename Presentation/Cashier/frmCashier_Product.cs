using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CoffeeShopManagement.BS.Order;

namespace CoffeeShopManagement.Presentation.Cashier
{
    public partial class frmCashier_Product : Form
    {
        private int _categoryId;
        private DataTable _productsTable;
        private List<DataRow> _selectedProducts = new List<DataRow>();
        private BSOrder _bsOrder;

        public event EventHandler<List<DataRow>> ProductsSelected;

        public frmCashier_Product(int categoryId)
        {
            InitializeComponent();

            _categoryId = categoryId;
            _bsOrder = new BSOrder();

            LoadProducts();
            SetupDataGridView();

            dgvSelectProduct.CurrentCellDirtyStateChanged += dgvSelectProduct_CurrentCellDirtyStateChanged;
        }

        private void LoadProducts()
        {
            _productsTable = _bsOrder.GetProductsByCategory(_categoryId);
        }

        private void SetupDataGridView()
        {
            dgvSelectProduct.AutoGenerateColumns = true;
            dgvSelectProduct.AllowUserToAddRows = false;
            dgvSelectProduct.DataSource = _productsTable;

            if (dgvSelectProduct.Columns.Contains("Select"))
            {
                dgvSelectProduct.Columns.Remove("Select");
            }

            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.Name = "Select";
            checkColumn.HeaderText = "Select";
            checkColumn.Width = 60;
            dgvSelectProduct.Columns.Insert(0, checkColumn);

            dgvSelectProduct.Columns["ProductID"].Visible = false;
            dgvSelectProduct.Columns["ProductCode"].HeaderText = "Code";
            dgvSelectProduct.Columns["ProductName"].HeaderText = "Product Name";
            dgvSelectProduct.Columns["BasePrice"].HeaderText = "Price";
            dgvSelectProduct.Columns["Description"].HeaderText = "Description";
            dgvSelectProduct.Columns["BasePrice"].DefaultCellStyle.Format = "N0";

            dgvSelectProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSelectProduct.MultiSelect = true;
        }

        private void dgvSelectProduct_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvSelectProduct.IsCurrentCellDirty)
            {
                dgvSelectProduct.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtFindProduct_TextChanged(object sender, EventArgs e)
        {
            string filter = txtFindProduct.Text.Trim().Replace("'", "''");

            _productsTable.DefaultView.RowFilter =
                string.IsNullOrEmpty(filter)
                ? ""
                : $"ProductName LIKE '%{filter}%' OR ProductCode LIKE '%{filter}%'";
        }

        private void btnDeselect_Click(object sender, EventArgs e)
        {
            dgvSelectProduct.EndEdit();

            foreach (DataGridViewRow row in dgvSelectProduct.Rows)
            {
                if (row.IsNewRow) continue;

                DataGridViewCheckBoxCell chk = row.Cells["Select"] as DataGridViewCheckBoxCell;
                if (chk != null)
                {
                    chk.Value = false;
                }
            }

            dgvSelectProduct.ClearSelection();
        }

        private void btnSelectandClose_Click(object sender, EventArgs e)
        {
            dgvSelectProduct.EndEdit();
            _selectedProducts.Clear();

            foreach (DataGridViewRow row in dgvSelectProduct.Rows)
            {
                if (row.IsNewRow) continue;

                bool isChecked = false;

                DataGridViewCheckBoxCell chk = row.Cells["Select"] as DataGridViewCheckBoxCell;
                if (chk != null && chk.Value != null)
                {
                    bool.TryParse(chk.Value.ToString(), out isChecked);
                }

                bool isSelected = row.Selected;

                if (isChecked || isSelected)
                {
                    DataRowView rowView = row.DataBoundItem as DataRowView;
                    if (rowView != null)
                    {
                        _selectedProducts.Add(rowView.Row);
                    }
                }
            }

            if (_selectedProducts.Count == 0)
            {
                MessageBox.Show("Please select at least one product!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductsSelected?.Invoke(this, _selectedProducts);
            this.Close();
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
//namespace CoffeeShopManagement.Presentation.Cashier
//{
//    public partial class frmCashier_Product : Form
//    {
//        private int _categoryId;
//        private DataTable _productsTable;
//        private List<DataRow> _selectedProducts = new List<DataRow>();
//        private BSOrder _bsOrder;

//        public event EventHandler<List<DataRow>> ProductsSelected;
//        public frmCashier_Product(int categoryId)
//        {
//            InitializeComponent();
//            _categoryId = categoryId;
//            _bsOrder = new BSOrder();
//            LoadProducts();
//            SetupDataGridView();
//        }
//        private void LoadProducts()
//        {
//            _productsTable = _bsOrder.GetProductsByCategory(_categoryId);
//        }

//        private void SetupDataGridView()
//        {
//            dgvSelectProduct.DataSource = _productsTable;

//            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
//            checkColumn.Name = "Select";
//            checkColumn.HeaderText = "Select";
//            checkColumn.Width = 50;
//            dgvSelectProduct.Columns.Insert(0, checkColumn);

//            dgvSelectProduct.Columns["ProductID"].Visible = false;
//            dgvSelectProduct.Columns["ProductCode"].HeaderText = "Code";
//            dgvSelectProduct.Columns["ProductName"].HeaderText = "Product Name";
//            dgvSelectProduct.Columns["BasePrice"].HeaderText = "Price";
//            dgvSelectProduct.Columns["Description"].HeaderText = "Description";
//            dgvSelectProduct.Columns["BasePrice"].DefaultCellStyle.Format = "N0";
//            dgvSelectProduct.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//            dgvSelectProduct.MultiSelect = true;
//        }

//        private void txtFindProduct_TextChanged(object sender, EventArgs e)
//        {
//            string filter = txtFindProduct.Text.Trim();
//            _productsTable.DefaultView.RowFilter = string.IsNullOrEmpty(filter) ? "" : $"ProductName LIKE '%{filter}%' OR ProductCode LIKE '%{filter}%'";
//        }

//        private void btnDeselect_Click(object sender, EventArgs e)
//        {
//            foreach (DataGridViewRow row in dgvSelectProduct.Rows)
//            {
//                DataGridViewCheckBoxCell chk = row.Cells["Select"] as DataGridViewCheckBoxCell;
//                if (chk != null && Convert.ToBoolean(chk.Value))
//                    chk.Value = false;
//            }
//        }

//        private void btnSelectandClose_Click(object sender, EventArgs e)
//        {
//            _selectedProducts.Clear();
//            foreach (DataGridViewRow row in dgvSelectProduct.Rows)
//            {
//                DataGridViewCheckBoxCell chk = row.Cells["Select"] as DataGridViewCheckBoxCell;
//                if (chk != null && Convert.ToBoolean(chk.Value))
//                {
//                    DataRowView rowView = row.DataBoundItem as DataRowView;
//                    if (rowView != null)
//                        _selectedProducts.Add(rowView.Row);
//                }
//            }

//            if (_selectedProducts.Count == 0)
//            {
//                MessageBox.Show("Please select at least one product!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            ProductsSelected?.Invoke(this, _selectedProducts);
//            this.Close();
//        }
//    }
//}
