using DZ_RedisBroker.Models;
using DZ_RedisBroker.Services.Responders;
using Microsoft.AspNetCore.Mvc;
using RedisBrokerBus.Core.Broker.Request_Response;

namespace DZ_RedisBroker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestReplyController : ControllerBase
{
    private readonly IRedisRequest _redisRequest;

    public RequestReplyController(IRedisRequest redisRequest)
    {
        _redisRequest = redisRequest;
    }

    [HttpPost]
    public async Task<IActionResult> SendRequest([FromBody] DemoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Name))
            return BadRequest("Name is required.");

        // Отправляем запрос и ждем ответ
        var response = await _redisRequest.RequestAsync<DemoRequest, DemoResponse>(
            "request-channel", request, TimeSpan.FromSeconds(30));

        Console.WriteLine($"Received reply: {response.Id} - {response.Name}");

        return Ok(new
        {
            RequestName = request.Name,
            ResponseId = response.Id,
            ResponseName = response.Name
        });
    }
}