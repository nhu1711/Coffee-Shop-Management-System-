using CoffeeShopManagement.DB;
using CoffeeShopManagement.Models.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CoffeeShopManagement.BS.Order
{
    public class BSOrder
    {
        private DBMain db = null;

        public BSOrder()
        {
            db = new DBMain();
        }

        public DataTable GetCategories()
        {
            string sql = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY SortOrder";
            return db.GetDataTable(sql);
        }

        public DataTable GetProductsByCategory(int categoryId)
        {
            string sql = $"SELECT ProductID, ProductCode, ProductName, BasePrice, Description " +
                         $"FROM Products WHERE CategoryID = {categoryId} AND IsAvailable = 1 ORDER BY ProductName";
            return db.GetDataTable(sql);
        }

        public DataTable GetSizesByProduct(int productId)
        {
            string sql = $"SELECT SizeID, SizeName, PriceAdjustment " +
                         $"FROM ProductSizes WHERE ProductID = {productId} AND IsActive = 1";
            return db.GetDataTable(sql);
        }

        public DataTable GetAllAddOns()
        {
            string sql = "SELECT AddOnID, AddOnName, AddOnType, Price, StockQuantity " +
                         "FROM AddOns WHERE IsActive = 1 AND StockQuantity > 0";
            return db.GetDataTable(sql);
        }

        public DataTable GetAddOnsByType(string addOnType)
        {
            string sql = $"SELECT AddOnID, AddOnName, AddOnType, Price, StockQuantity " +
                         $"FROM AddOns WHERE AddOnType = '{addOnType}' AND IsActive = 1 AND StockQuantity > 0";
            return db.GetDataTable(sql);
        }

        public DataTable GetDataTable(string sql)
        {
            return db.GetDataTable(sql);
        }

        public decimal GetProductBasePrice(int productId)
        {
            string sql = $"SELECT BasePrice FROM Products WHERE ProductID = {productId}";
            object result = db.ExecuteScalar(sql);

            if (result == null || result == DBNull.Value)
                return 0;

            return Convert.ToDecimal(result);
        }

        public int SaveOrder(int cashierId, decimal subtotal, List<CartItem> cart, ref string error)
        {
            error = "";

            try
            {
                if (cart == null || cart.Count == 0)
                {
                    error = "Cart is empty.";
                    return -1;
                }

                string orderCode = $"ORD{DateTime.Now:yyyyMMddHHmmssfff}";

                string sqlOrder = @"
                    INSERT INTO Orders
                    (
                        OrderCode, CashierID, OrderDate, Status, Subtotal, TotalAmount, CreatedAt, UpdatedAt
                    )
                    VALUES
                    (
                        @OrderCode, @CashierId, GETDATE(), 'Ordered', @Subtotal, @TotalAmount, GETDATE(), GETDATE()
                    );
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] orderParams =
                {
                    new SqlParameter("@OrderCode", orderCode),
                    new SqlParameter("@CashierId", cashierId),
                    new SqlParameter("@Subtotal", subtotal),
                    new SqlParameter("@TotalAmount", subtotal)
                };

                object orderResult = db.ExecuteScalar(sqlOrder, orderParams);

                if (orderResult == null || orderResult == DBNull.Value)
                {
                    error = "Cannot create order.";
                    return -1;
                }

                int orderId = Convert.ToInt32(orderResult);

                foreach (var item in cart)
                {
                    string sqlItem = @"
                        INSERT INTO OrderItems
                        (
                            OrderID, ProductID, SizeID, Quantity, UnitPrice, TotalPrice, CustomizationNote
                        )
                        VALUES
                        (
                            @OrderId, @ProductId, @SizeId, @Quantity, @UnitPrice, @TotalPrice, @Note
                        );
                        SELECT SCOPE_IDENTITY();";

                    SqlParameter[] itemParams =
                    {
                        new SqlParameter("@OrderId", orderId),
                        new SqlParameter("@ProductId", item.ProductId),
                        new SqlParameter("@SizeId", (object)item.SizeId ?? DBNull.Value),
                        new SqlParameter("@Quantity", item.Quantity),
                        new SqlParameter("@UnitPrice", item.UnitPrice),
                        new SqlParameter("@TotalPrice", item.TotalPrice),
                        new SqlParameter("@Note", (object)item.Note ?? DBNull.Value)
                    };

                    object itemResult = db.ExecuteScalar(sqlItem, itemParams);

                    if (itemResult == null || itemResult == DBNull.Value)
                    {
                        error = $"Cannot save item: {item.ProductName}";
                        return -1;
                    }

                    int orderItemId = Convert.ToInt32(itemResult);

                    foreach (var addOn in item.AddOns)
                    {
                        string sqlAddOn = @"
                            INSERT INTO OrderItemAddOns
                            (
                                OrderItemID, AddOnID, AddOnPrice, Quantity
                            )
                            VALUES
                            (
                                @OrderItemId, @AddOnId, @AddOnPrice, @Quantity
                            )";

                        SqlParameter[] addOnParams =
                        {
                            new SqlParameter("@OrderItemId", orderItemId),
                            new SqlParameter("@AddOnId", addOn.AddOnId),
                            new SqlParameter("@AddOnPrice", addOn.Price),
                            new SqlParameter("@Quantity", addOn.Quantity)
                        };

                        db.ExecuteNonQuery(sqlAddOn, addOnParams);
                    }
                }

                return orderId;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return -1;
            }
        }

        public DataSet GetOrdersByStatus(string[] statusList)
        {
            string statusCondition = string.Join("','", statusList);

            string query = $@"
        SELECT o.OrderID, o.OrderCode, o.OrderDate,
               o.TotalAmount, o.Status, u.FullName AS CashierName
        FROM Orders o
        INNER JOIN Users u ON o.CashierID = u.UserID
        WHERE o.Status IN ('{statusCondition}')
        ORDER BY
            CASE o.Status
                WHEN 'Paid' THEN 1
                WHEN 'Preparing' THEN 2
            END,
            o.OrderDate ASC";

            return db.ExecuteQueryDataSet(query, CommandType.Text);
        }

        public bool UpdateOrderStatus(int orderId, string newStatus, ref string error)
        {
            string query = @"
        UPDATE Orders
        SET Status = @Status,
            UpdatedAt = GETDATE()
        WHERE OrderID = @OrderID";

            SqlParameter[] parameters =
            {
        new SqlParameter("@Status", newStatus),
        new SqlParameter("@OrderID", orderId)
    };

            return db.MyExecuteNonQuery(query, CommandType.Text, parameters, ref error);
        }

        public DataSet GetOrderById(int orderId)
        {
            string query = $@"
        SELECT o.OrderID, o.OrderCode, o.OrderDate,
               o.Subtotal, o.TotalAmount, o.Status
        FROM Orders o
        WHERE o.OrderID = {orderId}";

            return db.ExecuteQueryDataSet(query, CommandType.Text);
        }

        public DataSet GetOrderDetails(int orderId)
        {
            string query = $@"
        SELECT
            p.ProductName,
            oi.Quantity,
            oi.UnitPrice,
            oi.CustomizationNote,
            ps.SizeName,
            STUFF(
                (SELECT N', ' + a.AddOnName + N' x' + CAST(oia2.Quantity AS NVARCHAR)
                 FROM OrderItemAddOns oia2
                 INNER JOIN AddOns a ON oia2.AddOnID = a.AddOnID
                 WHERE oia2.OrderItemID = oi.OrderItemID
                 FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, ''
            ) AS Toppings
        FROM OrderItems oi
        INNER JOIN Products p ON oi.ProductID = p.ProductID
        LEFT JOIN ProductSizes ps ON oi.SizeID = ps.SizeID
        WHERE oi.OrderID = {orderId}";

            return db.ExecuteQueryDataSet(query, CommandType.Text);
        }
    }
}


//using CoffeeShopManagement.DB;
//using CoffeeShopManagement.Models.DTO;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using CoffeeShopManagement.DB;
//using CoffeeShopManagement.Models.DTO;
//using CoffeeShopManagement.Patterns.Decorator;
//namespace CoffeeShopManagement.BS.Order
//{
//    public class BSOrder
//    {
//        private DBMain db = null;

//        public BSOrder()
//        {
//            db = new DBMain();
//        }

//        public DataTable GetCategories()
//        {
//            string sql = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY SortOrder";
//            return db.GetDataTable(sql);
//        }

//        public DataTable GetProductsByCategory(int categoryId)
//        {
//            string sql = $"SELECT ProductID, ProductCode, ProductName, BasePrice, Description FROM Products WHERE CategoryID = {categoryId} AND IsAvailable = 1 ORDER BY ProductName";
//            return db.GetDataTable(sql);
//        }

//        public DataTable GetSizesByProduct(int productId)
//        {
//            string sql = $"SELECT SizeID, SizeName, PriceAdjustment FROM ProductSizes WHERE ProductID = {productId} AND IsActive = 1";
//            return db.GetDataTable(sql);
//        }

//        public DataTable GetAllAddOns()
//        {
//            string sql = "SELECT AddOnID, AddOnName, AddOnType, Price FROM AddOns WHERE IsActive = 1 AND StockQuantity > 0";
//            return db.GetDataTable(sql);
//        }

//        public DataTable GetAddOnsByType(string addOnType)
//        {
//            string sql = $"SELECT AddOnID, AddOnName, AddOnType, Price FROM AddOns WHERE AddOnType = '{addOnType}' AND IsActive = 1 AND StockQuantity > 0";
//            return db.GetDataTable(sql);
//        }
//        public DataTable GetDataTable(string sql)
//        {
//            return db.GetDataTable(sql);
//        }
//        public decimal GetProductBasePrice(int productId)
//        {
//            string sql = $"SELECT BasePrice FROM Products WHERE ProductID = {productId}";
//            object result = db.ExecuteScalar(sql);
//            return result == null ? 0 : Convert.ToDecimal(result);
//        }

//        public int SaveOrder(int cashierId, decimal subtotal, List<CartItem> cart, ref string error)
//        {
//            string orderCode = $"ORD{DateTime.Now:yyyyMMddHHmmss}";

//            string sqlOrder = @"INSERT INTO Orders (OrderCode, CashierID, OrderDate, Status, Subtotal, TotalAmount, CreatedAt, UpdatedAt)
//                                VALUES (@OrderCode, @CashierId, GETDATE(), 'Ordered', @Subtotal, @TotalAmount, GETDATE(), GETDATE());
//                                SELECT SCOPE_IDENTITY();";

//            SqlParameter[] orderParams = {
//                new SqlParameter("@OrderCode", orderCode),
//                new SqlParameter("@CashierId", cashierId),
//                new SqlParameter("@Subtotal", subtotal),
//                new SqlParameter("@TotalAmount", subtotal)
//            };

//            int orderId = Convert.ToInt32(db.ExecuteScalar(sqlOrder, orderParams));

//            foreach (var item in cart)
//            {
//                string sqlItem = @"INSERT INTO OrderItems (OrderID, ProductID, SizeID, Quantity, UnitPrice, TotalPrice, CustomizationNote)
//                                   VALUES (@OrderId, @ProductId, @SizeId, @Quantity, @UnitPrice, @TotalPrice, @Note);
//                                   SELECT SCOPE_IDENTITY();";

//                SqlParameter[] itemParams = {
//                    new SqlParameter("@OrderId", orderId),
//                    new SqlParameter("@ProductId", item.ProductId),
//                    new SqlParameter("@SizeId", (object)item.SizeId ?? DBNull.Value),
//                    new SqlParameter("@Quantity", item.Quantity),
//                    new SqlParameter("@UnitPrice", item.UnitPrice),
//                    new SqlParameter("@TotalPrice", item.TotalPrice),
//                    new SqlParameter("@Note", (object)item.Note ?? DBNull.Value)
//                };

//                int orderItemId = Convert.ToInt32(db.ExecuteScalar(sqlItem, itemParams));

//                foreach (var addOn in item.AddOns)
//                {
//                    string sqlAddOn = @"INSERT INTO OrderItemAddOns (OrderItemID, AddOnID, AddOnPrice, Quantity)
//                                        VALUES (@OrderItemId, @AddOnId, @AddOnPrice, @Quantity)";

//                    SqlParameter[] addOnParams = {
//                        new SqlParameter("@OrderItemId", orderItemId),
//                        new SqlParameter("@AddOnId", addOn.AddOnId),
//                        new SqlParameter("@AddOnPrice", addOn.Price),
//                        new SqlParameter("@Quantity", addOn.Quantity)
//                    };
//                    db.ExecuteNonQuery(sqlAddOn, addOnParams);
//                }
//            }


//            return orderId;
//        }
//    }
//}
