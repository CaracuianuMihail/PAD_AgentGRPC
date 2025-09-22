
using Broker.Models;
using Broker.Services.Interfaces;
using Common;
using Grpc.Core;
using GrpcAgent;

namespace Broker.Services
{
    public class SenderWorker : IHostedService
    {
        private Timer _timer;
        private const int TimeToWait = 2000;
        private readonly IMessageStorageService _messageStorage;
        private readonly IConnectionStorageService _connectionStorage;
        public SenderWorker(IServiceScopeFactory serviceScopeFactory)
        {
            using (var scope = serviceScopeFactory.CreateScope())
            {
                _messageStorage=  scope.ServiceProvider.GetRequiredService<IMessageStorageService>();
                _connectionStorage =  scope.ServiceProvider.GetRequiredService<IConnectionStorageService>();
            }
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(DoSendWork, null, 0, TimeToWait);
            return Task.CompletedTask;
        }

        private void DoSendWork(object? state)
        {
            while (!_messageStorage.IsEmpty())
            {
                var messasge = _messageStorage.GetNext();

                if(messasge != null)
                {
                    Message payload = null;
                    if (messasge.StartsWith("{"))
                    {
                        payload = DeserializeFromJson(messasge);
                    }
                    else if (messasge.StartsWith("<"))
                    {
                        payload = DeserializeFromXml(messasge);
                    }

                    var connections = _connectionStorage.GetConnectionsByTopic(payload.Topic);

                    foreach(var connection in connections)
                    {
                        var client = new Notifier.NotifierClient(connection.Channel);
                        var request = new NotifyRequest() { Content = messasge };

                        try
                        {
                            var reply = client.Notify(request);
                            Console.WriteLine($"Notifiend subscriber: {connection.Address} with {payload.Content}. Response: {reply.IsSuccess}");
                        }
                        catch(RpcException repcException)
                        {
                            if(repcException.StatusCode == StatusCode.Internal)
                            {
                                _connectionStorage.Remove(connection.Address);
                            }
                            Console.WriteLine($"Rpc Error notifying subscriber {connection.Address}. {repcException.Message}"); 
                        }
                        catch(Exception ex) { Console.WriteLine($"Error notifying subscriber: {connection.Address}. {ex.Message}"); }
                    }
                }
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        private static Message DeserializeFromJson(string data)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<Message>(data);
        }


        private static Message DeserializeFromXml(string data)
        {
            var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(Message));
            using (var stringReader = new StringReader(data))
            {
                return (Message)xmlSerializer.Deserialize(stringReader);
            }
        }
    }
}
