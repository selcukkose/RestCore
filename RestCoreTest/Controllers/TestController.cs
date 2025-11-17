using Microsoft.AspNetCore.Mvc;
using RestCore.Models;
using RestCore.Services.RequestService;
using RestCoreCache.Services;
using RestCoreTest.Responses;

namespace RestCoreTest.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController(IHybridCacheService hybridCacheService) : ControllerBase
{
    [HttpGet("get-request")]
    public async Task<IActionResult> GetTest()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };
        var req = new RequestService(httpClient, null, hybridCacheService);
        var res = await req.Send<List<TestResponse>>(HttpMethod.Get, new ApiRequest
        {
            Resource = "posts",
            Source = "TestController",
            IsLogEnabled = false,
            CacheSettings = new StorageItem
            {
                IsEnabled = true,
                ExpireTime = new TimeSpan(0, 10, 0),
                Key = "test-get-request"
            },
            SaveForOfflineSettings = new StorageItem
            {
                IsEnabled = true,
                Key = "test-get-request",
                ExpireTime = new TimeSpan(0, 0, 30)
            }
        });
        return Ok(res.Content);
    }

    [HttpPost("post-request")]
    public async Task<IActionResult> PostTest()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };
        var req = new RequestService(httpClient, null, hybridCacheService);
        var res = await req.Send(HttpMethod.Post, new ApiRequest
        {
            Resource = "posts",
            Source = "TestController",
            IsLogEnabled = false,
            Payload = new
            {
                UserId = 1,
                Title = "sunt aut facere repellat provident occaecati excepturi optio reprehenderit",
                Body = "Selamlar!"
            }
        });
        return Ok(res.Content);
    }

    [HttpPut("put-request")]
    public async Task<IActionResult> PutTest()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };
        var req = new RequestService(httpClient, null, hybridCacheService);
        var res = await req.Send(HttpMethod.Put, new ApiRequest
        {
            Resource = "posts/1",
            Source = "TestController",
            IsLogEnabled = false,
            Payload = new
            {
                UserId = 1,
                Title = "sunt aut facere repellat provident occaecati excepturi optio reprehenderit",
                Body = "Selamlar!"
            }
        });
        return Ok(res.Content);
    }

    [HttpPatch("patch-request")]
    public async Task<IActionResult> PatchTest()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };
        var req = new RequestService(httpClient, null, hybridCacheService);
        var res = await req.Send(HttpMethod.Patch, new ApiRequest
        {
            Resource = "posts/1",
            Source = "TestController",
            IsLogEnabled = false,
            Payload = new
            {
                UserId = 1,
                Title = "sunt aut facere repellat provident occaecati excepturi optio reprehenderit",
                Body = "Selamlar!"
            }
        });
        return Ok(res.Content);
    }

    [HttpDelete("delete-request")]
    public async Task<IActionResult> DeleteTest()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
        };
        var req = new RequestService(httpClient, null, hybridCacheService);
        var res = await req.Send(HttpMethod.Delete, new ApiRequest
        {
            Resource = "posts/1",
            Source = "TestController",
            IsLogEnabled = false,
            Payload = new
            {
                UserId = 1,
                Title = "sunt aut facere repellat provident occaecati excepturi optio reprehenderit",
                Body = "Selamlar!"
            }
        });
        return Ok(res.Content);
    }
}