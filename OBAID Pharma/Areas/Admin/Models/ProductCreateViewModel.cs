using System.ComponentModel.DataAnnotations;

namespace OBAID_Pharma.Areas.Admin.Models
{
    /// <summary>
    /// View model for Product Create form. Only contains fields that should be submitted by the form.
    /// ImageUrl is NOT included here because it's set server-side from the uploaded file.
    /// Navigation properties are NOT included; CategoryId is the actual foreign key value.
    /// </summary>
    public class ProductCreateViewModel
    {
        [Required]
        public string NameEn { get; set; }

        public string? DescriptionEn { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public IFormFile ImageFile { get; set; }
    }
}
