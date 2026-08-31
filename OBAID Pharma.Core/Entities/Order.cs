using System;
using System.Collections.Generic;
using System.Text;

namespace OBAID_Pharma.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int PharmacyId { get; set; }
        public Pharmacy Pharmacy { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public string ShippingAddress { get; set; }
    }

    public enum OrderStatus { Pending, SentToAmazon, Shipped, Delivered }
}

