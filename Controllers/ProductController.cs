using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyDbContext _context;

        public ProductController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Product
        public IActionResult Index()
        {
            // Fetch all available ready-made items from the database
            var products = _context.ReadyMadeItems
                .Include(p => p.Tailor)
                .Where(p => p.IsAvailable == true)
                .ToList();

            return View(products);
        }

        // POST: Product/Purchase
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Purchase(int productId, string fullName, string phone, string city, string address)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["ErrorMessage"] = "يرجى تسجيل الدخول أولاً لتتمكن من الشراء.";
                return RedirectToAction("Login", "Account");
            }

            var product = _context.ReadyMadeItems
                .Include(p => p.Tailor)
                .FirstOrDefault(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            // Generate a unique order number (e.g. TH-123456)
            var random = new Random();
            var orderNumber = "TH-" + random.Next(100000, 999999);

            var order = new Order
            {
                OrderNumber = orderNumber,
                Type = "ready_piece",
                UserId = userId.Value,
                TailorId = product.TailorId,
                FullName = fullName,
                Phone = phone,
                City = city ?? "عمان",
                Service = product.Title,
                Price = product.Price.ToString(),
                Date = DateOnly.FromDateTime(DateTime.Now),
                Time = TimeOnly.FromDateTime(DateTime.Now),
                Notes = "عنوان التوصيل: " + address,
                Status = "pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"تم تسجيل طلب الشراء بنجاح! رقم الطلب الخاص بك هو: {orderNumber}";
            return RedirectToAction("Index");
        }
    }
}
