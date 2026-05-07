using DZ_RedisBroker.Models;
using RedisBrokerBus.Core.Interface.Responders;

namespace DZ_RedisBroker.Services.Responders;

public class DemoResponder : IRedisResponder<DemoRequest, DemoResponse>
{
    public Task<DemoResponse> HandleAsync(DemoRequest request)
    {
        Console.WriteLine($"Received request for name: {request.Name}");

        var response = new DemoResponse
        {
            Id = Guid.NewGuid(),
            Name = $"Processed: {request.Name}"
        };

        Console.WriteLine($"Sending response: {response.Id} - {response.Name}");
        return Task.FromResult(response);
    }
}