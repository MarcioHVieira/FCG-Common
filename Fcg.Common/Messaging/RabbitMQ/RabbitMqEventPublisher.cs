using System.Text;
using System.Text.Json;
using Fcg.Common.Messaging.Abstractions;
using RabbitMQ.Client;

namespace Fcg.Common.Messaging.RabbitMQ
{
    public class RabbitMqEventPublisher : IEventPublisher
    {
        private readonly IConnection _connection;
        private readonly RabbitMqSettings _settings;

        public RabbitMqEventPublisher(IConnection connection, RabbitMqSettings settings)
        {
            _connection = connection;
            _settings = settings;
        }

        public Task PublishAsync<T>(T evento, string queueKey)
        {
            if (_settings.Queues == null || !_settings.Queues.TryGetValue(queueKey, out var queueName))
                throw new ArgumentException($"Chave de fila '{queueKey}' não encontrada em RabbitMqSettings.Queues.");

            using var channel = _connection.CreateModel();

            channel.QueueDeclare(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(evento, options));

            channel.BasicPublish(
                exchange: "",
                routingKey: queueName,
                basicProperties: null,
                body: body
            );

            Console.WriteLine($"Enviando evento para RabbitMQ ({queueName}): {JsonSerializer.Serialize(evento)}");

            return Task.CompletedTask;
        }
    }
}
