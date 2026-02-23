using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OnlineFoodDelivery.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int PaymentModeId { get; set; }

    public decimal TotalPayment { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime Created { get; set; }

    public DateTime Modified { get; set; }
    [JsonIgnore]
    public virtual Order? Order { get; set; } = null!;
    [JsonIgnore]
    public virtual PaymentMode? PaymentMode { get; set; } = null!;
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
