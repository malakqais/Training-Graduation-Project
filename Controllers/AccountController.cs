using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Models;

namespace Graduation_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyDbContext _context;

        public AccountController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // التأكد من أن البريد الإلكتروني غير مسجل مسبقاً
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "البريد الإلكتروني مستخدم بالفعل.");
                    return View(model);
                }

                // تحديد الدور (الافتراضي هو customer)
                var role = model.Role ?? "customer";

                // إنشاء مستخدم جديد في جدول Users وتشفير كلمة المرور بـ SHA-256
                var user = new User
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = HashPasswordHelper(model.Password),
                    Phone = model.Phone,
                    City = model.City ?? "عمان",
                    UserType = role, // تخزين الدور (customer أو tailor)
                    Bio = "عضو جديد في تيلورهب"
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                // إذا كان المستخدم خياط، يتم إنشاء سجل خياط مرتبط في جدول Tailors تلقائياً
                if (role == "tailor")
                {
                    var tailor = new Tailor
                    {
                        Email = model.Email,
                        Name = model.FullName,
                        City = model.City,
                        Service = "",
                        Price = 0,
                        Bio = "خياط محترف جديد في تيلورهب",
                        Avatar = "pics/tailor.png", // الصورة الافتراضية
                        Rate = 5.0,
                        Slug = model.Email.Split('@')[0],
                        IsSeeded = false
                    };
                    _context.Tailors.Add(tailor);
                    _context.SaveChanges();
                }

                // التوجيه إلى صفحة تسجيل الدخول بعد نجاح التسجيل كما ترغبين
                return RedirectToAction("Login", "Account");
            }

            return View(model);
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToDashboard();
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "يرجى إدخال البريد الإلكتروني وكلمة المرور.";
                return View();
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user != null && VerifyPasswordHelper(password, user.Password))
            {
                SignInUserHelper(user);
                return RedirectToDashboard();
            }

            ViewBag.ErrorMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";
            return View();
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // GET: Account/MyAccount
        public IActionResult MyAccount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");
            if (userId == null || role != "customer")
            {
                return RedirectToAction("Login");
            }

            var email = HttpContext.Session.GetString("UserEmail");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // جلب سجل الحجوزات والطلبات الخاصة بالعميل
            ViewBag.Orders = _context.Orders
                .Include(o => o.Tailor)
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.Id)
                .ToList();

            // جلب قائمة الخياطين المفضلين للعميل
            ViewBag.Favorites = _context.Favorites
                .Include(f => f.Tailor)
                .Where(f => f.UserId == user.Id)
                .ToList();

            return View(user);
        }

        // GET: Account/UpdateProfile
        public IActionResult UpdateProfile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");
            if (userId == null || role != "customer")
            {
                return RedirectToAction("Login");
            }

            var email = HttpContext.Session.GetString("UserEmail");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(string fullName, string phone, string city, string bio, string currentPassword, string newPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var email = HttpContext.Session.GetString("UserEmail");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return RedirectToAction("Login");

            user.FullName = fullName;
            user.Phone = phone;
            user.City = city;
            user.Bio = bio;

            // إذا أراد تغيير كلمة المرور
            if (!string.IsNullOrEmpty(currentPassword) && !string.IsNullOrEmpty(newPassword))
            {
                if (VerifyPasswordHelper(currentPassword, user.Password))
                {
                    user.Password = HashPasswordHelper(newPassword);
                }
                else
                {
                    TempData["ErrorMessage"] = "كلمة المرور الحالية غير صحيحة.";
                    return RedirectToAction("UpdateProfile");
                }
            }

            _context.SaveChanges();

            // Update session with new name so UI reflects the change immediately
            HttpContext.Session.SetString("UserName", user.FullName);

            TempData["SuccessMessage"] = "تم تحديث بيانات ملفك الشخصي بنجاح.";
            return RedirectToAction("MyAccount");
        }

        // دالة مساعدة لتسجيل دخول المستخدم وحفظ الجلسة
        private void SignInUserHelper(User user)
        {
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserRole", user.UserType);
        }

        // توجيه لوحة التحكم المناسبة بناءً على الصلاحيات
        private IActionResult RedirectToDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            if (role == "tailor")
            {
                return RedirectToAction("Dashboard", "Tailor");
            }
            return RedirectToAction("MyAccount");
        }

        // دالة تشفير بـ SHA-256 مدمجة في دوت نت لا تحتاج لأي مكتبات خارجية
        private string HashPasswordHelper(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // دالة التحقق من صحة كلمة المرور المدخلة ومطابقتها للمشفرة
        private bool VerifyPasswordHelper(string password, string hashedPassword)
        {
            var hashOfInput = HashPasswordHelper(password);
            return string.Equals(hashOfInput, hashedPassword, StringComparison.OrdinalIgnoreCase);
        }
    }
}
