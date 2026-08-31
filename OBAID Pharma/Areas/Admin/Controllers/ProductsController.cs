using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OBAID_Pharma.Areas.Admin.Models;
using OBAID_Pharma.Core.Entities;
using OBAID_Pharma.Infrastructure.Data;
using System.IO;
using System.Threading.Tasks;

namespace OBAID_Pharma.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AppDbContext context, IWebHostEnvironment webHostEnvironment, ILogger<ProductsController> logger)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        // GET: Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(
                await _context.Categories.ToListAsync(), 
                "Id", 
                "NameEn");
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            _logger.LogInformation("Create POST called with NameEn={NameEn}, CategoryId={CategoryId}, ImageFile={ImageFileName}", 
                model.NameEn, model.CategoryId, model.ImageFile?.FileName ?? "(null)");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid. Errors: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                
                ViewData["CategoryId"] = new SelectList(
                    await _context.Categories.ToListAsync(), 
                    "Id", 
                    "NameEn", 
                    model.CategoryId);
                return View(model);
            }

            try
            {
                _logger.LogInformation("ModelState is valid. Proceeding with file save and product creation");

                // Save image file
                var imagePath = await SaveImageFile(model.ImageFile);
                _logger.LogInformation("Image saved to: {ImagePath}", imagePath);

                // Map view model to Product entity
                var product = new Product
                {
                    NameEn = model.NameEn,
                    DescriptionEn = model.DescriptionEn,
                    CategoryId = model.CategoryId,
                    ImageUrl = imagePath
                };

                _logger.LogInformation("Product entity created with ImageUrl={ImageUrl}", product.ImageUrl);

                _context.Add(product);
                var rowsAffected = await _context.SaveChangesAsync();
                
                _logger.LogInformation("Product created successfully. Rows affected: {RowsAffected}", rowsAffected);
                _logger.LogInformation("Product ID: {ProductId}, Name: {ProductName}, Category: {CategoryId}, ImageUrl: {ImageUrl}", 
                    product.Id, product.NameEn, product.CategoryId, product.ImageUrl);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during product creation");
                ModelState.AddModelError("", "An error occurred while creating the product: " + ex.Message);
            }

            ViewData["CategoryId"] = new SelectList(
                await _context.Categories.ToListAsync(), 
                "Id", 
                "NameEn", 
                model.CategoryId);
            return View(model);
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Map Product entity to view model
            var model = new ProductEditViewModel
            {
                Id = product.Id,
                NameEn = product.NameEn,
                DescriptionEn = product.DescriptionEn,
                CategoryId = product.CategoryId,
                CurrentImageUrl = product.ImageUrl
            };

            ViewData["CategoryId"] = new SelectList(
                await _context.Categories.ToListAsync(), 
                "Id", 
                "NameEn", 
                product.CategoryId);
            return View(model);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductEditViewModel model)
        {
            _logger.LogInformation("Edit POST called with Id={Id}, NameEn={NameEn}, CategoryId={CategoryId}, ImageFile={ImageFileName}, CurrentImageUrl={CurrentImageUrl}", 
                id, model.NameEn, model.CategoryId, model.ImageFile?.FileName ?? "(null)", model.CurrentImageUrl ?? "(null)");

            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState is invalid in Edit. Errors: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                
                ViewData["CategoryId"] = new SelectList(
                    await _context.Categories.ToListAsync(), 
                    "Id", 
                    "NameEn", 
                    model.CategoryId);
                return View(model);
            }

            try
            {
                // Load existing product from database
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                _logger.LogInformation("ModelState is valid in Edit. Proceeding with update");

                // Update fields from view model
                product.NameEn = model.NameEn;
                product.DescriptionEn = model.DescriptionEn;
                product.CategoryId = model.CategoryId;

                // Handle image: if new file provided, replace old one; otherwise keep existing
                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    _logger.LogInformation("New image file provided. Replacing old image");

                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(model.CurrentImageUrl))
                    {
                        _logger.LogInformation("Deleting old image: {OldImageUrl}", model.CurrentImageUrl);
                        await DeleteImageFile(model.CurrentImageUrl);
                    }

                    // Save new image
                    var imagePath = await SaveImageFile(model.ImageFile);
                    _logger.LogInformation("New image saved to: {NewImagePath}", imagePath);
                    product.ImageUrl = imagePath;
                }
                else
                {
                    // Keep existing image
                    _logger.LogInformation("No new image provided. Keeping existing image: {ExistingImageUrl}", model.CurrentImageUrl);
                    product.ImageUrl = model.CurrentImageUrl;
                }

                _context.Update(product);
                var rowsAffected = await _context.SaveChangesAsync();
                
                _logger.LogInformation("Product updated successfully. Rows affected: {RowsAffected}", rowsAffected);
                _logger.LogInformation("Product ID: {ProductId}, Name: {ProductName}, Category: {CategoryId}, ImageUrl: {ImageUrl}", 
                    product.Id, product.NameEn, product.CategoryId, product.ImageUrl);

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                _logger.LogError("Concurrency error during product edit");
                if (!ProductExists(model.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during product edit");
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
            }

            ViewData["CategoryId"] = new SelectList(
                await _context.Categories.ToListAsync(), 
                "Id", 
                "NameEn", 
                model.CategoryId);
            return View(model);
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Delete associated image file
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    _logger.LogInformation("Deleting image file for product {ProductId}: {ImageUrl}", id, product.ImageUrl);
                    await DeleteImageFile(product.ImageUrl);
                }

                _context.Products.Remove(product);
                var rowsAffected = await _context.SaveChangesAsync();
                _logger.LogInformation("Product deleted successfully. Rows affected: {RowsAffected}", rowsAffected);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }

        /// <summary>
        /// Validates image file for size and extension.
        /// </summary>
        private (bool IsValid, string ErrorMessage) ValidateImageFile(IFormFile file)
        {
            const long maxFileSize = 5 * 1024 * 1024; // 5 MB
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (file.Length > maxFileSize)
            {
                return (false, "File size cannot exceed 5 MB.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return (false, "Only JPG, PNG, and WEBP images are allowed.");
            }

            return (true, "");
        }

        /// <summary>
        /// Saves uploaded image file to wwwroot/uploads/products/ and returns the relative path.
        /// </summary>
        private async Task<string> SaveImageFile(IFormFile file)
        {
            var uploadsPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploadsPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/products/{fileName}";
        }

        /// <summary>
        /// Deletes image file from wwwroot/uploads/products/.
        /// </summary>
        private async Task DeleteImageFile(string relativeImagePath)
        {
            if (string.IsNullOrEmpty(relativeImagePath))
                return;

            try
            {
                var relativePath = relativeImagePath.TrimStart('/');
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);

                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image file: {FilePath}", relativeImagePath);
            }
        }
    }
}
