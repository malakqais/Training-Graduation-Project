using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class ShopController : Controller
    {
        private readonly MyDbContext _context;

        public ShopController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Shop
        public IActionResult Index()
        {
            // Fetch list of ready made items including their tailors dynamically
            var products = _context.ReadyMadeItems.Include(r => r.Tailor).ToList();
            return View(products);
        }
    }
}
