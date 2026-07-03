using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class OrderController : Controller
    {
        private readonly MyDbContext _context;

        public OrderController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Order/Booking
        public IActionResult Booking(int? tailorId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            ViewBag.Tailors = _context.Tailors.ToList();
            ViewBag.SelectedTailorId = tailorId;
            return View();
        }

        // POST: Order/Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Booking(int tailorId, string serviceType, string bookingDate, string timeSlot, string comments)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            if (tailorId <= 0 || string.IsNullOrEmpty(serviceType) || string.IsNullOrEmpty(bookingDate))
            {
                ModelState.AddModelError("", "يرجى ملء جميع الحقول المطلوبة.");
                ViewBag.Tailors = _context.Tailors.ToList();
                ViewBag.SelectedTailorId = tailorId;
                return View();
            }

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            var tailor = _context.Tailors.FirstOrDefault(t => t.Id == tailorId);

            if (user == null) return RedirectToAction("Login", "Account");

            int nextId1 = _context.Orders.Count() + 1;
            string nextOrderNum1 = "TH-" + (100000 + nextId1).ToString();

            var order = new Order
            {
                OrderNumber = nextOrderNum1,
                Type = "standard",
                UserId = userId,
                TailorId = tailorId,
                FullName = user.FullName,
                Phone = user.Phone,
                City = user.City,
                Service = serviceType,
                Price = tailor != null ? tailor.Price?.ToString() ?? "25" : "25",
                Date = DateOnly.TryParse(bookingDate, out var d) ? d : null,
                Time = TimeOnly.TryParse(timeSlot, out var t) ? t : null,
                Notes = comments,
                Status = "pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"تم إرسال طلب الحجز بنجاح! رقم الحجز الخاص بك هو #{order.OrderNumber}. يرجى انتظار رد الخياط.";
            return RedirectToAction("Booking");
        }

        // GET: Order/CustomOrder
        public IActionResult CustomOrder(int? tailorId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            ViewBag.Tailors = _context.Tailors.ToList();
            ViewBag.SelectedTailorId = tailorId;
            return View();
        }

        // POST: Order/CustomOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CustomOrder(int tailorId, string category, double chest, double waist, double hips, double shoulder, double arm, double length, string description, string notes)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            if (tailorId <= 0 || string.IsNullOrEmpty(category))
            {
                ModelState.AddModelError("", "يرجى ملء كافة تفاصيل القياسات والتصنيف.");
                ViewBag.Tailors = _context.Tailors.ToList();
                ViewBag.SelectedTailorId = tailorId;
                return View();
            }

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null) return RedirectToAction("Login", "Account");

            int nextId2 = _context.Orders.Count() + 1;
            string nextOrderNum2 = "TH-" + (100000 + nextId2).ToString();

            var order = new Order
            {
                OrderNumber = nextOrderNum2,
                Type = "custom",
                UserId = userId,
                TailorId = tailorId,
                FullName = user.FullName,
                Phone = user.Phone,
                City = user.City,
                Service = category,
                Price = "50", // Starting price for custom designs
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                Time = null,
                Notes = description + " | " + notes,
                Status = "pending",
                Chest = chest.ToString(),
                Waist = waist.ToString(),
                Hips = hips.ToString(),
                Shoulder = shoulder.ToString(),
                Arm = arm.ToString(),
                Length = length.ToString()
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"تم إرسال طلب التصميم المخصص بنجاح! رقم الطلب الخاص بك هو #{order.OrderNumber}.";
            return RedirectToAction("CustomOrder");
        }

        // GET: Order/Tracking
        public IActionResult Tracking(string orderNumber)
        {
            if (!string.IsNullOrEmpty(orderNumber))
            {
                var order = _context.Orders
                    .Include(o => o.Tailor)
                    .FirstOrDefault(o => o.OrderNumber == orderNumber);

                if (order == null)
                {
                    ViewBag.SearchError = "عذراً، رقم الطلب غير موجود. يرجى التأكد من الرقم وإعادة المحاولة.";
                }
                else
                {
                    return View(order);
                }
            }

            return View();
        }

        // GET: Order/ToggleFavorite
        [HttpGet]
        public IActionResult ToggleFavorite(int tailorId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var favorite = _context.Favorites
                .FirstOrDefault(f => f.UserId == userId && f.TailorId == tailorId);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                _context.SaveChanges();
            }
            else
            {
                favorite = new Favorite
                {
                    UserId = userId,
                    TailorId = tailorId
                };
                _context.Favorites.Add(favorite);
                _context.SaveChanges();
            }

            // العودة لصفحة الخياطين
            return RedirectToAction("Index", "Tailor");
        }

        // GET: Order/Favorites
        public IActionResult Favorites()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "customer") return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var list = _context.Favorites
                .Include(f => f.Tailor)
                .Where(f => f.UserId == userId)
                .ToList();

            return View(list);
        }
    }
}
