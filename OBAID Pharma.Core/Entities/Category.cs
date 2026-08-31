using System;
using System.Collections.Generic;
using System.Text;

namespace OBAID_Pharma.Core.Entities
{
    // OBAID Pharma.Core/Entities/Category.cs
    public class Category
    {
        public int Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
