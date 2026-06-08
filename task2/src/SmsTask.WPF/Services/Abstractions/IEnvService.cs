using SmsTask.WPF.Models;

namespace SmsTask.WPF.Services.Abstractions;

public interface IEnvService
{
    void EnsureExists(string field, string defaultValue = "");
    EnvVariable Get(string field);
    void Update(EnvVariable variable);
}