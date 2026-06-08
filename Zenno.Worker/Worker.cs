using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Zenno.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _config;
    private readonly IServiceProvider _serviceProvider;

    private IConnection? _connection;
    private IModel? _channel;

    public Worker(ILogger<Worker> logger, IConfiguration config, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _config = config;
        _serviceProvider = serviceProvider;
    }   

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _config["RabbitMQ:Host"]
            ?? "localhost";

        var factory = new ConnectionFactory()
        {
            HostName = host
        };

        // RETRY LOOP
        while (_connection == null && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                _logger.LogInformation($"Connecting to RabbitMQ at {host}...");
                _connection = factory.CreateConnection();
            }
            catch
            {
                _logger.LogWarning("RabbitMQ not ready, retrying in 5 seconds...");
                await Task.Delay(5000, stoppingToken);
            }
        }

        _channel = _connection.CreateModel();

        _channel.QueueDeclare(
            queue: "reservations",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation($"📩 Reservation received: {message}");
        };

        _channel.BasicConsume(
            queue: "reservations",
            autoAck: true,
            consumer: consumer);

        _logger.LogInformation("Worker started and listening to queue.");

        //keep worker alive
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}