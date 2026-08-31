using System;
using System.Collections.Generic;
using System.Text;

namespace OBAID_Pharma.Core.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int PackageQuantity { get; set; }
        public decimal PricePerPackage { get; set; }
    }
}
