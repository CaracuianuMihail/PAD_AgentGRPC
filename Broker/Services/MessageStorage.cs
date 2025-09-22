using Broker.Models;
using Broker.Services.Interfaces;
using System.Collections.Concurrent;

namespace Broker.Services
{
    public class MessageStorage : IMessageStorageService
    {
        //private readonly ConcurrentQueue<Message> _messages;
        private readonly ConcurrentQueue<string> _messages;
        public MessageStorage()
        {
            _messages = new ConcurrentQueue<string>();
        }
        //public void Add(Message message)
        //{
        //    _messages.Enqueue(message);
        //}

        public void Add(string payload)
        {
            _messages.Enqueue(payload);
        }

        public string GetNext()
        {
            string message;
            _messages.TryDequeue(out message);
            return message;
        }

        public bool IsEmpty()
        {
            return _messages.IsEmpty;
        }
        //public Message GetNext()
        //{
        //    Message message;
        //    _messages.TryDequeue(out message);
        //    return message;
        //}

        //public bool IsEmpty()
        //{
        //    return _messages.IsEmpty;
        //}
    }
}
