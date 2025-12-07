using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace SmartOrderSystem.Shared.Messaging
{
    public class RabbitMqPublisher : IMessagePublisher
    {
        private readonly RabbitMqSettings _settings;

        public RabbitMqPublisher(RabbitMqSettings settings)
        {
            _settings = settings;
        }

        public void Publish<T>(T message, string routingKey)
        {
            Console.WriteLine($"[RabbitMqPublisher] Publishing message of type {typeof(T).Name} with routing key '{routingKey}'");
            var factory = new ConnectionFactory()
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.ExchangeDeclare(exchange: "order_exchange", type: ExchangeType.Topic);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            channel.BasicPublish(
                exchange: "order_exchange",
                routingKey: routingKey,
                basicProperties: null,
                body: body
            );

            Console.WriteLine("[RabbitMqPublisher] Published.");
        }
    }
}
