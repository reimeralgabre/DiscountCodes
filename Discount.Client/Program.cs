using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Discount.Client
{
    internal class Program
    {
        private const int Port = 5000;     // must match the server
        private const string Host = "127.0.0.1";

        private const byte OpGenerate = 0x01;
        private const byte OpUseCode = 0x02;

        static async Task Main()
        {
            Console.WriteLine("Discount.Client");
            Console.WriteLine("Commands: gen <count> <len(7|8)> | use <CODE> | exit");

            using var tcp = new TcpClient();
            await tcp.ConnectAsync(Host, Port);
            Console.WriteLine($"Connected to {Host}:{Port}");
            using var s = tcp.GetStream();

            while (true)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var cmd = parts[0].ToLowerInvariant();

                if (cmd == "exit") break;

                try
                {
                    if (cmd == "gen" && parts.Length == 3 &&
                        ushort.TryParse(parts[1], out var count) &&
                        byte.TryParse(parts[2], out var len))
                    {
                        if (count < 1 || count > 2000 || (len != 7 && len != 8))
                        {
                            Console.WriteLine("Invalid args: count 1..2000, len 7 or 8");
                            continue;
                        }

                        s.WriteByte(OpGenerate);
                        s.WriteUInt16LE(count);
                        s.WriteByte(len);

                        var ok = s.ReadByteExact() == 1;
                        Console.WriteLine(ok ? "OK (codes written on server)" : "FAILED");
                        continue;
                    }

                    if (cmd == "use" && parts.Length == 2)
                    {
                        var code = parts[1].ToUpperInvariant();

                        s.WriteByte(OpUseCode);
                        s.WriteFixedAscii(code, 8);

                        var res = s.ReadByteExact();
                        var msg = res switch
                        {
                            0 => "Success (code marked used)",
                            1 => "NotFound",
                            2 => "AlreadyUsed",
                            3 => "InvalidFormat",
                            _ => "Error"
                        };
                        Console.WriteLine(msg);
                        continue;
                    }

                    Console.WriteLine("Unknown command. Use: gen <count> <len> | use <CODE> | exit");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Client error: {ex.Message}");
                }
            }

            Console.WriteLine("Bye.");
        }
    }
}
