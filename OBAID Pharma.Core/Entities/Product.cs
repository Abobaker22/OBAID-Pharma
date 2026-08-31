using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OBAID_Pharma.Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        public string NameEn { get; set; }
        
        public string? NameAr { get; set; }
        
        public string? DescriptionEn { get; set; }
        
        public string? DescriptionAr { get; set; }
        
        // Price, stock, and package info optional for now (will be added later with ordering feature)
        // Default to 0 to avoid nulls in display logic
        public decimal PricePerPackage { get; set; } = 0;
        
        public int UnitsPerPackage { get; set; } = 0;
        
        public string? PackageDescriptionEn { get; set; }
        
        public string? PackageDescriptionAr { get; set; }
        
        public int PackagesInStock { get; set; } = 0;
        
        // ImageUrl is set server-side from uploaded file, not form-bound
        public string? ImageUrl { get; set; }
        
        public bool IsMedicine { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        // Navigation property - set by EF Core, not form-bound
        public Category Category { get; set; }
    }
}
