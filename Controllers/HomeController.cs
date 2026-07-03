using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq;

namespace Graduation_Project.Controllers
{

   
    public class HomeController : Controller
    {

        private readonly MyDbContext _context;


        public HomeController(MyDbContext context)
        {
            _context = context;
        }

        public IActionResult SeedTailors()
        {
            var tailorsToDelete = _context.Tailors.Where(t => !t.Name.Contains("Malak")).ToList();
            _context.Tailors.RemoveRange(tailorsToDelete);
            
            var newTailors = new List<Tailor>
            {
                new Tailor { Name = "أناقة الخيط", City = "عمان", Service = "فساتين, عبايات", Price = 45, Rate = 4.8, Avatar = "https://images.unsplash.com/photo-1590059178553-9366cfc558c4?w=400&q=80", Bio = "متخصصون في تفصيل فساتين السهرة الراقية والعبايات العصرية بدقة عالية.", Email = "thread@example.com", Slug="thread" },
                new Tailor { Name = "لمسة حرير", City = "إربد", Service = "بدلات, تعديلات", Price = 30, Rate = 4.5, Avatar = "https://images.unsplash.com/photo-1556905055-8f358a7a47b2?w=400&q=80", Bio = "خبرة تمتد لأكثر من 15 عاماً في تفصيل البدلات الرجالية وإجراء التعديلات.", Email = "silk@example.com", Slug="silk" },
                new Tailor { Name = "إبرة و قماش", City = "الزرقاء", Service = "تصاميم, عبايات", Price = 35, Rate = 4.9, Avatar = "https://images.unsplash.com/photo-1537832816519-689ad163238b?w=400&q=80", Bio = "تصاميم مخصصة حسب الطلب وتفصيل الزي الموحد والعبايات اليومية.", Email = "needle@example.com", Slug="needle" },
                new Tailor { Name = "دار التصميم", City = "السلط", Service = "فساتين, تصاميم", Price = 60, Rate = 4.7, Avatar = "https://images.unsplash.com/photo-1558769132-cb1fac084092?w=400&q=80", Bio = "أزياء عصرية بلمسة تراثية أصيلة. تصاميم فريدة تناسب كافة المناسبات.", Email = "design@example.com", Slug="design" }
            };
            
            _context.Tailors.AddRange(newTailors);
            _context.SaveChanges();
            
            return Content("Tailors seeded successfully!");
        }


        // GET: Home
        public IActionResult Index()
        {
            // Fetch platform statistics dynamically from database matching the diagram
            ViewBag.TailorsCount = _context.Tailors.Count();
            ViewBag.OrdersCount = _context.Orders.Count();
            ViewBag.CitiesCount = _context.Tailors
                .Where(t => !string.IsNullOrEmpty(t.City))
                .Select(t => t.City)
                .Distinct()
                .Count();

            var averageRating = _context.Tailors.Any()
                ? _context.Tailors.Average(t => (double)(t.Rate ?? 5.0))
                : 4.8;//Ternary Operator
            ViewBag.AverageRating = Math.Round(averageRating, 1);

            // Fetch top-rated or featured tailors (limit to 4)
            var featuredTailors = _context.Tailors
                .OrderByDescending(t => t.Rate)
                .Take(4)
                .ToList();

            return View(featuredTailors);
        }


        // GET
        public IActionResult About()
        {
            ViewBag.TailorsCount = _context.Tailors.Count();
            ViewBag.OrdersCount = _context.Orders.Count();
            ViewBag.CustomersCount = _context.Users.Count(u => u.UserType == "customer");
            ViewBag.CitiesCount = _context.Tailors
                .Where(t => !string.IsNullOrEmpty(t.City))
                .Select(t => t.City)
                .Distinct()
                .Count();

            return View();
        }

        // GET 
        public IActionResult Contact()
        {
            return View();
        }


        // POST: Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]//for CSRF 
        public IActionResult Contact(string fullName, string email, string message)
        {
            if (ModelState.IsValid)
            {
                // Save contact messages to the 'Contacts' table from the diagram
                var contact = new Contact
                {
                    FullName = fullName,
                    Email = email,
                    Message = message
                };

                _context.Contacts.Add(contact);
                _context.SaveChanges();

                ViewBag.SuccessMessage = "تم إرسال رسالتك بنجاح! سنتواصل معك في أقرب وقت.";
                return View();
            }
            ViewBag.ErrorMessage = "حدث خطأ ما، يرجى التحقق من المدخلات وإعادة المحاولة.";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
