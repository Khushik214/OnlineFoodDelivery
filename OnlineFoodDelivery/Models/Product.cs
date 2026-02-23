using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OnlineFoodDelivery.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int CategoryId { get; set; }

    public bool IsActive { get; set; }

    public int UserId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public DateTime Created { get; set; }

    public DateTime Modified { get; set; }
    [JsonIgnore]
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    [JsonIgnore]
    public virtual Category? Category { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
