namespace SmsTask.gRPC.Configuration;

/// <summary>
/// Configuration settings for the SMS server client.
/// </summary>
public class Config
{
    /// <summary>
    /// Base URL of the SMS server.
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// API endpoint path for commands.
    /// </summary>
    public string EndpointPath { get; set; } = "/api/command";

    /// <summary>
    /// Request timeout in milliseconds.
    /// </summary>
    public int TimeoutMilliseconds { get; set; } = 30000;

    /// <summary>
    /// Gets the timeout as a TimeSpan.
    /// </summary>
    internal TimeSpan Timeout => TimeSpan.FromMilliseconds(TimeoutMilliseconds);
}
