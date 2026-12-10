using System;
using System.Collections.Generic;

namespace BikeStore
{
    public class OrderItem
    {
        public string Article { get; set; }
        public int Quantity { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public string PickupAddress { get; set; }
        public int UserId { get; set; }
        public string CustomerName { get; set; }
        public int PickupCode { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string Articles { get; set; }
    }
}