using Azure.Messaging.ServiceBus;
using workshop.builders;
using workshop.calculator;


var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<ICalculator, Calculator>();
builder.Services.AddSingleton<ICalculationBuilder, CalculationBuilder>();
builder.Services.AddSingleton(serviceProvider =>
{
    var config = serviceProvider.GetRequiredService<IConfiguration>();
    return new ServiceBusClient(config["ServiceBus:ConnectionString"]);
});

var host = builder.Build();
host.Run();
