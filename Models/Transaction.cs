using System;
using System.Collections.Generic;

namespace techtop.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public string? TransactionCode { get; set; }

    public string? Provider { get; set; }

    public decimal Amount { get; set; }

    public string? Status { get; set; }

    public string? ResponseData { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Payment Payment { get; set; } = null!;
}
