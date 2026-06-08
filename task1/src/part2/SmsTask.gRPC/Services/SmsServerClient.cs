using Grpc.Core;
using Grpc.Net.Client;
using SmsTask.gRPC.Configuration;
using SmsTask.gRPC.Exceptions;
using SmsTask.gRPC.Models;
using SmsTask.gRPC.Protos;
using SmsTask.gRPC.Services.Abstractions;
using SmsTask.gRPC.Services.Implementations.Validator;

namespace SmsTask.gRPC.Services;

/// <summary>
/// Client service for communicating with the SMS server via gRPC.
/// </summary>
public class SmsServerClient : ISmsServerClient, IDisposable
{
    private GrpcChannel? _channel;
    private MenuService.MenuServiceClient? _grpcClient;
    private readonly Config _configuration;
    private readonly IValidator<Order> _orderValidator;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the SmsServerClient with configuration.
    /// </summary>
    /// <param name="configuration">The configuration settings for the client.</param>
    /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
    public SmsServerClient(Config configuration)
        : this(configuration, new OrderValidator(), new ConfigurationValidator())
    {
    }

    /// <summary>
    /// Initializes a new instance of the SmsServerClient with configuration and validators.
    /// This constructor is useful for advanced scenarios and testing.
    /// </summary>
    /// <param name="configuration">The configuration settings for the client.</param>
    /// <param name="orderValidator">The validator implementation for orders.</param>
    /// <param name="configValidator">The validator implementation for configuration.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when configuration is invalid.</exception>
    private SmsServerClient(
        Config configuration,
        IValidator<Order> orderValidator,
        IValidator<Config> configValidator)
    {
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));
        if (orderValidator == null) throw new ArgumentNullException(nameof(orderValidator));
        if (configValidator == null) throw new ArgumentNullException(nameof(configValidator));

        configValidator.ValidateAndThrow(configuration);

        _configuration = configuration;
        _orderValidator = orderValidator;
        _disposed = false;
    }

    private GrpcChannel GetChannel()
    {
        if (_channel != null && _channel.State != ConnectivityState.Shutdown)
        {
            return _channel;
        }

        var grpcChannelOptions = new GrpcChannelOptions
        {
            Credentials = ChannelCredentials.Insecure,
            MaxReceiveMessageSize = 16 * 1024 * 1024,
            MaxSendMessageSize = 16 * 1024 * 1024,
        };

        _channel = GrpcChannel.ForAddress(BuildGrpcUrl(), grpcChannelOptions);
        return _channel;
    }

    private MenuService.MenuServiceClient GetGrpcClient()
    {
        if (_grpcClient != null)
        {
            return _grpcClient;
        }

        var channel = GetChannel();
        _grpcClient = new MenuService.MenuServiceClient(channel);
        return _grpcClient;
    }

    /// <inheritdoc/>
    public async Task<List<Models.MenuItem>> GetMenuAsync(bool includePrice = true, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        try
        {
            var client = GetGrpcClient();

            // Create timeout
            var deadline = DateTime.UtcNow.Add(_configuration.Timeout);
            var callOptions = new CallOptions(deadline: deadline, cancellationToken: cancellationToken);

            var request = new GetMenuRequest
            {
                IncludePrice = includePrice
            };

            var response = await client.GetMenuAsync(request, callOptions);

            // Convert protobuf MenuItem to domain MenuItem
            var menuItems = response.MenuItems
                .Select(item => new Models.MenuItem
                {
                    Id = item.Id,
                    Article = item.Article,
                    Name = item.Name,
                    Price = item.Price,
                    IsWeighted = item.IsWeighted,
                    FullPath = item.FullPath,
                    Barcodes = [.. item.Barcodes]
                })
                .ToList();

            return menuItems;
        }
        catch (RpcException ex)
            when (ex.StatusCode == StatusCode.Cancelled
            || ex.StatusCode == StatusCode.DeadlineExceeded)
        {
            throw new ServerCommunicationException(
                $"GetMenu request was cancelled or timed out after {_configuration.Timeout.TotalSeconds} seconds.",
                ex);
        }
        catch (RpcException ex)
        {
            throw new ServerCommunicationException(
                $"Failed to get menu: {ex.Message}",
                ex);
        }
        catch (Exception ex)
        {
            throw new ServerCommunicationException(
                $"Unexpected error during GetMenu request: {ex.Message}",
                ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        _orderValidator.ValidateAndThrow(order);

        try
        {
            var client = GetGrpcClient();

            // Create timeout
            var deadline = DateTime.UtcNow.Add(_configuration.Timeout);
            var callOptions = new CallOptions(deadline: deadline, cancellationToken: cancellationToken);

            // Convert domain Order to protobuf SendOrderRequest
            var request = new SendOrderRequest
            {
                OrderId = order.OrderId.ToString()
            };

            foreach (var item in order.MenuItems)
            {
                request.MenuItems.Add(new Protos.OrderItem
                {
                    Id = item.Id,
                    Quantity = item.Quantity.ToString()
                });
            }

            var response = await client.SendOrderAsync(request, callOptions);

            return response.Success;
        }
        catch (RpcException ex)
            when (ex.StatusCode == StatusCode.Cancelled
            || ex.StatusCode == StatusCode.DeadlineExceeded)
        {
            throw new ServerCommunicationException(
                $"SendOrder request was cancelled or timed out after {_configuration.Timeout.TotalSeconds} seconds.",
                ex);
        }
        catch (RpcException ex)
        {
            throw new ServerCommunicationException(
                $"Failed to send order: {ex.Message}",
                ex);
        }
        catch (Exception ex)
        {
            throw new ServerCommunicationException(
                $"Unexpected error during SendOrder request: {ex.Message}",
                ex);
        }
    }

    private string BuildGrpcUrl()
    {
        var baseUrl = _configuration.BaseUrl.TrimEnd('/');
        return baseUrl;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(SmsServerClient));
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _channel?.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    ~SmsServerClient()
    {
        Dispose();
    }
}
