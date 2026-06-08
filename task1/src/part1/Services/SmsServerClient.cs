using Newtonsoft.Json;
using SmsTask.Configuration;
using SmsTask.Exceptions;
using SmsTask.Models;
using SmsTask.Services.Abstractions;
using SmsTask.Services.Implementations;
using SmsTask.Services.Implementations.Validator;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SmsTask.Services;

/// <summary>
/// Client service for communicating with the server via HTTP Basic authentication.
/// </summary>
public class SmsServerClient : ISmsServerClient, IDisposable
{
    /// <summary>
    /// Lock object for thread-safe initialization of default headers.
    /// </summary>
    private static readonly object DefaultHttpClientLock = new object();

    /// <summary>
    /// Default HttpClient instance reused across all instances.
    /// Used when user doesn't provide custom HttpClient.
    /// </summary>
    private static readonly HttpClient DefaultHttpClient;

    /// <summary>
    /// Static constructor to ensure thread-safe initialization of DefaultHttpClient.
    /// </summary>
    static SmsServerClient()
    {
        DefaultHttpClient = new HttpClient();
        DefaultHttpClient.DefaultRequestHeaders.Add("User-Agent", "SmsTask-Client/1.0");
    }

    private readonly HttpClient _httpClient;
    private readonly Config _configuration;
    private readonly IRequestBuilder _requestBuilder;
    private readonly IResponseParser _responseParser;
    private readonly IValidator<Order> _orderValidator;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the SmsServerClient with configuration.
    /// Uses a shared default HttpClient instance for efficient resource management.
    /// For production environments or advanced scenarios, consider using the overload that accepts a custom HttpClient.
    /// </summary>
    /// <param name="configuration">The configuration settings for the client.</param>
    /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
    /// <remarks>
    /// This constructor is convenient for simple scenarios but reuses a single HttpClient instance across all clients.
    /// For scenarios where you need custom HttpClient configuration (e.g., proxy settings, custom handlers),
    /// use the overload that accepts an HttpClient parameter and manage the lifecycle yourself.
    /// </remarks>
    public SmsServerClient(Config configuration)
        : this(configuration, DefaultHttpClient)
    {
    }

    /// <summary>
    /// Initializes a new instance of the SmsServerClient with configuration and HTTP client.
    /// Useful for dependency injection scenarios.
    /// </summary>
    /// <param name="configuration">The configuration settings for the client.</param>
    /// <param name="httpClient">The HTTP client instance to use for requests.</param>
    /// <exception cref="ArgumentNullException">Thrown when configuration or httpClient is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
    public SmsServerClient(Config configuration, HttpClient httpClient)
        : this(configuration,
               httpClient,
               new RequestBuilder(),
               new ResponseParser(),
               new OrderValidator(),
               new ConfigurationValidator())
    {
    }

    /// <summary>
    /// Initializes a new instance of the SmsServerClient with all dependencies.
    /// This constructor is useful for advanced scenarios and testing.
    /// </summary>
    /// <param name="configuration">The configuration settings for the client.</param>
    /// <param name="httpClient">The HTTP client instance to use for requests.</param>
    /// <param name="requestBuilder">The request builder implementation.</param>
    /// <param name="responseParser">The response parser implementation.</param>
    /// <param name="orderValidator">The validator implementation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
    private SmsServerClient(
        Config configuration,
        HttpClient httpClient,
        IRequestBuilder requestBuilder,
        IResponseParser responseParser,
        IValidator<Order> orderValidator,
        IValidator<Config> configValidator)
    {
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));
        if (httpClient == null) throw new ArgumentNullException(nameof(httpClient));
        if (requestBuilder == null) throw new ArgumentNullException(nameof(requestBuilder));
        if (responseParser == null) throw new ArgumentNullException(nameof(responseParser));
        if (orderValidator == null) throw new ArgumentNullException(nameof(orderValidator));
        if (configValidator == null) throw new ArgumentNullException(nameof(configValidator));

        configValidator.ValidateAndThrow(configuration);

        _configuration = configuration;
        _httpClient = httpClient;
        _requestBuilder = requestBuilder;
        _responseParser = responseParser;
        _orderValidator = orderValidator;
        _disposed = false;

        if (httpClient != DefaultHttpClient)
        {
            InitializeHttpClient();
        }
    }

    private void InitializeHttpClient()
    {
        lock (DefaultHttpClientLock)
        {
            if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
            {
                _httpClient.DefaultRequestHeaders.Add("User-Agent", "SmsTask-Client/1.0");
            }
        }
    }

    private async Task<HttpResponseMessage> SendAuthenticatedRequestAsync(
        HttpContent content,
        CancellationToken cancellationToken = default)
    {
        using (var timeoutCts = new CancellationTokenSource(_configuration.Timeout))
        using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            timeoutCts.Token, cancellationToken))
        {
            var request = new HttpRequestMessage(HttpMethod.Post, BuildEndpointUrl())
            {
                Content = content
            };

            var credentials = Convert.ToBase64String(
                Encoding.ASCII.GetBytes(
                    $"{_configuration.Username}:{_configuration.Password}"));

            request.Headers.Authorization = 
                new AuthenticationHeaderValue("Basic", credentials);

            return await _httpClient.SendAsync(request, linkedCts.Token);
        }
    }

    /// <inheritdoc/>
    /// <exception cref="ServerException">Thrown when the server returns an error.</exception>
    /// <exception cref="ServerCommunicationException">Thrown when HTTP communication fails.</exception>
    /// <exception cref="ServerResponseParsingException">Thrown when response parsing fails.</exception>
    public async Task<List<MenuItem>> GetMenuAsync(bool includePrice = true, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        try
        {
            var requestJson = _requestBuilder.BuildGetMenuRequest(includePrice);
            var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            var response = await SendAuthenticatedRequestAsync(content, cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            return _responseParser.ParseGetMenuResponse(responseBody);
        }
        catch (TaskCanceledException ex)
        {
            throw new ServerCommunicationException(
                $"GetMenu request was cancelled or timed out after {_configuration.Timeout.TotalSeconds} seconds.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ServerCommunicationException(
                $"Failed to send GetMenu request: {ex.Message}",
                ex);
        }
        catch (ServerException)
        {
            throw;
        }
        catch (ServerResponseParsingException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ServerCommunicationException(
                $"Unexpected error during GetMenu request: {ex.Message}",
                ex);
        }
    }

    /// <inheritdoc/>
    /// <exception cref="ObjectDisposedException">Thrown if the client has been disposed.</exception>
    /// <exception cref="ArgumentNullException">Thrown when order is null.</exception>
    /// <exception cref="ValidationException">Thrown when order validation fails.</exception>
    /// <exception cref="ServerException">Thrown when the server returns an error.</exception>
    /// <exception cref="ServerCommunicationException">Thrown when HTTP communication fails.</exception>
    /// <exception cref="ServerResponseParsingException">Thrown when response parsing fails.</exception>
    public async Task<bool> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        _orderValidator.ValidateAndThrow(order);

        try
        {
            var orderJson = JsonConvert.SerializeObject(order);
            var requestJson = _requestBuilder.BuildSendOrderRequest(orderJson);
            var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            var response = await SendAuthenticatedRequestAsync(content, cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            return _responseParser.ParsePlaceOrderResponse(responseBody);
        }
        catch (TaskCanceledException ex)
        {
            throw new ServerCommunicationException(
                $"SendOrder request was cancelled or timed out after {_configuration.Timeout.TotalSeconds} seconds.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ServerCommunicationException(
                $"Failed to send order: {ex.Message}",
                ex);
        }
        catch (ServerException)
        {
            throw;
        }
        catch (ServerResponseParsingException)
        {
            throw;
        }
        catch (ValidationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ServerCommunicationException(
                $"Unexpected error during SendOrder request: {ex.Message}",
                ex);
        }
    }

    private string BuildEndpointUrl()
    {
        var baseUrl = _configuration.BaseUrl.TrimEnd('/');
        var endpoint = _configuration.EndpointPath.TrimStart('/');
        return $"{baseUrl}/{endpoint}";
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(
                GetType().FullName,
                "The SmsServerClient has been disposed and cannot be used.");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _httpClient?.Dispose();
            _disposed = true;
        }

        GC.SuppressFinalize(this);
    }

    ~SmsServerClient()
    {
        Dispose();
    }
}
