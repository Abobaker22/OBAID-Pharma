using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OBAID_Pharma.Core.Entities;
using OBAID_Pharma.Infrastructure.Data;
using OBAID_Pharma.Web.Extensions;
using OBAID_Pharma.Web.Models;

namespace OBAID_Pharma.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";
        private readonly AppDbContext _context;

        public CartController(AppDbContext context) => _context = context;

        private List<CartItem> GetCart() =>
            HttpContext.Session.GetObject<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

        private void SaveCart(List<CartItem> cart) =>
            HttpContext.Session.SetObject(CartSessionKey, cart);

        public IActionResult Index() => View(GetCart());

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int packageQuantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId);
            if (existing != null)
            {
                existing.PackageQuantity += packageQuantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    NameEn = product.NameEn,
                    NameAr = product.NameAr,
                    PricePerPackage = product.PricePerPackage,
                    PackageQuantity = packageQuantity
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int packageQuantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null && packageQuantity > 0)
                item.PackageQuantity = packageQuantity;

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == productId);
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string pharmacyName, string contactPersonName, string licenseNumber, string email, string phone, string address)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction("Index");

            var pharmacy = await _context.Pharmacies.FirstOrDefaultAsync(p => p.Email == email);
            if (pharmacy == null)
            {
                pharmacy = new Pharmacy 
                { 
                    PharmacyName = pharmacyName, 
                    ContactPersonName = contactPersonName,
                    LicenseNumber = licenseNumber,
                    Email = email, 
                    PhoneNumber = phone, 
                    Address = address 
                };
                _context.Pharmacies.Add(pharmacy);
                await _context.SaveChangesAsync();
            }

            var order = new Order
            {
                PharmacyId = pharmacy.Id,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                ShippingAddress = address,
                Items = cart.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    PackageQuantity = c.PackageQuantity,
                    PricePerPackage = c.PricePerPackage
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartSessionKey);
            return RedirectToAction("Confirmation", new { orderId = order.Id });
        }

        public async Task<IActionResult> Confirmation(int orderId)
        {
            var order = await _context.Orders.Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            return View(order);
        }
    }
}
