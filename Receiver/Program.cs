using Common;
using Receiver.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddGrpc();

builder.WebHost.UseUrls(EbdpointsConstants.SubscribersAddress);
var app = builder.Build();

app.MapGrpcService<NotificationService>();

app.Start();
var address = app.Urls.First();
Receiver.Receiver.Main(address);

app.WaitForShutdown();
