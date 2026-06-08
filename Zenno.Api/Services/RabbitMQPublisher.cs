using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using Zenno.Api.DTOs;

namespace Zenno.Api.Services;

public class RabbitMqPublisher
{
    private readonly IConfiguration _config;

    public RabbitMqPublisher(IConfiguration config)
    {
        _config = config;
    }

    public void PublishReservation(ReservationMessageDto message)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost" // kasnije ide u config
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(queue: "reservations",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        channel.BasicPublish(
            exchange: "",
            routingKey: "reservations",
            basicProperties: null,
            body: body);
    }
}
