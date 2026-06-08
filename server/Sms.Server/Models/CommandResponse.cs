namespace SmsTask.Server.Models;

public class CommandResponse<T> where T : class
{
    public string Command { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }

    public T? Data { get; set; }
}
