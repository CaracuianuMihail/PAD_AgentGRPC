using Common;
using Grpc.Net.Client;
using GrpcAgent;
using Sender;
using System.Net;
using System.Security;

internal class Program
{
    public static SerializationFormat currentFormat = SerializationFormat.Json;
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Publisher!");

        AppContext.SetSwitch("System.Net.Http.SocketHttpHandler.Http2UnencryptedSupport", true); //nu trebuie
        

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Current format => {currentFormat}");
            Console.WriteLine("1.Send message");
            Console.WriteLine("2.Switch format (Json/Xml)");
            Console.WriteLine("3.Disconnect");

            try
            {
                int command = Convert.ToInt32(Console.ReadLine());
                Menu(command);
            }catch (Exception ex) { Console.WriteLine(ex.Message); Console.ReadKey(); };

        }
    }

    public static async void Menu(int command)
    {
        var channel = GrpcChannel.ForAddress(EbdpointsConstants.BrokerAddress);
        var clien = new Publisher.PublisherClient(channel);
        switch (command)
        {
            case 1:
                Console.Clear();

                Console.Write("Enter the topic: ");
                var topic = Console.ReadLine().ToLower();

                Console.Write("Enter content: ");
                var content = Console.ReadLine();

                var data = new PublishData(topic, content);

                string serializedRequest;
                if (currentFormat == SerializationFormat.Json)
                {
                    serializedRequest = SerializeToJson(data);
                }
                else
                {
                    serializedRequest = SerializeToXml(data);
                }
                var request = new PublishRequest() { Content = serializedRequest};


                try
                {
                    var reply = await clien.PublishMessageAsync(request);
                    Console.WriteLine($"Publisher Reply: {reply.IsSuccess}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error publishing the message: {ex.Message}");
                }
                break;
            case 2:
               currentFormat = currentFormat == SerializationFormat.Json ? SerializationFormat.Xml : SerializationFormat.Json;
                Console.WriteLine($"Serialization format switched to {currentFormat}");
                Console.ReadKey();
                break;
            case 3:
                Console.Clear();
                Environment.Exit(0);
                break;
            default:
                Console.Clear();
                Console.WriteLine("Select a valid option");
                break;
        }
    }

    private static string SerializeToJson(PublishData data)
    {
        return Newtonsoft.Json.JsonConvert.SerializeObject(data);
    }


    private static string SerializeToXml(PublishData data)
    {
        var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(PublishData));
        using (var stringWriter = new StringWriter())
        {
            xmlSerializer.Serialize(stringWriter, data);
            return stringWriter.ToString();
        }
    }
}