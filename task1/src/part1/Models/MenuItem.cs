using Newtonsoft.Json;
using System.Collections.Generic;

namespace SmsTask.Models;

/// <summary>
/// Represents a menu item (dish) available on the server.
/// </summary>
public class MenuItem
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("Article")]
    public string? Article { get; set; }

    [JsonProperty("Name")]
    public string? Name { get; set; }

    [JsonProperty("Price")]
    public decimal Price { get; set; }

    [JsonProperty("IsWeighted")]
    public bool IsWeighted { get; set; }

    [JsonProperty("FullPath")]
    public string? FullPath { get; set; }

    [JsonProperty("Barcodes")]
    public List<string> Barcodes { get; set; } = new List<string>();
}
