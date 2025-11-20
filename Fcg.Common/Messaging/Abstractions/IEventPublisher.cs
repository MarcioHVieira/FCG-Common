namespace Fcg.Common.Messaging.Abstractions
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T evento, string queueName);
    }
}
