using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace SmsTask.Models;

/// <summary>
/// Represents a single item in a customer order.
/// </summary>
public class OrderItem
{
    [JsonProperty("Id")]
    public long Id { get; set; }

    [JsonProperty("Quantity")]
    public decimal Quantity { get; set; }
}

/// <summary>
/// Represents a customer order containing multiple items and optional comments.
/// </summary>
public class Order
{
    [JsonProperty("OrderId")]
    public Guid OrderId { get; set; }

    [JsonProperty("MenuItems")]
    public List<OrderItem> MenuItems { get; set; } = new List<OrderItem>();
}
