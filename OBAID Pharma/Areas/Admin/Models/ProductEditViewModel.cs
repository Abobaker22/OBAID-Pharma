using System.ComponentModel.DataAnnotations;

namespace OBAID_Pharma.Areas.Admin.Models
{
    /// <summary>
    /// View model for Product Edit form. Only contains fields that should be submitted by the form.
    /// ImageUrl is NOT included here; instead, CurrentImageUrl is passed as a hidden field.
    /// If a new image is uploaded, it replaces the old one. Otherwise, the old URL is preserved.
    /// Navigation properties are NOT included; CategoryId is the actual foreign key value.
    /// </summary>
    public class ProductEditViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string NameEn { get; set; }

        public string? DescriptionEn { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // Optional: only required if user chooses to upload a new image
        public IFormFile? ImageFile { get; set; }

        // Preserves the current image URL if no new file is uploaded
        public string? CurrentImageUrl { get; set; }
    }
}
