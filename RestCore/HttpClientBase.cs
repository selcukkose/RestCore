using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestCore.Models;
using RestCore.RequestService;
using RestCoreCache.Services;

namespace Obiwan.Clients.Core;

public abstract class HttpClientBase<T>(
    HttpClient httpClient,
    ILogger<T> logger,
    IHybridCacheService hybridCacheService)
{
     private readonly IRequestService _requestService = new RequestService(httpClient, logger, hybridCacheService);

    protected async Task<ApiResponse<TResponse>> GetAsync<TResponse>(ApiRequest request)
    {
        return  await _requestService.Send<TResponse?>(HttpMethod.Get, request);
    }

    protected async Task<ApiResponse<TResponse?>> PostAsync<TResponse>(ApiRequest request)
        where TResponse : new()
    {
        return await _requestService.Send<TResponse?>(HttpMethod.Post, request);
    }
    
    protected async Task<TResponse?> PostWithFileAsync<TResponse>(ApiRequest request)
        where TResponse : new()
    {
        ArgumentNullException.ThrowIfNull(request.File, nameof(request.File));
        using var content = new MultipartFormDataContent();
    
        var fileContent = new StreamContent(request.File.OpenReadStream())
        {
            Headers =
            {
                ContentLength = request.File.Length,
                ContentType = new MediaTypeHeaderValue(request.File.ContentType)
            }
        };
        content.Add(fileContent, "image", request.File.FileName);
    
        if (request.Headers != null)
            foreach (var header in request.Headers)
                content.Headers.Add(header.Key, (string?)header.Value);
    
        var httpResponseMessage = await _requestService.SendBaseRequest(HttpMethod.Post, request);
    
        return JsonConvert.DeserializeObject<TResponse>(await httpResponseMessage.Content.ReadAsStringAsync());
    }
    
    protected async Task<ApiResponse<TResponse?>> PatchAsync<TResponse>(ApiRequest request)
    {
        return await _requestService.Send<TResponse?>(HttpMethod.Patch, request);
    }
    
    protected async Task<ApiResponse<TResponse?>> PutAsync<TResponse>(ApiRequest request)
    {
        return await _requestService.Send<TResponse?>(HttpMethod.Put, request);
    }
}