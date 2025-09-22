using Grpc.Core;
using GrpcAgent;
using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Receiver.Services
{
    public class JsonMessage
    {
        public string Topic { get; set; }
        public string Content { get; set; }
    }

    [XmlRoot("PublishData")]
    public class XmlMessage
    {
        [XmlElement("Topic")]
        public string Topic { get; set; }

        [XmlElement("Content")]
        public string Content { get; set; }
    }
    public class NotificationService : Notifier.NotifierBase
    {
        public override Task<NotifyReply> Notify(NotifyRequest request, ServerCallContext context)
        {
            Console.WriteLine($"Received : {request.Content}");

            string content = request.Content;

            if (content.StartsWith("{"))
            {
                var jsonMessage = JsonConvert.DeserializeObject<JsonMessage>(content);
                Console.WriteLine($"Received JSON Message: {jsonMessage.Content}");
            }
            else if (content.StartsWith("<?xml"))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(XmlMessage));
                using (StringReader reader = new StringReader(content))
                {
                    var xmlMessage = (XmlMessage)serializer.Deserialize(reader);
                    Console.WriteLine($"Received XML Message: {xmlMessage.Content}");
                }
            }

            return Task.FromResult(new NotifyReply() { IsSuccess = true });
        }
    }
}
