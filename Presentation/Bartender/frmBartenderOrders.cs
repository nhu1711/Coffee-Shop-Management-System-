using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoffeeShopManagement.BS.Order;
using CoffeeShopManagement.Models.DTO;
using CoffeeShopManagement.Patterns.Observer;

namespace CoffeeShopManagement.Presentation.Bartender
{
    public partial class frmBartenderOrders : Form
    {
        private OrderService _orderService;
        private BartenderObserver _observer;
        private BSOrder _bsOrder;
        private DataTable _ordersTable;

        public frmBartenderOrders()
        {
            InitializeComponent();

            _bsOrder = new BSOrder();
            InitializeOrderService();
            SetupDataGridView();
            LoadOrders();
        }

        private void InitializeOrderService()
        {
            _orderService = OrderService.Instance;

            // Tạo observer và đăng ký với OrderService
            _observer = new BartenderObserver(this, OnNewOrderReceived);
            _orderService.Attach(_observer);

            lblStatus.Text = "";
        }

        private void SetupDataGridView()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Cột OrderID (ẩn đi, chỉ để lấy ID)
            DataGridViewTextBoxColumn colOrderId = new DataGridViewTextBoxColumn();
            colOrderId.Name = "OrderID";
            colOrderId.HeaderText = "OrderID";
            colOrderId.Visible = false;  // Ẩn cột này
            colOrderId.DataPropertyName = "OrderID";
            dgvOrders.Columns.Add(colOrderId);

            // Cột OrderCode - Mã order
            DataGridViewTextBoxColumn colOrderCode = new DataGridViewTextBoxColumn();
            colOrderCode.Name = "OrderCode";
            colOrderCode.HeaderText = "Order code";
            colOrderCode.Width = 120;
            colOrderCode.DataPropertyName = "OrderCode";
            colOrderCode.ReadOnly = true;
            dgvOrders.Columns.Add(colOrderCode);

            // Cột OrderDetails - CHI TIẾT MÓN CẦN LÀM
            DataGridViewTextBoxColumn colDetails = new DataGridViewTextBoxColumn();
            colDetails.Name = "OrderDetails";
            colDetails.HeaderText = "Order Details";
            colDetails.Width = 595;
            colDetails.DataPropertyName = "OrderDetails";
            colDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;  // Cho phép xuống dòng
            dgvOrders.Columns.Add(colDetails);

            // Cột Status - Trạng thái
            DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn();
            colStatus.Name = "Status";
            colStatus.HeaderText = "Status";
            colStatus.Width = 120;
            colStatus.DataPropertyName = "Status";
            dgvOrders.Columns.Add(colStatus);

            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        }

        private void LoadOrders()
        {
            try
            {
                string[] statusList = { "Paid", "Preparing" };
                DataSet ds = _bsOrder.GetOrdersByStatus(statusList);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    _ordersTable = ds.Tables[0];

                    // ===== PHẦN QUAN TRỌNG: Thêm cột OrderDetails =====
                    if (!_ordersTable.Columns.Contains("OrderDetails"))
                    {
                        _ordersTable.Columns.Add("OrderDetails", typeof(string));
                    }

                    // Điền chi tiết cho từng order
                    foreach (DataRow row in _ordersTable.Rows)
                    {
                        int orderId = Convert.ToInt32(row["OrderID"]);
                        string orderDetails = GetOrderDetails(orderId);
                        row["OrderDetails"] = orderDetails;
                    }
                    // ===== KẾT THÚC =====

                    dgvOrders.DataSource = _ordersTable;
                    lblStatus.Text = $"Loaded {_ordersTable.Rows.Count} orders";
                    lblStatus.ForeColor = Color.Green;
                }
                else
                {
                    dgvOrders.DataSource = null;
                    lblStatus.Text = "No orders";
                    lblStatus.ForeColor = Color.Orange;
                }

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== PHƯƠNG THỨC LẤY CHI TIẾT ORDER =====
        private string GetOrderDetails(int orderId)
        {
            try
            {
                DataSet ds = _bsOrder.GetOrderDetails(orderId);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return "No details";

                string details = "";
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string productName = row["ProductName"].ToString();
                    int quantity = Convert.ToInt32(row["Quantity"]);
                    string size = row["SizeName"] != DBNull.Value ? row["SizeName"].ToString() : "";
                    string note = row["CustomizationNote"] != DBNull.Value ? row["CustomizationNote"].ToString() : "";
                    string toppings = row["Toppings"] != DBNull.Value ? row["Toppings"].ToString() : "";

                    details += $"• {productName}";
                    if (quantity > 1) details += $" x{quantity}";
                    if (!string.IsNullOrEmpty(size)) details += $" (Size {size})";
                    details += "\n";

                    if (!string.IsNullOrEmpty(toppings))
                        details += $"    + Add-ons: {toppings}\n";

                    if (!string.IsNullOrEmpty(note))
                        details += $"    + Note: {note}\n";
                }

                return details.TrimEnd('\n');
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

            //try
            //{
            //    DataSet ds = _bsOrder.GetOrderDetails(orderId);

            //    if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            //        return "No details";

            //    string details = "";
            //    foreach (DataRow row in ds.Tables[0].Rows)
            //    {
            //        string productName = row["ProductName"].ToString();
            //        int quantity = Convert.ToInt32(row["Quantity"]);
            //        string size = row["SizeName"] != DBNull.Value ? row["SizeName"].ToString() : "";
            //        string sugar = row["SugarLevel"] != DBNull.Value ? row["SugarLevel"].ToString() : "";
            //        string ice = row["IceLevel"] != DBNull.Value ? row["IceLevel"].ToString() : "";
            //        string toppings = row["Toppings"] != DBNull.Value ? row["Toppings"].ToString() : "";

            //        // Dòng món chính
            //        details += $"• {productName}";
            //        if (quantity > 1) details += $" x{quantity}";
            //        if (!string.IsNullOrEmpty(size)) details += $" (Size {size})";
            //        if (!string.IsNullOrEmpty(sugar)) details += $" - Sugar: {sugar}";
            //        if (!string.IsNullOrEmpty(ice)) details += $" - Ice: {ice}";
            //        details += "\n";

            //        // Dòng topping (nếu có)
            //        if (!string.IsNullOrEmpty(toppings))
            //        {
            //            details += $"    + Topping: {toppings}\n";
            //        }
            //    }

            //    return details.TrimEnd('\n');
            //}
            //catch (Exception ex)
            //{
            //    return $"Error: {ex.Message}";
            //}
        //}

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool hasSelectedRow = dgvOrders.SelectedRows.Count > 0;

            if (hasSelectedRow)
            {
                DataGridViewRow selectedRow = dgvOrders.SelectedRows[0];

                // KIỂM TRA NULL TRƯỚC KHI DÙNG
                if (selectedRow.Cells["Status"] != null &&
                    selectedRow.Cells["Status"].Value != null)
                {
                    string status = selectedRow.Cells["Status"].Value.ToString();
                    btnPreparing.Enabled = (status == "Paid");
                    btnCompleted.Enabled = (status == "Preparing");
                }
                else
                {
                    // Nếu Status bị null, disable cả 2 button
                    btnPreparing.Enabled = false;
                    btnCompleted.Enabled = false;
                }
            }
            else
            {
                btnPreparing.Enabled = false;
                btnCompleted.Enabled = false;
            }
        }

        // Callback khi nhận được order mới từ Observer
        private void OnNewOrderReceived(OrderEvent orderEvent)
        {
            // Hiển thị thông báo
            ShowNotification($"New order: {orderEvent.OrderCode} just created!");

            // Refresh danh sách orders
            LoadOrders();

            // Phát ra âm thanh thông báo (tùy chọn)
            System.Media.SystemSounds.Beep.Play();
        }

        private void ShowNotification(string message)
        {
            // Hiển thị tooltip hoặc label tạm thời
            lblStatus.Text = message;

            // Reset sau 3 giây
            Timer resetTimer = new Timer();
            resetTimer.Interval = 3000;
            resetTimer.Tick += (s, e) =>
            {
                lblStatus.Text = "";
                resetTimer.Stop();
            };
            resetTimer.Start();
        }

        private void btnPreparing_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dgvOrders.SelectedRows[0];
            int orderId = Convert.ToInt32(selectedRow.Cells["OrderID"].Value);
            string orderCode = selectedRow.Cells["OrderCode"].Value.ToString();
            string oldStatus = selectedRow.Cells["Status"].Value.ToString();
            string newStatus = "Preparing";

            UpdateOrderStatus(orderId, orderCode, oldStatus, newStatus);
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dgvOrders.SelectedRows[0];
            int orderId = Convert.ToInt32(selectedRow.Cells["OrderID"].Value);
            string orderCode = selectedRow.Cells["OrderCode"].Value.ToString();
            string oldStatus = selectedRow.Cells["Status"].Value.ToString();
            string newStatus = "Completed";

            // Hỏi xác nhận
            DialogResult result = MessageBox.Show($"Order confirmation {orderCode}?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UpdateOrderStatus(orderId, orderCode, oldStatus, newStatus);
            }
        }

        private void UpdateOrderStatus(int orderId, string orderCode, string oldStatus, string newStatus)
        {
            try
            {
                // Cập nhật database
                string error = "";

                // Gọi BS để cập nhật
                bool result = _bsOrder.UpdateOrderStatus(orderId, newStatus, ref error);

                if (!result)
                {
                    MessageBox.Show($"Error during update: {error}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // NOTIFY OBSERVERS - Quan trọng: Thông báo cho Cashier
                _orderService.UpdateOrderStatus(orderId, orderCode, oldStatus, newStatus);

                // Refresh danh sách
                LoadOrders();

                // Hiển thị thông báo
                MessageBox.Show($"The order {orderCode} has been updated to '{GetStatusText(newStatus)}'",
                    "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetStatusText(string status)
        {
            switch (status)
            {
                case "Paid": return "Paid";
                case "Preparing": return "Preparing";
                case "Completed": return "Completed";
                default: return status;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            lblStatus.Text = "The list has been refreshed.";
        }

        private void timerPolling_Tick(object sender, EventArgs e)
        {
            // Fallback: Polling database để đảm bảo đồng bộ
            // Chỉ chạy nếu cần thiết, Observer là chính
            LoadOrders();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Detach observer khi đóng form
            if (_observer != null && _orderService != null)
            {
                _orderService.Detach(_observer);
            }
            base.OnFormClosing(e);
        }


    }
}
