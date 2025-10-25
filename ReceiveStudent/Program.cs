using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

var factory = new ConnectionFactory() { HostName = "localhost" };
using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

channel.QueueDeclare(Queue: "hello",
                     durable: false,
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);

Console.WriteLine(value: " [*] Waiting for messages.");
Console.WriteLine(value: "Write your message and press <ENTER> to send.");

while (true)
{
    string message = Console.ReadLine();

    if (message == "")
    {
        break;
    }

    var aluno = new Student() { Id = 1, Name = "Francisco" };
    message = JsonSerializer.Serialize(aluno);

    var body = Encoding.UTF8.GetBytes(s: message);
    channel.BasicPublish(exchange: string.Empty,
                         routingKey: "hello",
                         basicProperties: null,
                         body: body);

    Console.WriteLine(value: $" [x] Sent {message}");
}

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
}