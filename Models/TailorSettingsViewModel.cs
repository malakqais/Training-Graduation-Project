using Microsoft.AspNetCore.Http;

namespace Graduation_Project.Models
{
    public class TailorSettingsViewModel
    {
        public string? BusinessName { get; set; }
        public string? Location { get; set; }
        public string? Specialties { get; set; }
        public double? Price { get; set; }
        public string? Bio { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
