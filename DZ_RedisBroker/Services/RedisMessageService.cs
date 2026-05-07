using RedisBrokerBus.Core.Broker.Producer_Consumer;

namespace DZ_RedisBroker.Services;

public class RedisMessageService: IRedisMessageService
{
    private readonly IRedisPublisher _publisher;
    private readonly IRedisSubscriber _subscriber;

    public RedisMessageService(IRedisPublisher publisher, IRedisSubscriber subscriber)
    {
        _publisher = publisher;
        _subscriber = subscriber;
    }

    public async Task PublishAsync<T>(string channel, T message)
    {
        await _publisher.PublishAsync(channel, message);
        Console.WriteLine($"Message published to channel '{channel}'");
    }

    public async Task SubscribeAsync<T>(string channel, Action<T> handler)
    {
        await _subscriber.SubscribeAsync<T>(channel, handler);
        Console.WriteLine($"Subscribed to channel '{channel}' for type {typeof(T).Name}");
    }
}