using RestCore.Models;

namespace RestCore.Services.RequestService;

public interface IRequestService
{
    Task<ApiResponse<HttpResponseMessage>> Send(HttpMethod method, ApiRequest request);
    Task<ApiResponse<TResponse>> Send<TResponse>(HttpMethod method, ApiRequest request);
    Task<HttpResponseMessage> SendBaseRequest(HttpMethod httpMethod, ApiRequest request);
}