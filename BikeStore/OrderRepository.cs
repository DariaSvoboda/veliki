using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;   using System.Linq;

namespace BikeStore
{
    public static class OrderRepository
    {
        private const string SelectSql = @"
SELECT o.OrderID, o.OrderDate, o.DeliveryDate, o.PickupPointID, o.UserID, o.PickupCode, o.StatusID,
       s.StatusName, u.FullName,
       CAST(p.PostalCode AS nvarchar(10)) + ', ' + p.City + ', ' + p.Street + ', ' + p.HouseNumber AS PickupAddress
FROM Orders o
INNER JOIN OrderStatuses s ON s.StatusID = o.StatusID
INNER JOIN Users u ON u.UserID = o.UserID
INNER JOIN PickupPoints p ON p.PickupPointID = o.PickupPointID";

        public static List<Order> GetAll()
        {
            List<Order> orders = ReadOrders(SelectSql + " ORDER BY o.OrderDate DESC, o.OrderID DESC;");

                        Dictionary<int, List<OrderItem>> itemsByOrder = new Dictionary<int, List<OrderItem>>();

            foreach (DataRow row in Db.Query("SELECT OrderID, Article, Quantity FROM OrderItems ORDER BY Article;").Rows)
            {
                int orderId = Convert.ToInt32(row["OrderID"]);

                if (!itemsByOrder.ContainsKey(orderId))
                {
                    itemsByOrder[orderId] = new List<OrderItem>();
                }

                itemsByOrder[orderId].Add(new OrderItem
                {
                    Article = row["Article"].ToString(),
                    Quantity = Convert.ToInt32(row["Quantity"])
                });
            }

            foreach (Order order in orders)
            {
                if (itemsByOrder.ContainsKey(order.OrderId))
                {
                    order.Items = itemsByOrder[order.OrderId];
                }

                order.Articles = BuildArticlesText(order.Items);
            }

            return orders;
        }

        public static Order GetById(int orderId)
        {
            List<Order> orders = ReadOrders(SelectSql + " WHERE o.OrderID = @orderId;", Db.Param("@orderId", orderId));

            if (orders.Count == 0)
            {
                return null;
            }

            Order order = orders[0];

            foreach (DataRow row in Db.Query(
                "SELECT Article, Quantity FROM OrderItems WHERE OrderID = @orderId ORDER BY Article;",
                Db.Param("@orderId", orderId)).Rows)
            {
                order.Items.Add(new OrderItem
                {
                    Article = row["Article"].ToString(),
                    Quantity = Convert.ToInt32(row["Quantity"])
                });
            }

            order.Articles = BuildArticlesText(order.Items);
            return order;
        }

        public static DataTable GetStatuses()
        {
            return Db.Query("SELECT StatusID, StatusName FROM OrderStatuses ORDER BY StatusID;");
        }

        public static DataTable GetPickupPoints()
        {
            const string sql = @"
SELECT PickupPointID,
       CAST(PostalCode AS nvarchar(10)) + ', ' + City + ', ' + Street + ', ' + HouseNumber AS Address
FROM PickupPoints
ORDER BY PostalCode;";

            return Db.Query(sql);
        }

        public static DataTable GetUsers()
        {
            return Db.Query("SELECT UserID, FullName FROM Users ORDER BY FullName;");
        }

        public static DataTable GetArticles()
        {
            return Db.Query("SELECT Article, Article + N' — ' + ProductName AS DisplayText FROM Products ORDER BY Article;");
        }

        public static int GetNextPickupCode()
        {
            return Convert.ToInt32(Db.Scalar("SELECT ISNULL(MAX(PickupCode), 900) + 1 FROM Orders;"));
        }

                public static int Save(Order order, List<OrderItem> items)
        {
            using (SqlConnection connection = Db.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    int orderId = order.OrderId;

                    if (orderId == 0)
                    {
                        orderId = GetNextOrderId(connection, transaction);

                        const string insertSql = @"
INSERT INTO Orders (OrderID, OrderDate, DeliveryDate, PickupPointID, UserID, PickupCode, StatusID)
VALUES (@orderId, @orderDate, @deliveryDate, @pickupPointId, @userId, @pickupCode, @statusId);";

                        using (SqlCommand command = new SqlCommand(insertSql, connection, transaction))
                        {
                            AddOrderParameters(command, order, orderId);
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        const string updateSql = @"
UPDATE Orders
SET OrderDate = @orderDate, DeliveryDate = @deliveryDate, PickupPointID = @pickupPointId,
    UserID = @userId, PickupCode = @pickupCode, StatusID = @statusId
WHERE OrderID = @orderId;";

                        using (SqlCommand command = new SqlCommand(updateSql, connection, transaction))
                        {
                            AddOrderParameters(command, order, orderId);
                            command.ExecuteNonQuery();
                        }

                        ExecuteInTransaction(connection, transaction, "DELETE FROM OrderItems WHERE OrderID = @orderId;", orderId);
                    }

                    foreach (OrderItem item in items)
                    {
                        const string insertItemSql = @"
INSERT INTO OrderItems (OrderID, Article, Quantity) VALUES (@orderId, @article, @quantity);";

                        using (SqlCommand command = new SqlCommand(insertItemSql, connection, transaction))
                        {
                            command.Parameters.Add(Db.Param("@orderId", orderId));
                            command.Parameters.Add(Db.Param("@article", item.Article));
                            command.Parameters.Add(Db.Param("@quantity", item.Quantity));
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return orderId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public static void Delete(int orderId)
        {
            using (SqlConnection connection = Db.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                                        ExecuteInTransaction(connection, transaction, "DELETE FROM OrderItems WHERE OrderID = @orderId;", orderId);
                    ExecuteInTransaction(connection, transaction, "DELETE FROM Orders WHERE OrderID = @orderId;", orderId);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private static List<Order> ReadOrders(string sql, params SqlParameter[] parameters)
        {
            List<Order> orders = new List<Order>();

            foreach (DataRow row in Db.Query(sql, parameters).Rows)
            {
                orders.Add(MapOrder(row));
            }

            return orders;
        }

        private static Order MapOrder(DataRow row)
        {
            return new Order
            {
                OrderId = Convert.ToInt32(row["OrderID"]),
                OrderDate = Convert.ToDateTime(row["OrderDate"]),
                DeliveryDate = Convert.ToDateTime(row["DeliveryDate"]),
                PickupPointId = Convert.ToInt32(row["PickupPointID"]),
                PickupAddress = row["PickupAddress"].ToString(),
                UserId = Convert.ToInt32(row["UserID"]),
                CustomerName = row["FullName"].ToString(),
                PickupCode = Convert.ToInt32(row["PickupCode"]),
                StatusId = Convert.ToInt32(row["StatusID"]),
                StatusName = row["StatusName"].ToString()
            };
        }

        private static string BuildArticlesText(List<OrderItem> items)
        {
            if (items.Count == 0)
            {
                return "состав не задан";
            }

            return string.Join(", ", items.Select(item => item.Article + " (" + item.Quantity + " шт.)"));
        }

        private static int GetNextOrderId(SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand command = new SqlCommand("SELECT ISNULL(MAX(OrderID), 0) + 1 FROM Orders;", connection, transaction))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void AddOrderParameters(SqlCommand command, Order order, int orderId)
        {
            command.Parameters.Add(Db.Param("@orderId", orderId));
            command.Parameters.Add(Db.Param("@orderDate", order.OrderDate.Date));
            command.Parameters.Add(Db.Param("@deliveryDate", order.DeliveryDate.Date));
            command.Parameters.Add(Db.Param("@pickupPointId", order.PickupPointId));
            command.Parameters.Add(Db.Param("@userId", order.UserId));
            command.Parameters.Add(Db.Param("@pickupCode", order.PickupCode));
            command.Parameters.Add(Db.Param("@statusId", order.StatusId));
        }

        private static void ExecuteInTransaction(SqlConnection connection, SqlTransaction transaction, string sql, int orderId)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.Add(Db.Param("@orderId", orderId));
                command.ExecuteNonQuery();
            }
        }
    }
}