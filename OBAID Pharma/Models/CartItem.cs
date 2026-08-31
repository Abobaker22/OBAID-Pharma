namespace OBAID_Pharma.Web.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public decimal PricePerPackage { get; set; }
        public int PackageQuantity { get; set; }
        public decimal Subtotal => PricePerPackage * PackageQuantity;
    }
}
