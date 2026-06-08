using SmsTask.Models;
using System.Collections.Generic;

namespace SmsTask.Services.Abstractions;

/// <summary>
/// Abstraction for parsing server responses.
/// </summary>
internal interface IResponseParser
{
    /// <summary>
    /// Parses a GetMenu response.
    /// </summary>
    /// <param name="responseContent">The raw response content.</param>
    /// <returns>List of menu items.</returns>
    /// <exception cref="Exceptions.ServerResponseParsingException">Thrown when parsing fails.</exception>
    /// <exception cref="Exceptions.ServerException">Thrown when server returns an error.</exception>
    List<MenuItem> ParseGetMenuResponse(string responseContent);

    /// <summary>
    /// Parses a PlaceOrder response.
    /// </summary>
    /// <param name="responseContent">The raw response content.</param>
    /// <returns>True if order was accepted.</returns>
    /// <exception cref="Exceptions.ServerResponseParsingException">Thrown when parsing fails.</exception>
    /// <exception cref="Exceptions.ServerException">Thrown when server returns an error.</exception>
    bool ParsePlaceOrderResponse(string responseContent);
}
