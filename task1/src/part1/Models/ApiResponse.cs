using Newtonsoft.Json;
using System.Collections.Generic;

namespace SmsTask.Models;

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
