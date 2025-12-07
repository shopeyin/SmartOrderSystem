using System.Text;
using System.Text.Json;
using InventoryService.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SmartOrderSystem.Shared.Events;

namespace InventoryService.Consumers
{
    public class OrderEventsConsumer : BackgroundService
    {
        private readonly ILogger<OrderEventsConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private IConnection _connection;
        private IModel _channel;

        private const string ExchangeName = "order_exchange";
        private const string QueueName = "inventory-service-queue";

        public OrderEventsConsumer(ILogger<OrderEventsConsumer> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;

            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                DispatchConsumersAsync = true
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: false);

            _channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            // Bind queue to routing keys
            _channel.QueueBind(QueueName, ExchangeName, "order.paid");
            _channel.QueueBind(QueueName, ExchangeName, "order.failed");

            _logger.LogInformation("InventoryService queue declared and bound.");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.Received += async (sender, args) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(args.Body.ToArray());
                    _logger.LogInformation($"Event received: {body}");

                    var routingKey = args.RoutingKey;

                    using var scope = _scopeFactory.CreateScope();
                    var inventoryService = scope.ServiceProvider.GetRequiredService<IInventoryServices>();

                    if (routingKey == "order.paid")
                    {
                        var evt = JsonSerializer.Deserialize<OrderPaidEvent>(body);
                        await inventoryService.CommitStockAsync(evt.OrderId);
                    }
                    else if (routingKey == "order.failed")
                    {
                        var evt = JsonSerializer.Deserialize<OrderFailedEvent>(body);
                        await inventoryService.ReleaseStockAsync(evt.OrderId);
                    }

                    _channel.BasicAck(args.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing event");
                }
            };

            _channel.BasicConsume(
                queue: QueueName,
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
