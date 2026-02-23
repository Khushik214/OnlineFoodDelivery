using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OnlineFoodDelivery.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string OrderNo { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public int UserId { get; set; }

    public string PaymentMode { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public string OrderStatus { get; set; } = null!;

    public DateTime Created { get; set; }

    public DateTime Modified { get; set; }

    public DateTime DeliveryDate { get; set; }
    [JsonIgnore]
    public virtual ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    [JsonIgnore]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
