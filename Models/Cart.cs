using System;
using System.Collections.Generic;

namespace cleandb1.Models;

public partial class Cart
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ServiceId { get; set; }

    public int Quantity { get; set; }

    public virtual Service Service { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
