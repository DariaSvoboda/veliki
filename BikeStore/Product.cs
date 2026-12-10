using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeStore
{
    public class Product
    {
        public string Article { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }
        public int StockQuantity { get; set; }
        public int Discount { get; set; }
        public string Photo { get; set; }

        public decimal FinalPrice => Math.Round(Price * (100 - Discount) / 100m, 2);
        public bool HasDiscount => Discount > 0;
        public bool IsOutOfStock => StockQuantity == 0;
        public bool IsBigDiscount => Discount > 15;
    }
}