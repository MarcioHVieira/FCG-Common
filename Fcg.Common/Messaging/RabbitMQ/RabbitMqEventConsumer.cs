using Fcg.Common.Messaging.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;
using System.Text;
using System.Text.Json;

namespace Fcg.Common.Messaging.RabbitMQ
{
    public class RabbitMqEventConsumer<TEvent> : IEventConsumer<TEvent>, IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _queueKey;
        private readonly string _queueName;
        private readonly string _connectionName;
        private readonly Func<IServiceProvider, TEvent, Task> _eventHandler;
        private readonly RabbitMqSettings _settings;

        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMqEventConsumer(
            IServiceScopeFactory scopeFactory,
            string queueKey,
            Func<IServiceProvider, TEvent, Task> eventHandler,
            RabbitMqSettings settings)
        {
            _scopeFactory = scopeFactory;
            _queueKey = queueKey;
            _settings = settings;
            _connectionName = settings.ConnectionName;
            _eventHandler = eventHandler;

            if (settings.Queues == null || !settings.Queues.TryGetValue(queueKey, out _queueName))
                throw new ArgumentException($"Queue key '{queueKey}' not found in RabbitMqSettings.Queues.");
        }

        public void Start()
        {
            var factory = new ConnectionFactory()
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            IConnection connection = null;
            var maxRetries = 20;
            var delay = TimeSpan.FromSeconds(10);

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    connection = factory.CreateConnection(_connectionName);
                    break;
                }
                catch (BrokerUnreachableException)
                {
                    if (i == maxRetries - 1) throw;
                    Thread.Sleep(delay);
                }
            }

            _connection = connection;
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                TEvent? evento = default;

                try
                {
                    evento = JsonSerializer.Deserialize<TEvent>(json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO] Falha ao desserializar mensagem da fila '{_queueName}': {ex.Message}");
                    return;
                }

                Console.WriteLine($"[LOG] Evento recebido do RabbitMQ ({_connectionName}, {_queueName}): {json}");

                using var scope = _scopeFactory.CreateScope();
                await _eventHandler(scope.ServiceProvider, evento!);
            };

            _channel.BasicConsume(queue: _queueName, autoAck: true, consumer: consumer);
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
