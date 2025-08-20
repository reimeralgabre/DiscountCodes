using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Discount.Server.Core;
using Discount.Server.Infrastructure;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting DiscountCodes TCP Server...");

        var generator = new RandomCodeGenerator();
        var store = new CodeStore();
        var handler = new ProtocolHandler(generator, store);

        var listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Listening on port 5000...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = Task.Run(() => HandleClient(client, handler));
        }
    }

    private static void HandleClient(TcpClient client, ProtocolHandler handler)
    {
        Console.WriteLine("Client connected.");

        try
        {
            using var stream = client.GetStream();
            handler.Handle(stream);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            client.Close();
            Console.WriteLine("Client disconnected.");
        }
    }
}
