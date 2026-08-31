using System;
using System.Collections.Generic;
using System.Text;

namespace OBAID_Pharma.Core.Entities
{
    public class Pharmacy
    {
        public int Id { get; set; }
        public string PharmacyName { get; set; }
        public string ContactPersonName { get; set; }
        public string LicenseNumber { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
