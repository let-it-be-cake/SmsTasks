using SmsTask.WPF.Services.Abstractions;
using System.IO;
using System.Text.Json;

namespace SmsTask.WPF.Services.Implementations;

internal class EnvMetadataStore : IEnvMetadataStore
{
    private const string FileName = "env-metadata.json";

    private Dictionary<string, string> _comments = new();

    public EnvMetadataStore()
    {
        Load();
    }

    public string? GetComment(string field)
    {
        return _comments.TryGetValue(field, out var comment)
            ? comment
            : null;
    }

    public void SetComment(string field, string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            _comments.Remove(field);
        }
        else
        {
            _comments[field] = comment;
        }

        Save();
    }

    private void Load()
    {
        if (!File.Exists(FileName))
            return;

        var json = File.ReadAllText(FileName);
        _comments = JsonSerializer.Deserialize<Dictionary<string, string>>(json)
                        ?? new();
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_comments, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(FileName, json);
    }
}

