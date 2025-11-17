using System.Net.Mime;
using System.Text;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestCore.Models;
using RestCore.Services.Constants;
using RestCoreCache.Services;

namespace RestCore.Services.RequestService;

public class RequestService : IRequestService
{
    private readonly HttpClient _httpClient;
    private readonly IHybridCacheService _hybridCacheService;
    private readonly ILogger _logger;
    private IOfflineStorageService _offlineStorageService;

    public RequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _offlineStorageService = new OfflineStorageService(null);
    }

    public RequestService(HttpClient httpClient,
        ILogger logger,
        IHybridCacheService? hybridCacheService)
    {
        _httpClient = httpClient;
        _logger = logger;
        _hybridCacheService = hybridCacheService;
        _offlineStorageService = new OfflineStorageService(logger);
    }

    public async Task<ApiResponse<TResponse>> Send<TResponse>(HttpMethod method, ApiRequest request)
    {
        try
        {
            if (request.CacheSettings is { IsEnabled: true })
                return await HandleCachedRequest<TResponse>(method, request, request.CacheSettings.ExpireTime);

            return await MakeRequestAndLog<TResponse>(method, request);
        }
        catch
        {
            return CheckForOfflineSettings<TResponse>(request);
        }
    }

    public async Task<ApiResponse<HttpResponseMessage>> Send(HttpMethod method, ApiRequest request)
    {
        return await Send<HttpResponseMessage>(method, request);
    }

    public async Task<HttpResponseMessage> SendBaseRequest(HttpMethod httpMethod, ApiRequest request)
    {
        var httpRequestMessage = CreateHttpRequestMessage(httpMethod, request);

        var httpResponseMessage = await _httpClient.SendAsync(httpRequestMessage, request.CancellationToken)
            .ConfigureAwait(false);

        return httpResponseMessage;
    }

    private async Task<ApiResponse<TResponse>> HandleCachedRequest<TResponse>(HttpMethod method, ApiRequest request,
        TimeSpan expireTime)
    {
        if (_hybridCacheService == null) return new ApiResponse<TResponse>(string.Empty);
        ApiResponse<TResponse> response = null;

        try
        {
            var cacheValue = await _hybridCacheService.GetAsync<TResponse>(request.CacheSettings.Key);

            if (cacheValue != null)
                return new ApiResponse<TResponse>(cacheValue);

            response = await MakeRequestAndLog<TResponse>(method, request);
            var contentAsString = response.ContentAsString;
            await _hybridCacheService.AddAsync(request.CacheSettings.Key, contentAsString, expireTime);

            return new ApiResponse<TResponse>(contentAsString);
        }
        catch (Exception e)
        {
            if (response != null)
                return response;

            return await MakeRequestAndLog<TResponse>(method, request);
        }
    }

    private ApiResponse<TResponse> CheckForOfflineSettings<TResponse>(ApiRequest request)
    {
        if (request.SaveForOfflineSettings is not { IsEnabled: true })
            return new ApiResponse<TResponse>(string.Empty);
        try
        {
            _offlineStorageService ??= new OfflineStorageService(_logger);

            var savedValue = _offlineStorageService.GetByKey(request.SaveForOfflineSettings.Key);
            return new ApiResponse<TResponse>(savedValue);
        }
        catch (Exception e)
        {
            _logger?.LogError(e, "Error occurred while saving for offline settings");
            return new ApiResponse<TResponse>(string.Empty);
        }
    }

    private HttpRequestMessage CreateHttpRequestMessage(HttpMethod method, ApiRequest request)
    {
        var requestMessage =
            new HttpRequestMessage(method, new Uri($"{_httpClient.BaseAddress?.AbsoluteUri}{request.Resource}"))
                { Content = method != HttpMethod.Get ? CreateStringContent(request) : null };

        if (request.Headers == null) return requestMessage;

        foreach (var (key, value) in request.Headers)
            requestMessage.Headers.Add(key, value.ToString());

        return requestMessage;
    }

    private static HttpContent CreateStringContent(ApiRequest request)
    {
        var dataAsString = request.Payload == null ? string.Empty : JsonConvert.SerializeObject(request.Payload);
        return new StringContent(dataAsString, Encoding.UTF8, MediaTypeNames.Application.Json);
    }

    private async Task<ApiResponse<TResponse>> MakeRequestAndLog<TResponse>(HttpMethod method, ApiRequest request)
    {
        if (request.IsLogEnabled)
            _logger?.LogInformation("{Method} Request: {@Payload}", request.Source, request.Payload);

        var response =
            new ApiResponse<TResponse>(await SendBaseRequest(method, request), request.CancellationToken);

        if (request.SaveForOfflineSettings is { IsEnabled: true })
            _offlineStorageService.SaveChangesOnValue(request.SaveForOfflineSettings.Key, response.ContentAsString,
                request.SaveForOfflineSettings.ExpireTime);

        if (request.IsLogEnabled)
            _logger?.LogInformation("{Method} Response: {@Payload}", request.Source, response);

        return response;
    }
}