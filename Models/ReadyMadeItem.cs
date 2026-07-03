using System;
using System.Collections.Generic;

namespace Graduation_Project.Models;

public partial class ReadyMadeItem
{
    public int Id { get; set; }

    public int TailorId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Category { get; set; }

    public string? AvailableSizes { get; set; }

    public string? AvailableColors { get; set; }

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }

    public string? Gallery { get; set; }

    public bool IsAvailable { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Tailor Tailor { get; set; } = null!;
}
