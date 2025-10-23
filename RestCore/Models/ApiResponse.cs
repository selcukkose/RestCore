using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace RestCore.Models;

public class ApiResponse<T>
{
    private readonly string _contentAsString = string.Empty;

    public ApiResponse(HttpResponseMessage? responseMessage,
        CancellationToken cancellationToken)
    {
        if (responseMessage == null)
        {
            IsSuccessful = false;
            return;
        }


        _contentAsString = responseMessage.Content.ReadAsStringAsync(cancellationToken).Result;
        Content = DeserializeContent(ContentAsString);
        Headers = responseMessage.Headers;
        IsSuccessful = responseMessage.IsSuccessStatusCode;
    }

    public ApiResponse(string contentAsString)
    {
        if (string.IsNullOrEmpty(contentAsString))
        {
            IsSuccessful = false;
            return;
        }

        _contentAsString = contentAsString;
        Content = DeserializeContent(ContentAsString);
        IsSuccessful = true;
    }

    public ApiResponse(T content)
    {
        Content = content;
        IsSuccessful = true;
    }

    private T? DeserializeContent(string content)
    {
        try
        {
            return JsonConvert.DeserializeObject<T>(content);
        }
        catch
        {
            return (T?)(object)content;
        }
    }

    public T? Content { get; set; }

    public string ContentAsString => !string.IsNullOrEmpty(_contentAsString)
        ? _contentAsString
        : JsonConvert.SerializeObject(Content);

    public HttpResponseHeaders Headers { get; set; }
    public bool IsSuccessful { get; set; }
}