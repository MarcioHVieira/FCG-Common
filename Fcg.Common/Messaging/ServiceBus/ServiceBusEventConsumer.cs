using Fcg.Common.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace Fcg.Common.Messaging.ServiceBus
{
    public class ServiceBusEventConsumer<TEvent> : IEventConsumer<TEvent>, IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _entityName;
        private readonly string _connectionName;
        private readonly string _subscriptionName;
        private readonly bool _isTopic;
        private readonly Func<IServiceProvider, TEvent, Task> _eventHandler;
        private readonly ServiceBusSettings _settings;

        private ServiceBusClient? _client;
        private ServiceBusProcessor? _processor;

        public ServiceBusEventConsumer(
            IServiceScopeFactory scopeFactory,
            string entityKey,
            Func<IServiceProvider, TEvent, Task> eventHandler,
            ServiceBusSettings settings,
            bool isTopic = false)
        {
            _scopeFactory = scopeFactory;
            _settings = settings;
            _connectionName = settings.ConnectionString;
            _eventHandler = eventHandler;
            _isTopic = isTopic;
            _subscriptionName = settings.SubscriptionName;

            if (isTopic)
            {
                if (settings.Topics == null || !settings.Topics.TryGetValue(entityKey, out _entityName))
                    throw new ArgumentException($"Chave de tópico '{entityKey}' não encontrada em ServiceBusSettings.Topics.");
                if (string.IsNullOrWhiteSpace(_subscriptionName))
                    throw new ArgumentException("SubscriptionName deve ser informado para consumo de tópico.");
            }
            else
            {
                if (settings.Queues == null || !settings.Queues.TryGetValue(entityKey, out _entityName))
                    throw new ArgumentException($"Chave de fila '{entityKey}' não encontrada em ServiceBusSettings.Queues.");
            }
        }

        public void Start()
        {
            _client = new ServiceBusClient(_settings.ConnectionString);

            if (_isTopic)
            {
                _processor = _client.CreateProcessor(_entityName, _subscriptionName, new ServiceBusProcessorOptions());
            }
            else
            {
                _processor = _client.CreateProcessor(_entityName, new ServiceBusProcessorOptions());
            }

            _processor.ProcessMessageAsync += async args =>
            {
                var json = args.Message.Body.ToString();
                TEvent? evento = default;

                try
                {
                    evento = JsonSerializer.Deserialize<TEvent>(json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO] Falha ao desserializar mensagem do Service Bus '{_entityName}': {ex.Message}");
                    return;
                }

                Console.WriteLine($"[LOG] Evento recebido do Azure Service Bus ({_entityName}): {json}");

                using var scope = _scopeFactory.CreateScope();
                await _eventHandler(scope.ServiceProvider, evento!);

                await args.CompleteMessageAsync(args.Message);
            };

            _processor.ProcessErrorAsync += args =>
            {
                Console.WriteLine($"[ERROR] Azure Service Bus ({_entityName}): {args.Exception}");
                return Task.CompletedTask;
            };

            _processor.StartProcessingAsync().GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            _processor?.DisposeAsync().AsTask().Wait();
            _client?.DisposeAsync().AsTask().Wait();
        }
    }
}
