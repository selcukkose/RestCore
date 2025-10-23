using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestCore.Models;
using RestCore.RequestService;
using RestCoreCache.Services;
using RestCoreTest.Responses;

namespace RestCoreTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController(IHybridCacheService hybridCacheService) : ControllerBase
    {
        
        [HttpGet("get-request")]
        public async Task<IActionResult> GetTest()
        {
            var httpClient = new HttpClient()
            {
                BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
            };
            var req = new RequestService(httpClient, null, hybridCacheService);
            var res = await req.Send<List<TestResponse>>(HttpMethod.Get, new ApiRequest()
            {
                Resource = "posts",
                Source = "TestController",
                IsLogEnabled = false,
                CacheSettings = new StorageItem()
                {
                    IsEnabled = true,
                    ExpireTime = new TimeSpan(0, 10, 0),
                    Key = "test-get-request"
                },
                SaveForOfflineSettings = new StorageItem()
                {
                    IsEnabled = true,
                    Key = "test-get-request",
                    ExpireTime = new TimeSpan(0, 10, 0),
                }
            });
            return Ok(res.Content);
        }
    }
}
