namespace SmsTask.gRPC.Services.Abstractions;

/// <summary>
/// Abstraction for building server API requests.
/// </summary>
internal interface IRequestBuilder
{
    /// <summary>
    /// Builds a GetMenu request.
    /// </summary>
    /// <param name="includePrice">Whether to include prices.</param>
    /// <returns>JSON string containing the request.</returns>
    string BuildGetMenuRequest(bool includePrice);

    /// <summary>
    /// Builds a PlaceOrder request.
    /// </summary>
    /// <param name="orderJson">JSON representation of the order.</param>
    /// <returns>JSON string containing the request.</returns>
    string BuildSendOrderRequest(string orderJson);
}
