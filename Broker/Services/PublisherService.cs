using Broker.Models;
using Broker.Services.Interfaces;
using Common;
using Grpc.Core;
using GrpcAgent;

namespace Broker.Services
{
    public class PublisherService : Publisher.PublisherBase
    {
        private readonly IMessageStorageService _messageStorage;
        public PublisherService(IMessageStorageService messageStorageService)
        {
            _messageStorage = messageStorageService;
        }
        public override Task<PublisherReply> PublishMessage(PublishRequest request, ServerCallContext context)
        {
            Console.WriteLine($"Received: {request.Content}");
            _messageStorage.Add(request.Content);
            
            return Task.FromResult(new PublisherReply()
            {
                IsSuccess = true,
            });
        }
    }
}
