using Newtonsoft.Json;
using SmsTask.Exceptions;
using SmsTask.Models;
using SmsTask.Services.Abstractions;
using System;
using System.Collections.Generic;

namespace SmsTask.Services.Implementations;

/// <summary>
/// Parses responses from the SMS server.
/// </summary>
/// <remarks>For testing and easier replacement if necessary.</remarks>
internal class ResponseParser : IResponseParser
{
    public List<MenuItem> ParseGetMenuResponse(string responseContent)
    {
        try
        {
            var response = JsonConvert.DeserializeObject<ApiResponse<MenuData>>(responseContent);

            if (response == null)
            {
                throw new ServerResponseParsingException(
                    "Failed to deserialize GetMenu response: response object is null.",
                    responseContent);
            }

            if (!response.Success)
            {
                throw new ServerException(
                    $"Server failed to process GetMenu request.",
                    response.ErrorMessage ?? "Unknown error",
                    response.Command ?? "GetMenu");
            }

            return response.Data?.MenuItems ?? new List<MenuItem>();
        }
        catch (JsonException ex)
        {
            throw new ServerResponseParsingException(
                "Failed to deserialize GetMenu response: invalid JSON format.",
                responseContent,
                ex);
        }
        catch (ServerException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ServerResponseParsingException(
                $"Unexpected error while parsing GetMenu response: {ex.Message}",
                responseContent,
                ex);
        }
    }

    public bool ParsePlaceOrderResponse(string responseContent)
    {
        try
        {
            var response = JsonConvert.DeserializeObject<ApiResponse>(responseContent);

            if (response == null)
            {
                throw new ServerResponseParsingException(
                    "Failed to deserialize PlaceOrder response: response object is null.",
                    responseContent);
            }

            if (!response.Success)
            {
                throw new ServerException(
                    $"Server failed to process PlaceOrder request.",
                    response.ErrorMessage ?? "Unknown error",
                    response.Command ?? "PlaceOrder");
            }

            return true;
        }
        catch (JsonException ex)
        {
            throw new ServerResponseParsingException(
                "Failed to deserialize PlaceOrder response: invalid JSON format.",
                responseContent,
                ex);
        }
        catch (ServerException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ServerResponseParsingException(
                $"Unexpected error while parsing PlaceOrder response: {ex.Message}",
                responseContent,
                ex);
        }
    }
}
