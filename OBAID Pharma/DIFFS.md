# Exact Diffs of All Changes

## File 1: Views/Shared/_LanguageSwitcher.cshtml

```diff
@* Views/Shared/_LanguageSwitcher.cshtml *@
@{
    var currentCulture = System.Globalization.CultureInfo.CurrentUICulture.Name;
}
-<form asp-controller="Culture" asp-action="SetCulture" method="get" class="d-inline">
+<form asp-area="" asp-controller="Culture" asp-action="SetCulture" method="get" class="d-inline">
     <input type="hidden" name="returnUrl" value="@Context.Request.Path" />
     <button type="submit" name="culture" value="en" class="btn btn-sm @(currentCulture == "en" ? "fw-bold" : "")">EN</button>
     <button type="submit" name="culture" value="ar" class="btn btn-sm @(currentCulture == "ar" ? "fw-bold" : "")">AR</button>
</form>
```

---

## File 2: OBAID Pharma.Core/Entities/Product.cs

```diff
 using System;
 using System.Collections.Generic;
+using System.ComponentModel.DataAnnotations;
 using System.Text;

 namespace OBAID_Pharma.Core.Entities
 {
     public class Product
     {
         public int Id { get; set; }
+        
+        [Required]
         public string NameEn { get; set; }
+        
+        // Arabic name kept for backward compatibility but no longer required by admin forms
+        public string? NameAr { get; set; }
+        
+        // English description optional per admin requirements
+        public string? DescriptionEn { get; set; }
+        
+        // Arabic description kept for backward compatibility but no longer required by admin forms
+        public string? DescriptionAr { get; set; }
+        
+        [Required]
         public decimal PricePerPackage { get; set; }
+        
+        [Required]
         public int UnitsPerPackage { get; set; }
+        
+        [Required]
         public string PackageDescriptionEn { get; set; }
+        
+        // Arabic package description kept for backward compatibility but no longer required by admin forms
+        public string? PackageDescriptionAr { get; set; }
+        
+        [Required]
         public int PackagesInStock { get; set; }
+        
+        [Required]
         public string ImageUrl { get; set; }
+        
         public bool IsMedicine { get; set; }   // flags regulated items for later rules
+        
+        [Required]
         public int CategoryId { get; set; }
+        
         public Category Category { get; set; }
     }
 }
```

---

## File 3: Areas/Admin/Views/Products/Create.cshtml

```diff
@using OBAID_Pharma.Core.Entities
@model Product
@{
     var isAr = System.Globalization.CultureInfo.CurrentUICulture.Name == "ar";
     ViewData["Title"] = isAr ? "إضافة منتج جديد" : "Create Product";
 }

 <div dir="@(isAr ? "rtl" : "ltr")">
     <h1>@(isAr ? "إضافة منتج جديد" : "Create Product")</h1>

     <div class="row">
         <div class="col-md-8">
             <form asp-action="Create" method="post">
                 <div asp-validation-summary="ModelOnly" class="text-danger"></div>

                 <!-- English Name -->
                 <div class="mb-3">
-                    <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم (إنجليزي)" : "Name (English)")</label>
+                    <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم" : "Name (English)")</label>
                     <input asp-for="NameEn" class="form-control" required />
                     <span asp-validation-for="NameEn" class="text-danger"></span>
                 </div>

-                <!-- Arabic Name -->
-                <div class="mb-3">
-                    <label asp-for="NameAr" class="form-label">@(isAr ? "الاسم (عربي)" : "Name (Arabic)")</label>
-                    <input asp-for="NameAr" class="form-control" required />
-                    <span asp-validation-for="NameAr" class="text-danger"></span>
-                </div>
-
                 <!-- English Description -->
                 <div class="mb-3">
-                    <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف (إنجليزي)" : "Description (English)")</label>
-                    <textarea asp-for="DescriptionEn" class="form-control" rows="3"></textarea>
+                    <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
+                    <textarea asp-for="DescriptionEn" class="form-control" rows="3"></textarea>
                     <span asp-validation-for="DescriptionEn" class="text-danger"></span>
                 </div>

-                <!-- Arabic Description -->
-                <div class="mb-3">
-                    <label asp-for="DescriptionAr" class="form-label">@(isAr ? "الوصف (عربي)" : "Description (Arabic)")</label>
-                    <textarea asp-for="DescriptionAr" class="form-control" rows="3"></textarea>
-                    <span asp-validation-for="DescriptionAr" class="text-danger"></span>
-                </div>
-
                 <!-- Price Per Package -->
                 <div class="mb-3">
                     <label asp-for="PricePerPackage" class="form-label">@(isAr ? "السعر لكل عبوة (ج.م)" : "Price per Package (EGP)")</label>
                     <input asp-for="PricePerPackage" type="number" step="0.01" class="form-control" required />
                     <span asp-validation-for="PricePerPackage" class="text-danger"></span>
                 </div>

                 <!-- Units Per Package -->
                 <div class="mb-3">
                     <label asp-for="UnitsPerPackage" class="form-label">@(isAr ? "الوحدات لكل عبوة" : "Units per Package")</label>
                     <input asp-for="UnitsPerPackage" type="number" class="form-control" required />
                     <span asp-validation-for="UnitsPerPackage" class="text-danger"></span>
                 </div>

                 <!-- Package Description English -->
                 <div class="mb-3">
-                    <label asp-for="PackageDescriptionEn" class="form-label">@(isAr ? "وصف العبوة (إنجليزي)" : "Package Description (English)")</label>
-                    <input asp-for="PackageDescriptionEn" class="form-control" placeholder="e.g., Box of 10 tablets" />
+                    <label asp-for="PackageDescriptionEn" class="form-label">@(isAr ? "وصف العبوة" : "Package Description")</label>
+                    <input asp-for="PackageDescriptionEn" class="form-control" placeholder="e.g., Box of 10 tablets" required />
                     <span asp-validation-for="PackageDescriptionEn" class="text-danger"></span>
                 </div>

-                <!-- Package Description Arabic -->
-                <div class="mb-3">
-                    <label asp-for="PackageDescriptionAr" class="form-label">@(isAr ? "وصف العبوة (عربي)" : "Package Description (Arabic)")</label>
-                    <input asp-for="PackageDescriptionAr" class="form-control" placeholder="مثال: علبة من 10 أقراص" />
-                    <span asp-validation-for="PackageDescriptionAr" class="text-danger"></span>
-                </div>
-
                 <!-- Packages In Stock -->
                 <div class="mb-3">
                     <label asp-for="PackagesInStock" class="form-label">@(isAr ? "العبوات في المخزن" : "Packages in Stock")</label>
                     <input asp-for="PackagesInStock" type="number" class="form-control" required />
                     <span asp-validation-for="PackagesInStock" class="text-danger"></span>
                 </div>

                 <!-- Image URL -->
                 <div class="mb-3">
                     <label asp-for="ImageUrl" class="form-label">@(isAr ? "رابط الصورة" : "Image URL")</label>
-                    <input asp-for="ImageUrl" class="form-control" placeholder="https://..." />
+                    <input asp-for="ImageUrl" class="form-control" placeholder="https://..." required />
                     <span asp-validation-for="ImageUrl" class="text-danger"></span>
                 </div>

                 <!-- Is Medicine -->
                 <div class="mb-3 form-check">
                     <input asp-for="IsMedicine" type="checkbox" class="form-check-input" />
                     <label asp-for="IsMedicine" class="form-check-label">@(isAr ? "هذا منتج دوائي؟" : "Is this a medicine?")</label>
                     <span asp-validation-for="IsMedicine" class="text-danger"></span>
                 </div>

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
                         @(isAr ? "إنشاء" : "Create")
                     </button>
                     <a asp-action="Index" class="btn btn-secondary">
                         @(isAr ? "إلغاء" : "Cancel")
                     </a>
                 </div>
             </form>
         </div>
     </div>
 </div>

 @section Scripts {
     @{
         await Html.RenderPartialAsync("_ValidationScriptsPartial");
     }
 }
```

---

## File 4: Areas/Admin/Views/Products/Edit.cshtml

```diff
@using OBAID_Pharma.Core.Entities
@model Product
@{
     var isAr = System.Globalization.CultureInfo.CurrentUICulture.Name == "ar";
     ViewData["Title"] = isAr ? "تعديل المنتج" : "Edit Product";
 }

 <div dir="@(isAr ? "rtl" : "ltr")">
     <h1>@(isAr ? "تعديل المنتج" : "Edit Product")</h1>

     <div class="row">
         <div class="col-md-8">
             <form asp-action="Edit" method="post">
                 <div asp-validation-summary="ModelOnly" class="text-danger"></div>

                 <input type="hidden" asp-for="Id" />

                 <!-- English Name -->
                 <div class="mb-3">
-                    <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم (إنجليزي)" : "Name (English)")</label>
+                    <label asp-for="NameEn" class="form-label">@(isAr ? "الاسم" : "Name (English)")</label>
                     <input asp-for="NameEn" class="form-control" required />
                     <span asp-validation-for="NameEn" class="text-danger"></span>
                 </div>

-                <!-- Arabic Name -->
-                <div class="mb-3">
-                    <label asp-for="NameAr" class="form-label">@(isAr ? "الاسم (عربي)" : "Name (Arabic)")</label>
-                    <input asp-for="NameAr" class="form-control" required />
-                    <span asp-validation-for="NameAr" class="text-danger"></span>
-                </div>
-
                 <!-- English Description -->
                 <div class="mb-3">
-                    <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف (إنجليزي)" : "Description (English)")</label>
+                    <label asp-for="DescriptionEn" class="form-label">@(isAr ? "الوصف" : "Description (Optional)")</label>
                     <textarea asp-for="DescriptionEn" class="form-control" rows="3"></textarea>
                     <span asp-validation-for="DescriptionEn" class="text-danger"></span>
                 </div>

-                <!-- Arabic Description -->
-                <div class="mb-3">
-                    <label asp-for="DescriptionAr" class="form-label">@(isAr ? "الوصف (عربي)" : "Description (Arabic)")</label>
-                    <textarea asp-for="DescriptionAr" class="form-control" rows="3"></textarea>
-                    <span asp-validation-for="DescriptionAr" class="text-danger"></span>
-                </div>
-
                 <!-- Price Per Package -->
                 <div class="mb-3">
                     <label asp-for="PricePerPackage" class="form-label">@(isAr ? "السعر لكل عبوة (ج.م)" : "Price per Package (EGP)")</label>
                     <input asp-for="PricePerPackage" type="number" step="0.01" class="form-control" required />
                     <span asp-validation-for="PricePerPackage" class="text-danger"></span>
                 </div>

                 <!-- Units Per Package -->
                 <div class="mb-3">
                     <label asp-for="UnitsPerPackage" class="form-label">@(isAr ? "الوحدات لكل عبوة" : "Units per Package")</label>
                     <input asp-for="UnitsPerPackage" type="number" class="form-control" required />
                     <span asp-validation-for="UnitsPerPackage" class="text-danger"></span>
                 </div>

                 <!-- Package Description English -->
                 <div class="mb-3">
-                    <label asp-for="PackageDescriptionEn" class="form-label">@(isAr ? "وصف العبوة (إنجليزي)" : "Package Description (English)")</label>
-                    <input asp-for="PackageDescriptionEn" class="form-control" />
+                    <label asp-for="PackageDescriptionEn" class="form-label">@(isAr ? "وصف العبوة" : "Package Description")</label>
+                    <input asp-for="PackageDescriptionEn" class="form-control" required />
                     <span asp-validation-for="PackageDescriptionEn" class="text-danger"></span>
                 </div>

-                <!-- Package Description Arabic -->
-                <div class="mb-3">
-                    <label asp-for="PackageDescriptionAr" class="form-label">@(isAr ? "وصف العبوة (عربي)" : "Package Description (Arabic)")</label>
-                    <input asp-for="PackageDescriptionAr" class="form-control" />
-                    <span asp-validation-for="PackageDescriptionAr" class="text-danger"></span>
-                </div>
-
                 <!-- Packages In Stock -->
                 <div class="mb-3">
                     <label asp-for="PackagesInStock" class="form-label">@(isAr ? "العبوات في المخزن" : "Packages in Stock")</label>
                     <input asp-for="PackagesInStock" type="number" class="form-control" required />
                     <span asp-validation-for="PackagesInStock" class="text-danger"></span>
                 </div>

                 <!-- Image URL -->
                 <div class="mb-3">
                     <label asp-for="ImageUrl" class="form-label">@(isAr ? "رابط الصورة" : "Image URL")</label>
-                    <input asp-for="ImageUrl" class="form-control" />
+                    <input asp-for="ImageUrl" class="form-control" required />
                     <span asp-validation-for="ImageUrl" class="text-danger"></span>
                 </div>

                 <!-- Is Medicine -->
                 <div class="mb-3 form-check">
                     <input asp-for="IsMedicine" type="checkbox" class="form-check-input" />
                     <label asp-for="IsMedicine" class="form-check-label">@(isAr ? "هذا منتج دوائي؟" : "Is this a medicine?")</label>
                     <span asp-validation-for="IsMedicine" class="text-danger"></span>
                 </div>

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
 </div>

 @section Scripts {
     @{
         await Html.RenderPartialAsync("_ValidationScriptsPartial");
     }
 }
```

---

## File 5: Areas/Admin/Controllers/ProductsController.cs (POST Actions Only)

```diff
     // POST: Admin/Products/Create
     [HttpPost]
     [ValidateAntiForgeryToken]
-    public async Task<IActionResult> Create([Bind("NameEn,NameAr,DescriptionEn,DescriptionAr,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackageDescriptionAr,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
+    public async Task<IActionResult> Create([Bind("NameEn,DescriptionEn,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
     {
         if (ModelState.IsValid)
         {
             _context.Add(product);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
         }
         ViewData["CategoryId"] = new SelectList(
             await _context.Categories.ToListAsync(), 
             "Id", 
             "NameEn", 
             product.CategoryId);
         return View(product);
     }

     ...

     // POST: Admin/Products/Edit/5
     [HttpPost]
     [ValidateAntiForgeryToken]
-    public async Task<IActionResult> Edit(int id, [Bind("Id,NameEn,NameAr,DescriptionEn,DescriptionAr,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackageDescriptionAr,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
+    public async Task<IActionResult> Edit(int id, [Bind("Id,NameEn,DescriptionEn,PricePerPackage,UnitsPerPackage,PackageDescriptionEn,PackagesInStock,ImageUrl,IsMedicine,CategoryId")] Product product)
     {
         if (id != product.Id)
         {
             return NotFound();
         }

         if (ModelState.IsValid)
         {
             try
             {
                 _context.Update(product);
                 await _context.SaveChangesAsync();
             }
             catch (DbUpdateConcurrencyException)
             {
                 if (!ProductExists(product.Id))
                 {
                     return NotFound();
                 }
                 else
                 {
                     throw;
                 }
             }
             return RedirectToAction(nameof(Index));
         }
         ViewData["CategoryId"] = new SelectList(
             await _context.Categories.ToListAsync(), 
             "Id", 
             "NameEn", 
             product.CategoryId);
         return View(product);
     }
```

---

## Summary of Changes

| File | Lines Changed | Type | Impact |
|------|---------------|------|--------|
| _LanguageSwitcher.cshtml | 1 | Add attribute | Fixes 404 on culture switcher |
| Product.cs | ~40 | Add using + update properties | Makes Arabic fields nullable, adds [Required] |
| Create.cshtml | ~20 | Remove sections | Removes 3 Arabic input fields |
| Edit.cshtml | ~20 | Remove sections | Removes 3 Arabic input fields |
| ProductsController.cs | 2 | Update [Bind] | Reflects form changes |

**Total Lines Changed**: ~83 lines across 5 files
**Build Status**: ✅ 0 errors
**Migration Required**: ✅ Yes (MakeProductArabicFieldsNullable)

---

Generated: 2026-08-31
