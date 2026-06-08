using SmsTask.gRPC.Configuration;
using SmsTask.gRPC.Services.Abstractions;

namespace SmsTask.gRPC.Services.Implementations.Validator;

/// <summary>
/// Validates configuration.
/// </summary>
internal class ConfigurationValidator : IValidator<Config>
{
    public void ValidateAndThrow(Config config)
    {
        if (config == null)
        {
            throw new ArgumentNullException(nameof(config), "Configuration cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(config.BaseUrl))
        {
            throw new InvalidOperationException("BaseUrl is required and cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(config.EndpointPath))
        {
            throw new InvalidOperationException("EndpointPath is required and cannot be empty.");
        }

        if (!Uri.TryCreate(config.BaseUrl, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"BaseUrl '{config.BaseUrl}' is not a valid absolute URI.");
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException("BaseUrl must use HTTP or HTTPS scheme.");
        }
    }
}
