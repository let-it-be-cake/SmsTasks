namespace SmsTask.Server.Models;

public class CommandRequest
{
    public string Command { get; set; } = string.Empty;

    public Dictionary<string, object>? CommandParameters { get; set; }
}