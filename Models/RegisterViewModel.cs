namespace Graduation_Project.Models
{
    public class RegisterViewModel
    {

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // customer أو tailor
        public string? City { get; set; }
        public string? BusinessName { get; set; }
    }
}
