namespace Fcg.Common.Messaging.Abstractions
{
    public interface IEventConsumer<TEvent>
    {
        void Start();
    }
}
