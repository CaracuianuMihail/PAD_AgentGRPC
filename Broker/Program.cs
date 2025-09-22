using Broker.Services;
using Broker.Services.Interfaces;
using Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
AppContext.SetSwitch("System.Net.Http.SocketHttpHandler.Http2UnencryptedSupport", true);
builder.Services.AddGrpc();
builder.Services.AddSingleton<IMessageStorageService, MessageStorage>();
builder.Services.AddSingleton<IConnectionStorageService, ConnectionStorageService>();
builder.Services.AddHostedService<SenderWorker>();

var address = new Uri(EbdpointsConstants.BrokerAddress);
builder.WebHost.ConfigureKestrel(options =>
{
    options.Listen(System.Net.IPAddress.Parse(address.Host), address.Port);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<PublisherService>();
app.MapGrpcService<SubscriberService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
