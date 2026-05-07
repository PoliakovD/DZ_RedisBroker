using DZ_RedisBroker.Services;
using Microsoft.AspNetCore.Mvc;

namespace DZ_RedisBroker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessageController : ControllerBase
{
    private readonly IRedisMessageService _redisMessageService;

    public MessageController(IRedisMessageService redisMessageService)
    {
        _redisMessageService = redisMessageService;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] MessageDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto?.Text))
            return BadRequest("Message text is required.");

        await _redisMessageService.PublishAsync("demo_channel", dto);
        return Ok($"Message published: {dto.Text}");
    }
}

public class MessageDto
{
    public string Text { get; set; }
}