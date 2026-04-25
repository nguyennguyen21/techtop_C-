using System;
using System.Collections.Generic;

namespace techtop.Models;

public partial class OrderAddress
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? Ward { get; set; }

    public string? District { get; set; }

    public string? City { get; set; }

    public virtual Order? Order { get; set; }
}
