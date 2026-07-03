using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly MyDbContext _context;

        public AdminController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "admin") return RedirectToAction("Login", "Account");
            // Calculate admin KPIs synchronously matching SQL Server schema
            double total = 0.0;
            var completedOrders = _context.Orders.Where(o => o.Status == "completed").ToList();
            foreach (var order in completedOrders)
            {
                total += Convert.ToDouble(order.Price);
            }
            ViewBag.TotalRevenue = total;
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalTailors = _context.Tailors.Count();
            ViewBag.TotalOrders = _context.Orders.Count();

            // Load data tables synchronously
            var dashboardData = new AdminDashboardViewModel
            {
                Users = _context.Users.OrderByDescending(u => u.Id).ToList(),
                Tailors = _context.Tailors.ToList(),
                Bookings = _context.Orders
                    .Include(o => o.Tailor)
                    .OrderByDescending(o => o.Id)
                    .ToList()
            };

            return View(dashboardData);
        }
        // POST: Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int userId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "admin") return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            // Prevent self-deletion
            var currentUserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "لا يمكنك حذف حسابك الشخصي أثناء تسجيل الدخول كمسؤول.";
                return RedirectToAction("Dashboard");
            }

            // Remove associated tailor record if any by email mapping
            var tailor = _context.Tailors.FirstOrDefault(t => t.Email == user.Email);
            if (tailor != null)
            {
                _context.Tailors.Remove(tailor);
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "تم حذف المستخدم وجميع السجلات المرتبطة بنجاح.";
            return RedirectToAction("Dashboard");
        }

        // POST: Admin/UpdateUserRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateUserRole(int userId, string newRole)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "admin") return RedirectToAction("Login", "Account");

            var user = _context.Users.Find(userId);
            if (user == null) return NotFound();

            if (user.UserType != newRole)
            {
                user.UserType = newRole;

                // Handle Tailor profile initialization or deletion based on role change
                if (newRole == "tailor")
                {
                    var tailorExists = _context.Tailors.Any(t => t.Email == user.Email);
                    if (!tailorExists)
                    {
                        var tailor = new Tailor
                        {
                            Email = user.Email,
                            Name = user.FullName,
                            City = user.City,
                            Service = "",
                            Price = 0,
                            Bio = "خياط جديد",
                            Avatar = "pics/default-tailor.png",
                            Rate = 5.0,
                            Slug = user.Email.Split('@')[0],
                            IsSeeded = false
                        };
                        _context.Tailors.Add(tailor);
                    }
                }
                else
                {
                    var tailor = _context.Tailors.FirstOrDefault(t => t.Email == user.Email);//اذا اله بروفايل خياط
                    if (tailor != null)
                    {
                        _context.Tailors.Remove(tailor);//بشيله
                    }
                }

                _context.SaveChanges();
                TempData["SuccessMessage"] = "تم تحديث دور المستخدم بنجاح.";
            }

            return RedirectToAction("Dashboard");
        }
    }
}
