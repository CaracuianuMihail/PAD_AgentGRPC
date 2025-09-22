using Common;
using Grpc.Net.Client;
using GrpcAgent;

namespace Receiver
{
    public class Receiver
    {
        public static void Main(string address)
        {
            AppContext.SetSwitch("System.Net.Http.SocketHttpHandler.Http2UnencryptedSupport", true);
            Subscribe(address);

            Console.WriteLine("Press enter to exit");
            Console.ReadLine();
        }

        private static void Subscribe(string address)
        {
            var channel = GrpcChannel.ForAddress(EbdpointsConstants.BrokerAddress);
            var client = new Subscriber.SubscriberClient(channel);

            Console.WriteLine($"Subscriber listening at: {address}");

            Console.Write("Enter the topic: ");
            var topic = Console.ReadLine().ToLower();

            var request = new SubscriberRequest() { Topic = topic, Address = address };

            try
            {
                var reply = client.Subscribe(request);
                Console.WriteLine($"Subscribe reply: {reply.IsSuccess}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error subscribing: {ex.Message}");
            }
        }
    }
}
