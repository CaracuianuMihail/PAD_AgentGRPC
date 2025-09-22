using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Broker.Models
{
    [XmlRoot("PublishData")]
    public class Message
    {
        // Parameterless constructor required for serialization
        public Message() { }

        public Message(string topic, string content)
        {
            Topic = topic;
            Content = content;
        }
        [XmlElement("Topic")]
        public string Topic { get; set; }
        [XmlElement("Content")]
        public string Content { get; set; }
    }
}
