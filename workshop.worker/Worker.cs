using Azure.Messaging.ServiceBus;

public class Worker : BackgroundService
{
    private readonly ServiceBusClient _client;
    private ServiceBusProcessor _processor;

    public Worker(ServiceBusClient client)
    {
        _client = client;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = _client.CreateProcessor("calculations-queue", new ServiceBusProcessorOptions());

        _processor.ProcessMessageAsync += async args =>
        {
            var body = args.Message.Body.ToString();
            Console.WriteLine($"Received: {body}");
            await args.CompleteMessageAsync(args.Message);
        };

        _processor.ProcessErrorAsync += args =>
        {
            Console.WriteLine($"Error: {args.Exception}");
            return Task.CompletedTask;
        };

        await _processor.StartProcessingAsync(stoppingToken);
    }
}