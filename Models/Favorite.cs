using System;
using System.Collections.Generic;

namespace Graduation_Project.Models;

public partial class Favorite
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TailorId { get; set; }

    public virtual Tailor Tailor { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
