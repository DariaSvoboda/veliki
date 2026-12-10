using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;   using System.Text.RegularExpressions;

namespace BikeStore
{
    public static class ProductRepository
    {
        private const string SelectSql = @"
SELECT p.Article, p.ProductName, p.Unit, p.Price, p.Discount, p.StockQuantity,
       p.Description, p.Photo, c.CategoryName, m.ManufacturerName, s.
FROM Products p
INNER JOIN Categories c ON c.CategoryID = p.CategoryID
INNER JOIN Manufacturers m ON m.ManufacturerID = p.ManufacturerID
INNER JOIN Suppliers s ON s.SupplierID = p.SupplierID";

        public static List<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            foreach (DataRow row in Db.Query(SelectSql + " ORDER BY p.ProductName;").Rows)
            {
                products.Add(MapProduct(row));
            }

            return products;
        }

        public static Product GetByArticle(string article)
        {
            DataTable table = Db.Query(SelectSql + " WHERE p.Article = @article;", Db.Param("@article", article));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            return MapProduct(table.Rows[0]);
        }

        private static Product MapProduct(DataRow row)
        {
            return new Product
            {
                Article = row["Article"].ToString(),
                ProductName = row["ProductName"].ToString(),
                Unit = row["Unit"].ToString(),
                Price = Convert.ToDecimal(row["Price"]),
                Discount = Convert.ToInt32(row["Discount"]),
                StockQuantity = Convert.ToInt32(row["StockQuantity"]),
                Description = row["Description"].ToString(),
                Photo = row["Photo"] == DBNull.Value ? null : row["Photo"].ToString(),
                Category = row["CategoryName"].ToString(),
                Manufacturer = row["ManufacturerName"].ToString(),
                Supplier = row[""].ToString()
            };
        }

        public static DataTable GetCategories()
        {
            return Db.Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName;");
        }

        public static DataTable GetManufacturers()
        {
            return Db.Query("SELECT ManufacturerID, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName;");
        }

        public static DataTable GetSuppliers()
        {
            return Db.Query("SELECT SupplierID,  FROM Suppliers ORDER BY ;");
        }

                public static string GenerateArticle()
        {
            int maxNumber = 0;

            foreach (DataRow row in Db.Query("SELECT Article FROM Products;").Rows)
            {
                foreach (Match match in Regex.Matches(row["Article"].ToString(), @"\d+"))
                {
                    int number;
                    if (int.TryParse(match.Value, out number) && number > maxNumber)
                    {
                        maxNumber = number;
                    }
                }
            }

            return (maxNumber + 1).ToString();
        }

        public static void Insert(Product product, int categoryId, int manufacturerId, int supplierId)
        {
            const string sql = @"
INSERT INTO Products (Article, ProductName, Unit, Price, SupplierID, ManufacturerID, CategoryID, Discount, StockQuantity, Description, Photo)
VALUES (@article, @name, @unit, @price, @supplierId, @manufacturerId, @categoryId, @discount, @stock, @description, @photo);";

            Db.Execute(sql, BuildParameters(product, categoryId, manufacturerId, supplierId));
        }

        public static void Update(Product product, int categoryId, int manufacturerId, int supplierId)
        {
            const string sql = @"
UPDATE Products
SET ProductName = @name, Unit = @unit, Price = @price, SupplierID = @supplierId,
    ManufacturerID = @manufacturerId, CategoryID = @categoryId, Discount = @discount,
    StockQuantity = @stock, Description = @description, Photo = @photo
WHERE Article = @article;";

            Db.Execute(sql, BuildParameters(product, categoryId, manufacturerId, supplierId));
        }

        public static bool IsUsedInOrders(string article)
        {
            object result = Db.Scalar("SELECT COUNT(*) FROM OrderItems WHERE Article = @article;", Db.Param("@article", article));
            return Convert.ToInt32(result) > 0;
        }

        public static void Delete(string article)
        {
            Db.Execute("DELETE FROM Products WHERE Article = @article;", Db.Param("@article", article));
        }

        private static SqlParameter[] BuildParameters(Product product, int categoryId, int manufacturerId, int supplierId)
        {
                        SqlParameter priceParameter = new SqlParameter("@price", SqlDbType.Decimal);
            priceParameter.Precision = 10;
            priceParameter.Scale = 2;
            priceParameter.Value = product.Price;

            return new SqlParameter[]
            {
                Db.Param("@article", product.Article),
                Db.Param("@name", product.ProductName),
                Db.Param("@unit", product.Unit),
                priceParameter,
                Db.Param("@supplierId", supplierId),
                Db.Param("@manufacturerId", manufacturerId),
                Db.Param("@categoryId", categoryId),
                Db.Param("@discount", product.Discount),
                Db.Param("@stock", product.StockQuantity),
                Db.Param("@description", product.Description),
                Db.Param("@photo", product.Photo)
            };
        }
    }
}