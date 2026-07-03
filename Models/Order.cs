using System;
using System.Collections.Generic;

namespace Graduation_Project.Models;

public partial class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public string Type { get; set; } = null!;

    public int UserId { get; set; }

    public int TailorId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? City { get; set; }

    public string? Service { get; set; }

    public string? Price { get; set; }

    public DateOnly? Date { get; set; }

    public TimeOnly? Time { get; set; }

    public string? Notes { get; set; }

    public string? Status { get; set; }

    public string? Chest { get; set; }

    public string? Waist { get; set; }

    public string? Hips { get; set; }

    public string? Shoulder { get; set; }

    public string? Arm { get; set; }

    public string? Length { get; set; }

    public virtual Tailor Tailor { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
