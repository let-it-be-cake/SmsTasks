using Newtonsoft.Json;
using SmsTask.gRPC.Exceptions;
using SmsTask.gRPC.Models;
using SmsTask.gRPC.Services.Abstractions;

namespace SmsTask.gRPC.Services.Implementations;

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
