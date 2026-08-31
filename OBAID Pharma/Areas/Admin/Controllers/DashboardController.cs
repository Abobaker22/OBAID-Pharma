using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OBAID_Pharma.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        // GET: Admin/
        // The Index action serves as the Admin area root/dashboard
        public IActionResult Index()
        {
            return View();
        }
    }
}
