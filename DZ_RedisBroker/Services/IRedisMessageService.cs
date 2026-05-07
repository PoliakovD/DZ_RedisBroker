namespace DZ_RedisBroker.Services;

public interface IRedisMessageService
{
    Task PublishAsync<T>(string channel, T message);
    Task SubscribeAsync<T>(string channel, Action<T> handler);
}