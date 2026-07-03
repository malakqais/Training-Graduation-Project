using System.Collections.Generic;

namespace Graduation_Project.Models
{
    public class AdminDashboardViewModel
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<Tailor> Tailors { get; set; } = new List<Tailor>();
        public List<Order> Bookings { get; set; } = new List<Order>();
        public List<Contact> Contacts { get; set; } = new List<Contact>();
    }
}
