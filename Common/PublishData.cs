using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class PublishData
    {
        public string Topic { get; set; }
        public string Content { get; set; }

        public PublishData() { }

        public PublishData(string topic, string content)
        {
            Topic = topic;
            Content = content;
        }
    }
}
