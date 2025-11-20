namespace Fcg.Common.Messaging.ServiceBus
{
    public class ServiceBusSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public Dictionary<string, string> Queues { get; set; } = new();
        public Dictionary<string, string> Topics { get; set; } = new();
        public string SubscriptionName { get; set; } = string.Empty;
    }
}