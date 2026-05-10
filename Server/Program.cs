using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class Program
    {
        private static List<string> _quotes = new List<string>()
        {
            "Power comes in response to a need, not a desire.",
            "Fear is freedom.",
            "A lesson without pain is meaningless.",
            "People become stronger because they have memories they can't forget.",
            "If you don’t take risks, you can’t create a future.",
            "The world isn’t perfect, but it’s still beautiful.",
            "Hard work betrays none.",
            "Push through the pain. Giving up hurts more.",
            "No matter how deep the night, it always turns to day.",
            "Stand up and move forward."
        };
        private static readonly Random _random = Random.Shared;
        static async Task Main(string[] args)
        {
            using TcpListener server = new TcpListener(new IPEndPoint(IPAddress.Any, 9999));
            server.Start();
            Console.WriteLine($"Server is running: {server.LocalEndpoint}");

            while(true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();
                Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");
                _ = Task.Run(() => HandleClient(client));
            }
        }

        private static async Task HandleClient(TcpClient client)
        {
            using NetworkStream stream = client.GetStream();
            try
            {
                while (true)
                {
                    byte[] buf = new byte[1024];
                    int received = await stream.ReadAsync(buf, 0, buf.Length);

                    if (received == 0)
                    {
                        Console.WriteLine($"Client disconnected at {DateTime.Now:T}: {client.Client.RemoteEndPoint}");
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buf, 0, received);
                    Console.WriteLine($"New Request at {DateTime.Now:T} from {client.Client.RemoteEndPoint}: {message}");

                    string response = _quotes[_random.Next(0, _quotes.Count)];
                    byte[] data = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(data);
                    Console.WriteLine($"Generated Quote at {DateTime.Now:T}: {response}");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                stream.Close();
                client.Close();
            }
        }
    }
}
