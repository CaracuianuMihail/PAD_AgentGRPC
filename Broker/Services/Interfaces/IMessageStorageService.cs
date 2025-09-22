using Broker.Models;

namespace Broker.Services.Interfaces
{
    public interface IMessageStorageService
    {
        //void Add(Message message);
        void Add(string payload);

        //Message GetNext();
        string GetNext();

        bool IsEmpty();
    }
}
