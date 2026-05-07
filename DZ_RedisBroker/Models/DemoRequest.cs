namespace DZ_RedisBroker.Models;

public class DemoRequest
{
    public string Name { get; set; }
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();
}