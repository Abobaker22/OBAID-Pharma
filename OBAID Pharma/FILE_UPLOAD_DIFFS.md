# Exact Diffs: File Upload & Form Simplification

## File 1: Product.cs (Entity)

```diff
- [Required]
- public decimal PricePerPackage { get; set; }
- 
- [Required]
- public int UnitsPerPackage { get; set; }
- 
- [Required]
- public string PackageDescriptionEn { get; set; }
- 
- // Arabic package description kept for backward compatibility but no longer required by admin forms
- public string? PackageDescriptionAr { get; set; }
- 
- [Required]
- public int PackagesInStock { get; set; }

+ // Price, stock, and package info optional for now (will be added later with ordering feature)
+ // Default to 0 to avoid nulls in display logic
+ public decimal PricePerPackage { get; set; } = 0;
+ 
+ public int UnitsPerPackage { get; set; } = 0;
+ 
+ // Package description optional (set during ordering feature implementation)
+ public string? PackageDescriptionEn { get; set; }
+ 
+ // Arabic package description kept for backward compatibility but no longer required by admin forms
+ public string? PackageDescriptionAr { get; set; }
+ 
+ // Stock info optional for now (will be added later with ordering feature)
+ // Default to 0 to avoid nulls in display logic
+ public int PackagesInStock { get; set; } = 0;
```

---

## File 2: Create.cshtml

```diff
- <form asp-action="Create" method="post">
+ <form asp-action="Create" method="post" enctype="multipart/form-data">
      <div asp-validation-summary="ModelOnly" class="text-danger"></div>

-     <!-- English Name -->
+     <!-- Name -->
      <div class="mb-3">
-         <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم (إنجليزي)" : "Name (English)")</label>
-         <input asp-for="NameEn" class="form-control" required />
+         <label asp-for="NameEn" class="form-label">@(isAr ? "اسم المنتج" : "Product Name")</label>
+         <input asp-for="NameEn" class="form-control" placeholder="@(isAr ? "أدخل اسم المنتج" : "Enter product name")" required />
          <span asp-validation-for="NameEn" class="text-danger"></span>
      </div>

-     <!-- English Description (Optional) -->
+     <!-- Description (Optional) -->
      <div class="mb-3">
-         <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
+         <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
-         <textarea asp-for="DescriptionEn" class="form-control" rows="3"></textarea>
+         <textarea asp-for="DescriptionEn" class="form-control" rows="3" placeholder="@(isAr ? "أدخل وصفاً للمنتج (اختياري)" : "Enter product description (optional)")"></textarea>
          <span asp-validation-for="DescriptionEn" class="text-danger"></span>
      </div>

-     <!-- Price Per Package -->
-     <div class="mb-3">
-         <label asp-for="PricePerPackage" class="form-label">@(isAr ? "السعر لكل عبوة (ج.م)" : "Price per Package (EGP)")</label>
-         <input asp-for="PricePerPackage" type="number" step="0.01" class="form-control" required />
-         <span asp-validation-for="PricePerPackage" class="text-danger"></span>
-     </div>
-
-     <!-- Units Per Package -->
-     <div class="mb-3">
-         <label asp-for="UnitsPerPackage" class="form-label">@(isAr ? "الوحدات لكل عبوة" : "Units per Package")</label>
-         <input asp-for="UnitsPerPackage" type="number" class="form-control" required />
-         <span asp-validation-for="UnitsPerPackage" class="text-danger"></span>
-     </div>
-
-     <!-- Package Description English -->
-     <div class="mb-3">
-         <label asp-for="PackageDescriptionEn" class="form-label">@(isAr ? "وصف العبوة" : "Package Description")</label>
-         <input asp-for="PackageDescriptionEn" class="form-control" placeholder="e.g., Box of 10 tablets" required />
-         <span asp-validation-for="PackageDescriptionEn" class="text-danger"></span>
-     </div>
-
-     <!-- Packages In Stock -->
-     <div class="mb-3">
-         <label asp-for="PackagesInStock" class="form-label">@(isAr ? "العبوات في المخزن" : "Packages in Stock")</label>
-         <input asp-for="PackagesInStock" type="number" class="form-control" required />
-         <span asp-validation-for="PackagesInStock" class="text-danger"></span>
-     </div>
-
-     <!-- Image URL -->
+     <!-- Image Upload -->
      <div class="mb-3">
-         <label asp-for="ImageUrl" class="form-label">@(isAr ? "رابط الصورة" : "Image URL")</label>
-         <input asp-for="ImageUrl" class="form-control" placeholder="https://..." required />
-         <span asp-validation-for="ImageUrl" class="text-danger"></span>
+         <label for="ImageFile" class="form-label">@(isAr ? "صورة المنتج" : "Product Image")</label>
+         <input type="file" id="ImageFile" name="ImageFile" class="form-control" accept="image/*" required />
+         <small class="form-text text-muted">
+             @(isAr ? "الحد الأقصى للحجم: 5 MB. الصيغ المدعومة: JPG, PNG, WEBP" : "Max size: 5 MB. Supported formats: JPG, PNG, WEBP")
+         </small>
+         <span class="text-danger" id="imageError"></span>
      </div>
-
-     <!-- Is Medicine -->
-     <div class="mb-3 form-check">
-         <input asp-for="IsMedicine" type="checkbox" class="form-check-input" />
-         <label asp-for="IsMedicine" class="form-check-label">@(isAr ? "هذا منتج دوائي؟" : "Is this a medicine?")</label>
-         <span asp-validation-for="IsMedicine" class="text-danger"></span>
-     </div>

      <!-- Category -->
      <div class="mb-3">
          <label asp-for="CategoryId" class="form-label">@(isAr ? "الفئة" : "Category")</label>
          <select asp-for="CategoryId" class="form-select" required>
              <option value="">@(isAr ? "-- اختر فئة --" : "-- Select a category --")</option>
              @foreach (var item in (SelectList)ViewData["CategoryId"])
              {
                  <option value="@item.Value">@item.Text</option>
              }
          </select>
          <span asp-validation-for="CategoryId" class="text-danger"></span>
      </div>

      <!-- Buttons -->
      <div class="mb-3">
          <button type="submit" class="btn btn-success">
-             @(isAr ? "إنشاء" : "Create")
+             @(isAr ? "إنشاء المنتج" : "Create Product")
          </button>
          <a asp-action="Index" class="btn btn-secondary">
              @(isAr ? "إلغاء" : "Cancel")
          </a>
      </div>
  </form>
  </div>
  </div>

+ @section Scripts {
+     @{
+         await Html.RenderPartialAsync("_ValidationScriptsPartial");
+     }
+     <script>
+         // Client-side image validation
+         document.getElementById('ImageFile').addEventListener('change', function(e) {
+             const file = e.target.files[0];
+             const errorDiv = document.getElementById('imageError');
+             const maxSize = 5 * 1024 * 1024; // 5 MB
+             const allowedExtensions = ['jpg', 'jpeg', 'png', 'webp'];
+             
+             if (file) {
+                 // Check file size
+                 if (file.size > maxSize) {
+                     errorDiv.textContent = '@(isAr ? "حجم الملف يتجاوز 5 MB" : "File size exceeds 5 MB")';
+                     e.target.value = '';
+                     return;
+                 }
+                 
+                 // Check file extension
+                 const ext = file.name.split('.').pop().toLowerCase();
+                 if (!allowedExtensions.includes(ext)) {
+                     errorDiv.textContent = '@(isAr ? "صيغة الملف غير مدعومة. استخدم JPG أو PNG أو WEBP" : "File format not supported. Use JPG, PNG or WEBP")';
+                     e.target.value = '';
+                     return;
+                 }
+                 
+                 errorDiv.textContent = '';
+             }
+         });
+     </script>
+ }
```

---

## File 3: Edit.cshtml

```diff
- <form asp-action="Edit" method="post">
+ <form asp-action="Edit" method="post" enctype="multipart/form-data">
      <div asp-validation-summary="ModelOnly" class="text-danger"></div>

      <input type="hidden" asp-for="Id" />
+     <input type="hidden" name="CurrentImageUrl" value="@Model.ImageUrl" />

-     <!-- English Name -->
+     <!-- Name -->
      <div class="mb-3">
-         <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم (إنجليزي)" : "Name (English)")</label>
+         <label asp-for="NameEn" class="form-label">@(isAr ? "اسم المنتج" : "Product Name")</label>
          <input asp-for="NameEn" class="form-control" required />
          <span asp-validation-for="NameEn" class="text-danger"></span>
      </div>

-     <!-- English Description (Optional) -->
+     <!-- Description (Optional) -->
      <div class="mb-3">
-         <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
+         <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
-         <textarea asp-for="DescriptionEn" class="form-control" rows="3"></textarea>
+         <textarea asp-for="DescriptionEn" class="form-control" rows="3" placeholder="@(isAr ? "أدخل وصفاً للمنتج (اختياري)" : "Enter product description (optional)")"></textarea>
          <span asp-validation-for="DescriptionEn" class="text-danger"></span>
      </div>

-     <!-- Price Per Package -->
-     <div class="mb-3">
-         <label asp-for="PricePerPackage" class="form-label">...</label>
-         <input asp-for="PricePerPackage" type="number" step="0.01" class="form-control" required />
-         <span asp-validation-for="PricePerPackage" class="text-danger"></span>
-     </div>
-
-     <!-- Units Per Package -->
-     <div class="mb-3">
-         <label asp-for="UnitsPerPackage" class="form-label">...</label>
-         <input asp-for="UnitsPerPackage" type="number" class="form-control" required />
-         <span asp-validation-for="UnitsPerPackage" class="text-danger"></span>
-     </div>
-
-     <!-- Package Description English -->
-     <div class="mb-3">
-         <label asp-for="PackageDescriptionEn" class="form-label">...</label>
-         <input asp-for="PackageDescriptionEn" class="form-control" required />
-         <span asp-validation-for="PackageDescriptionEn" class="text-danger"></span>
-     </div>
-
-     <!-- Packages In Stock -->
-     <div class="mb-3">
-         <label asp-for="PackagesInStock" class="form-label">...</label>
-         <input asp-for="PackagesInStock" type="number" class="form-control" required />
-         <span asp-validation-for="PackagesInStock" class="text-danger"></span>
-     </div>
-
-     <!-- Image URL -->
+     <!-- Current Image Preview -->
+     @if (!string.IsNullOrEmpty(Model.ImageUrl))
+     {
+         <div class="mb-3">
+             <label class="form-label">@(isAr ? "الصورة الحالية" : "Current Image")</label>
+             <div class="mb-2">
+                 <img src="@Model.ImageUrl" alt="@Model.NameEn" style="max-width: 200px; max-height: 200px; border-radius: 8px;" />
+             </div>
+         </div>
+     }
+
+     <!-- Image Upload (Optional) -->
      <div class="mb-3">
-         <label asp-for="ImageUrl" class="form-label">...</label>
-         <input asp-for="ImageUrl" class="form-control" required />
-         <span asp-validation-for="ImageUrl" class="text-danger"></span>
+         <label for="ImageFile" class="form-label">@(isAr ? "صورة جديدة (اختياري)" : "New Image (Optional)")</label>
+         <input type="file" id="ImageFile" name="ImageFile" class="form-control" accept="image/*" />
+         <small class="form-text text-muted">
+             @(isAr ? "اترك الحقل فارغاً للاحتفاظ بالصورة الحالية. الحد الأقصى للحجم: 5 MB. الصيغ المدعومة: JPG, PNG, WEBP" : "Leave empty to keep current image. Max size: 5 MB. Supported formats: JPG, PNG, WEBP")
+         </small>
+         <span class="text-danger" id="imageError"></span>
      </div>
-
-     <!-- Is Medicine -->
-     <div class="mb-3 form-check">
-         <input asp-for="IsMedicine" type="checkbox" class="form-check-input" />
-         <label asp-for="IsMedicine" class="form-check-label">...</label>
-         <span asp-validation-for="IsMedicine" class="text-danger"></span>
-     </div>

      <!-- Category -->
      <div class="mb-3">
          <label asp-for="CategoryId" class="form-label">@(isAr ? "الفئة" : "Category")</label>
          <select asp-for="CategoryId" class="form-select" required>
              <option value="">@(isAr ? "-- اختر فئة --" : "-- Select a category --")</option>
              @foreach (var item in (SelectList)ViewData["CategoryId"])
              {
                  <option value="@item.Value" selected="@(item.Value == Model.CategoryId.ToString())">@item.Text</option>
              }
          </select>
          <span asp-validation-for="CategoryId" class="text-danger"></span>
      </div>

      <!-- Buttons -->
      <div class="mb-3">
          <button type="submit" class="btn btn-success">
              @(isAr ? "حفظ التغييرات" : "Save Changes")
          </button>
          <a asp-action="Index" class="btn btn-secondary">
              @(isAr ? "إلغاء" : "Cancel")
          </a>
      </div>
  </form>
  </div>
  </div>

+ @section Scripts {
+     @{
+         await Html.RenderPartialAsync("_ValidationScriptsPartial");
+     }
+     <script>
+         // Client-side image validation (same as Create)
+         document.getElementById('ImageFile').addEventListener('change', function(e) {
+             // ... validation code ...
+         });
+     </script>
+ }
```

---

## File 4: ProductsController.cs

### Constructor Changes
```diff
  public class ProductsController : Controller
  {
      private readonly AppDbContext _context;
+     private readonly IWebHostEnvironment _webHostEnvironment;

-     public ProductsController(AppDbContext context)
+     public ProductsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
      {
          _context = context;
+         _webHostEnvironment = webHostEnvironment;
      }
```

### Create POST Action
```diff
  [HttpPost]
  [ValidateAntiForgeryToken]
- public async Task<IActionResult> Create([Bind("NameEn,DescriptionEn,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
+ public async Task<IActionResult> Create([Bind("NameEn,DescriptionEn,CategoryId")] Product product, IFormFile imageFile)
  {
+     if (imageFile == null || imageFile.Length == 0)
+     {
+         ModelState.AddModelError("imageFile", "Product image is required.");
+     }
+     else
+     {
+         var validationResult = ValidateImageFile(imageFile);
+         if (!validationResult.IsValid)
+         {
+             ModelState.AddModelError("imageFile", validationResult.ErrorMessage);
+         }
+     }
-     if (ModelState.IsValid)
+     if (ModelState.IsValid && imageFile != null)
      {
+         try
+         {
+             var imagePath = await SaveImageFile(imageFile);
+             product.ImageUrl = imagePath;
+
              _context.Add(product);
              await _context.SaveChangesAsync();
              return RedirectToAction(nameof(Index));
+         }
+         catch (Exception ex)
+         {
+             ModelState.AddModelError("", "An error occurred while uploading the image: " + ex.Message);
+         }
      }
  }
```

### Edit POST Action
```diff
  [HttpPost]
  [ValidateAntiForgeryToken]
- public async Task<IActionResult> Edit(int id, [Bind("Id,NameEn,DescriptionEn,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
+ public async Task<IActionResult> Edit(int id, [Bind("Id,NameEn,DescriptionEn,CategoryId")] Product product, IFormFile imageFile, string currentImageUrl)
  {
      if (id != product.Id)
      {
          return NotFound();
      }

+     if (imageFile != null && imageFile.Length > 0)
+     {
+         var validationResult = ValidateImageFile(imageFile);
+         if (!validationResult.IsValid)
+         {
+             ModelState.AddModelError("imageFile", validationResult.ErrorMessage);
+         }
+     }

      if (ModelState.IsValid)
      {
          try
          {
+             if (imageFile != null && imageFile.Length > 0)
+             {
+                 if (!string.IsNullOrEmpty(currentImageUrl))
+                 {
+                     await DeleteImageFile(currentImageUrl);
+                 }
+
+                 var imagePath = await SaveImageFile(imageFile);
+                 product.ImageUrl = imagePath;
+             }
+             else
+             {
+                 product.ImageUrl = currentImageUrl;
+             }
+
              _context.Update(product);
              await _context.SaveChangesAsync();
              return RedirectToAction(nameof(Index));
          }
+         catch (Exception ex)
+         {
+             ModelState.AddModelError("", "An error occurred: " + ex.Message);
+         }
      }
  }
```

### Delete Action
```diff
  [HttpPost, ActionName("Delete")]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed(int id)
  {
      var product = await _context.Products.FindAsync(id);
      if (product != null)
      {
+         // Delete associated image file
+         if (!string.IsNullOrEmpty(product.ImageUrl))
+         {
+             await DeleteImageFile(product.ImageUrl);
+         }
+
          _context.Products.Remove(product);
          await _context.SaveChangesAsync();
      }

      return RedirectToAction(nameof(Index));
  }
```

### New Helper Methods
```diff
+ /// <summary>
+ /// Validates image file for size and extension.
+ /// </summary>
+ private (bool IsValid, string ErrorMessage) ValidateImageFile(IFormFile file)
+ {
+     const long maxFileSize = 5 * 1024 * 1024; // 5 MB
+     var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
+
+     if (file.Length > maxFileSize)
+         return (false, "File size cannot exceed 5 MB.");
+
+     var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
+     if (!allowedExtensions.Contains(extension))
+         return (false, "Only JPG, PNG, and WEBP images are allowed.");
+
+     return (true, "");
+ }
+
+ /// <summary>
+ /// Saves uploaded image file to wwwroot/uploads/products/.
+ /// </summary>
+ private async Task<string> SaveImageFile(IFormFile file)
+ {
+     var uploadsPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "products");
+     Directory.CreateDirectory(uploadsPath);
+
+     var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
+     var filePath = Path.Combine(uploadsPath, fileName);
+
+     using (var stream = new FileStream(filePath, FileMode.Create))
+     {
+         await file.CopyToAsync(stream);
+     }
+
+     return $"/uploads/products/{fileName}";
+ }
+
+ /// <summary>
+ /// Deletes image file from wwwroot/uploads/products/.
+ /// </summary>
+ private async Task DeleteImageFile(string relativeImagePath)
+ {
+     if (string.IsNullOrEmpty(relativeImagePath))
+         return;
+
+     try
+     {
+         var relativePath = relativeImagePath.TrimStart('/');
+         var filePath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);
+
+         if (System.IO.File.Exists(filePath))
+         {
+             System.IO.File.Delete(filePath);
+         }
+     }
+     catch (Exception ex)
+     {
+         Console.WriteLine($"Error deleting image file: {ex.Message}");
+     }
+ }
```

---

## Summary of Changes

| File | Lines Changed | Key Changes |
|------|---|---|
| Product.cs | ~20 | Remove [Required], add defaults (= 0), make package fields nullable |
| Create.cshtml | ~80 | Remove 5+ fields, add file upload, add enctype, add client validation |
| Edit.cshtml | ~90 | Remove 5+ fields, add file upload (optional), add image preview, add enctype |
| ProductsController.cs | ~150 | Add IWebHostEnvironment, update [Bind], add file handling, add 3 helper methods |

**Total Changes**: ~340 lines across 4 files  
**Build Status**: ✅ 0 errors

---

**Generated**: 2026-08-31
