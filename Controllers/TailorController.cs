using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class TailorController : Controller
    {
        private readonly MyDbContext _context;

        public TailorController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Tailor (List of all tailors)
        public IActionResult Index(string search, string service, string city)
        {
            var query = _context.Tailors.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t => t.Name.Contains(search) || t.Bio.Contains(search));
            }

            if (!string.IsNullOrEmpty(service))
            {
                query = query.Where(t => t.Service.Contains(service));
            }

            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(t => t.City.Contains(city));
            }

            var tailors = query.ToList();

            // Populate filter options dynamically
            ViewBag.Cities = _context.Tailors
                .Where(t => !string.IsNullOrEmpty(t.City))
                .Select(t => t.City)
                .Distinct()
                .ToList();

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentService = service;
            ViewBag.CurrentCity = city;

            return View(tailors);
        }

        // GET: Tailor/Details/{id}
        public IActionResult Details(int id)
        {
            var tailor = _context.Tailors.FirstOrDefault(t => t.Id == id);

            if (tailor == null)
            {
                return NotFound();
            }

            // Check if current user favorited this tailor
            ViewBag.IsFavorited = false;
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId != null)
            {
                ViewBag.IsFavorited = _context.Favorites
                    .Any(f => f.UserId == userId && f.TailorId == tailor.Id);
            }

            return View(tailor);
        }

        // GET: Tailor/Dashboard
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "tailor") return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UserEmail");
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == email);
            if (tailor == null) return NotFound();

            // Statistics for dashboard from the 'orders' table
            ViewBag.TotalOrders = _context.Orders.Count(o => o.TailorId == tailor.Id);
            ViewBag.PendingOrders = _context.Orders.Count(o => o.TailorId == tailor.Id && o.Status == "pending");
            ViewBag.InProgressOrders = _context.Orders.Count(o => o.TailorId == tailor.Id && o.Status == "in_progress");
            ViewBag.CompletedOrders = _context.Orders.Count(o => o.TailorId == tailor.Id && o.Status == "completed");

            // Fetch top 5 recent bookings/orders
            var recentBookings = _context.Orders
                .Where(o => o.TailorId == tailor.Id)
                .OrderByDescending(o => o.Id)
                .Take(5)
                .ToList();

            return View(recentBookings);
        }

        // GET: Tailor/Orders
        public IActionResult Orders(string statusFilter)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "tailor") return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UserEmail");
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == email);
            if (tailor == null) return NotFound();

            var query = _context.Orders
                .Where(o => o.TailorId == tailor.Id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(o => o.Status == statusFilter);
            }

            var orders = query.OrderByDescending(o => o.Id).ToList();
            ViewBag.StatusFilter = statusFilter;

            return View(orders);
        }

        // POST: Tailor/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateOrderStatus(int orderId, string newStatus)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "tailor") return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UserEmail");
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == email);
            if (tailor == null) return NotFound();

            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId && o.TailorId == tailor.Id);
            if (order != null)
            {
                order.Status = newStatus;
                _context.SaveChanges();
            }

            return RedirectToAction("Orders");
        }

        // GET: Tailor/Settings
        public IActionResult Settings()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "tailor") return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UserEmail");
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == email);
            if (tailor == null) return NotFound();

            return View(tailor);
        }

        // POST: Tailor/Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(TailorSettingsViewModel model)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "tailor") return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("UserEmail");
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == email);
            if (tailor == null) return NotFound();

            if (ModelState.IsValid)
            {
                tailor.Name = model.BusinessName;
                tailor.City = model.Location;
                tailor.Service = model.Specialties;
                tailor.Price = model.Price;
                tailor.Bio = model.Bio;

                // Update avatar if provided
                if (model.ProfilePicture != null && model.ProfilePicture.Length > 0)
                {
                    string extension = Path.GetExtension(model.ProfilePicture.FileName);
                    string newFileName = Guid.NewGuid().ToString() + extension;
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", newFileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        model.ProfilePicture.CopyTo(stream);
                    }

                    tailor.Avatar = "/uploads/" + newFileName;
                }

                _context.SaveChanges();

                TempData["SuccessMessage"] = "تم حفظ إعدادات الملف الشخصي بنجاح.";
                return View(tailor);
            }

            return View(tailor);
        }
    }
}
