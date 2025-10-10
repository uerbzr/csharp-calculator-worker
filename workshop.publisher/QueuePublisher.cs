namespace workshop.publisher;

using Azure.Messaging.ServiceBus;
using System;
using System.Threading.Tasks;

public class QueuePublisher
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;

    public QueuePublisher(ServiceBusClient client)
    {
        _client = client;
        _sender = _client.CreateSender("calculations-queue");
    }

    public async Task SendMessageAsync(string messageBody)
    {
        var message = new ServiceBusMessage(messageBody);
        await _sender.SendMessageAsync(message);
        Console.WriteLine($"Sent: {messageBody}");
    }
}
