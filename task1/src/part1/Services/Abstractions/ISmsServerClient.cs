using SmsTask.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmsTask.Services.Abstractions;

/// <summary>
/// Abstraction for SMS server client operations.
/// </summary>
public interface ISmsServerClient
{
    /// <summary>
    /// Retrieves the menu items from the server.
    /// </summary>
    /// <param name="includePrice">Whether to include prices in the response.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>List of menu items if successful.</returns>
    Task<List<MenuItem>> GetMenuAsync(bool includePrice = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an order to the server.
    /// </summary>
    /// <param name="order">The order to send.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>True if the order was accepted by the server.</returns>
   Task<bool> SendOrderAsync(Order order, CancellationToken cancellationToken = default);
}
