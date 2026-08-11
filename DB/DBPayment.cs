using CoffeeShopManagement.Models.DTO;
using System.Collections.Generic;
using System;
using System.Data;
using System.Data.SqlClient;

namespace CoffeeShopManagement.DB
{
    /// <summary>
    /// Data-access layer for the payment / promotion screen.
    /// Only reads data — no writes required by the Strategy demo.
    /// </summary>
    public class DBPayment
    {
        private readonly DBMain _db = new DBMain();

        /// <summary>
        /// Returns all active promotions ordered by PromotionID.
        /// </summary>
        public DataSet GetActivePromotions()
        {
            string sql = @"
                SELECT PromotionID, PromotionCode, PromotionName,
                       DiscountType, DiscountValue, MinOrderAmount,
                       StartDate, EndDate, IsActive
                FROM   Promotions
                WHERE  IsActive = 1
                ORDER  BY PromotionID";

            return _db.ExecuteQueryDataSet(sql, CommandType.Text);
        }

        /// <summary>
        /// Saves a completed payment record and returns the new PaymentID.
        /// Returns -1 on failure.
        /// </summary>
        public int SavePayment(int orderID, string paymentMethod, decimal paymentAmount,
                       string paymentStatus, string reference)
        {
            string sql = @"
        INSERT INTO Payments (
            OrderID,
            PaymentMethod,
            PaymentAmount,
            PaymentDate,
            PaymentStatus,
            TransactionCode
        )
        OUTPUT INSERTED.PaymentID
        VALUES (
            @OrderID,
            @PaymentMethod,
            @PaymentAmount,
            GETDATE(),
            @PaymentStatus,
            @TransactionCode
        )";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@OrderID", orderID),
        new SqlParameter("@PaymentMethod", paymentMethod),
        new SqlParameter("@PaymentAmount", paymentAmount),
        new SqlParameter("@PaymentStatus", paymentStatus),
        new SqlParameter("@TransactionCode", (object)reference ?? DBNull.Value)
            };

            object result = _db.ExecuteScalar(sql, CommandType.Text, parameters);

            if (result != null && int.TryParse(result.ToString(), out int id))
                return id;

            return -1;
        }
        public DataRow GetLatestOrder()
        {
            string sql = @"
        SELECT TOP 1 *
        FROM Orders
        WHERE Status = 'Ordered'
        ORDER BY OrderID DESC";

            var ds = _db.ExecuteQueryDataSet(sql, CommandType.Text);

            if (ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0].Rows[0];

            return null;
        }

        public List<OrderItemViewModel> GetOrderItems(int orderId)
        {
            string sql = @"
        SELECT 
            p.ProductName,
            ps.SizeName,
            oi.Quantity,
            oi.UnitPrice,
            oi.TotalPrice,
            ISNULL(STRING_AGG(a.AddOnName + ' x' + CAST(oia.Quantity AS NVARCHAR), ', '), '') AS AddOns
        FROM OrderItems oi
        JOIN Products p ON oi.ProductID = p.ProductID
        LEFT JOIN ProductSizes ps ON oi.SizeID = ps.SizeID
        LEFT JOIN OrderItemAddOns oia ON oi.OrderItemID = oia.OrderItemID
        LEFT JOIN AddOns a ON oia.AddOnID = a.AddOnID
        WHERE oi.OrderID = @OrderID
        GROUP BY p.ProductName, ps.SizeName, oi.Quantity, oi.UnitPrice, oi.TotalPrice";

            SqlParameter[] parameters =
            {
        new SqlParameter("@OrderID", orderId)
    };

            var ds = _db.ExecuteQueryDataSet(sql, CommandType.Text, parameters);

            List<OrderItemViewModel> list = new List<OrderItemViewModel>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                string desc = row["ProductName"].ToString();

                if (row["SizeName"] != DBNull.Value)
                    desc += $" ({row["SizeName"]})";

                if (!string.IsNullOrEmpty(row["AddOns"].ToString()))
                    desc += $" + {row["AddOns"]}";

                list.Add(new OrderItemViewModel
                {
                    Description = desc,
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                    TotalPrice = Convert.ToDecimal(row["TotalPrice"])
                });
            }

            return list;
        }

        public bool UpdateOrderStatusToPaid(int orderId)
        {
            string sql = @"
        UPDATE Orders
        SET Status = 'Paid',
            UpdatedAt = GETDATE()
        WHERE OrderID = @OrderID";

            SqlParameter[] parameters =
            {
        new SqlParameter("@OrderID", orderId)
    };

            int rows = _db.ExecuteNonQuery(sql, parameters);
            return rows > 0;
        }


    }
}
