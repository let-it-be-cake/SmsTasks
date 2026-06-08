using Newtonsoft.Json;

namespace SmsTask.Server.Models;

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

/// <summary>
/// Represents the menu data response from the server.
/// </summary>
public class MenuData
{
    [JsonProperty("MenuItems")]
    public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}

/// <summary>
/// Generic API response wrapper for typed data responses from the server.
/// </summary>
/// <typeparam name="T">The type of data contained in the response.</typeparam>
public class ApiResponse<T> where T : class
{
    [JsonProperty("Command")]
    public string? Command { get; set; }

    [JsonProperty("Success")]
    public bool Success { get; set; }

    [JsonProperty("ErrorMessage")]
    public string? ErrorMessage { get; set; }

    [JsonProperty("Data")]
    public T? Data { get; set; }
}

/// <summary>
/// Simple API response wrapper for responses that don't include typed data.
/// </summary>
public class ApiResponse
{
    [JsonProperty("Command")]
    public string? Command { get; set; }

    [JsonProperty("Success")]
    public bool Success { get; set; }

    [JsonProperty("ErrorMessage")]
    public string? ErrorMessage { get; set; }
}