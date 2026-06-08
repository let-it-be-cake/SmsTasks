using SmsTask.WPF.Models;
using SmsTask.WPF.Services.Abstractions;
using System.IO;
using System.Text.Json;

namespace SmsTask.WPF.Services.Implementations;


internal class EnvService : IEnvService
{
    private readonly IEnvMetadataStore _metadata;
    private const string SnapshotFile = "env-snapshot.json";

    public EnvService(IEnvMetadataStore metadata)
    {
        _metadata = metadata;
    }

    public EnvVariable Get(string field)
    {
        return new EnvVariable
        {
            Field = field,
            OriginalField = field,
            Value = Environment.GetEnvironmentVariable(field, EnvironmentVariableTarget.User) ?? "",
            Comment = _metadata.GetComment(field)
        };
    }

    public void EnsureExists(string field, string defaultValue = "")
    {
        if (Environment.GetEnvironmentVariable(field, EnvironmentVariableTarget.User) == null)
            Environment.SetEnvironmentVariable(field, defaultValue, EnvironmentVariableTarget.User);
    }

    public void Update(EnvVariable variable)
    {
        var oldField = variable.OriginalField;
        var newField = variable.Field;

        if (oldField != newField)
        {
            Environment.SetEnvironmentVariable(oldField, null, EnvironmentVariableTarget.User);
        }

        Environment.SetEnvironmentVariable(
            newField,
            variable.Value,
            EnvironmentVariableTarget.User
        );

        _metadata.SetComment(newField, variable.Comment);
        variable.OriginalField = newField;
        SaveSnapshot(variable);
    }

    private void SaveSnapshot(EnvVariable changed)
    {
        var snapshot = new
        {
            Time = DateTime.Now,
            Changed = changed,
            All = Environment.GetEnvironmentVariables(EnvironmentVariableTarget.User)
        };

        var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(SnapshotFile, json);
    }
}
