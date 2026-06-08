using Newtonsoft.Json;
using SmsTask.Services.Abstractions;

namespace SmsTask.Services.Implementations;

/// <summary>
/// Builds API requests for the SMS server.
/// </summary>
/// <remarks>For testing and easier replacement if necessary.</remarks>
internal class RequestBuilder : IRequestBuilder
{
    public string BuildGetMenuRequest(bool includePrice)
    {
        var request = new
        {
            Command = "GetMenu",
            CommandParameters = new { WithPrice = includePrice }
        };

        return JsonConvert.SerializeObject(request);
    }

    public string BuildSendOrderRequest(string orderJson)
    {
        var orderObject = JsonConvert.DeserializeObject(orderJson);
        var request = new
        {
            Command = "SendOrder",
            CommandParameters = orderObject
        };

        return JsonConvert.SerializeObject(request);
    }
}
