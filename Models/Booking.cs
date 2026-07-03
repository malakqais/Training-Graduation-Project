using System;
using System.Collections.Generic;

namespace Graduation_Project.Models;

public partial class Booking
{
    public int Id { get; set; }

    public string BookingNumber { get; set; } = null!;

    public int? UserId { get; set; }

    public int TailorId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Service { get; set; } = null!;

    public double? Price { get; set; }

    public DateOnly BookingDate { get; set; }

    public string BookingTime { get; set; } = null!;

    public string? Notes { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Tailor Tailor { get; set; } = null!;

    public virtual User? User { get; set; }
}
