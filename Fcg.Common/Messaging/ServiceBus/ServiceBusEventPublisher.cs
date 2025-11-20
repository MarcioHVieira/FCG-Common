using Azure.Messaging.ServiceBus;
using System.Text.Json;
using System.Threading.Tasks;

namespace Fcg.Common.Messaging.ServiceBus
{
    public class ServiceBusEventPublisher<TEvent>
    {
        private readonly ServiceBusSettings _settings;
        private readonly string _entityName;
        private readonly bool _isTopic;

        public ServiceBusEventPublisher(ServiceBusSettings settings, string entityKey, bool isTopic = false)
        {
            _settings = settings;
            _isTopic = isTopic;

            if (isTopic)
            {
                if (settings.Topics == null || !settings.Topics.TryGetValue(entityKey, out _entityName))
                    throw new ArgumentException($"Chave de tópico '{entityKey}' não encontrada em ServiceBusSettings.Topics.");
            }
            else
            {
                if (settings.Queues == null || !settings.Queues.TryGetValue(entityKey, out _entityName))
                    throw new ArgumentException($"Chave de fila '{entityKey}' não encontrada em ServiceBusSettings.Queues.");
            }
        }

        public async Task PublishAsync(TEvent evento)
        {
            var client = new ServiceBusClient(_settings.ConnectionString);
            var sender = client.CreateSender(_entityName);

            var json = JsonSerializer.Serialize(evento);
            var message = new ServiceBusMessage(json);

            await sender.SendMessageAsync(message);

            await sender.DisposeAsync();
            await client.DisposeAsync();
        }
    }
}