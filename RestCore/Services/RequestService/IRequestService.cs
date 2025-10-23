using RestCore.Models;

namespace RestCore.RequestService;

public interface IRequestService
{
    Task<ApiResponse<TResponse>> Send<TResponse>(HttpMethod method, ApiRequest request);
    Task<HttpResponseMessage> SendBaseRequest(HttpMethod httpMethod, ApiRequest request);
}