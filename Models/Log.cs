using System;
using System.Collections.Generic;

namespace techtop.Models;

public partial class Log
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public DateTime? CreatedAt { get; set; }
}
