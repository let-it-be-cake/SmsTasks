namespace SmsTask.WPF.Services.Abstractions;

public interface IEnvMetadataStore
{
    string? GetComment(string field);
    void SetComment(string field, string? comment);
}