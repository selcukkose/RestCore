using System.Text;
using Newtonsoft.Json;
using RestCore.Models;

namespace RestCore.Models;

public readonly struct RequestMessage(HttpMethod method, ApiRequest request, HttpClient httpClient)
{
    public HttpRequestMessage CreateHttpRequestMessage()
    {
        var requestMessage =
            new HttpRequestMessage(method, new Uri($"{httpClient.BaseAddress?.AbsoluteUri}{request.Resource}"))
                { Content = CreateStringContent() };

        if (request.Headers == null) return requestMessage;

        foreach (var (key, value) in request.Headers)
            requestMessage.Headers.Add(key, value.ToString());

        return requestMessage;
    }

    private HttpContent CreateStringContent()
    {
        var dataAsString = request.Payload == null ? string.Empty : JsonConvert.SerializeObject(request.Payload);
        return new StringContent(dataAsString, Encoding.UTF8, "application/json");
    }
}