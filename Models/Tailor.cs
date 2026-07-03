using System;
using System.Collections.Generic;

namespace Graduation_Project.Models;

public partial class Tailor
{
    public int Id { get; set; }

    public string Slug { get; set; } = null!;

    public string? Email { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

    public string? Service { get; set; }

    public double? Price { get; set; }

    public string? Bio { get; set; }

    public string? Avatar { get; set; }

    public string? Gallery { get; set; }

    public double? Rate { get; set; }

    public bool? IsSeeded { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<ReadyMadeItem> ReadyMadeItems { get; set; } = new List<ReadyMadeItem>();
}
