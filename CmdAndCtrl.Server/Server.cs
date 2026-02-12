using System.Net;
using System.Net.Sockets;
using System.Text;

namespace CmdAndCtrl.Server;

public class Server
{
    private readonly int _port;

    public Server(int port)
    {
        _port = port;
    }

    public async Task StartAsync()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, _port);
        listener.Start();
        Console.WriteLine($"Server started on port {_port}. Waiting for connections...");

        while (true)
        {
            using TcpClient client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("Client connected.");
            await HandleClientAsync(client);
            Console.WriteLine("Client disconnected.");
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        using NetworkStream stream = client.GetStream();
        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
        StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        while (client.Connected)
        {
            Console.Write("Enter command to send to client (or 'exit' to disconnect): ");
            string? command = Console.ReadLine();

            if (string.IsNullOrEmpty(command) || command.ToLower() == "exit")
                break;

            await writer.WriteLineAsync(command);

            string? response = await reader.ReadLineAsync();
            if (response == null) break;

            // Simple protocol: Client sends base64 encoded response or multi-line? 
            // For now, let's assume one line or we can read until a delimiter.
            // Let's use a simple approach: Client sends length first or we just read what's available.
            // To keep it simple for POC, let's assume the client sends the response as a single line (escaped) or we read until end of stream for that command.
            // Actually, let's make the client send the line count or a specific EOF marker.
            
            if (response == "START_RESPONSE")
            {
                StringBuilder sb = new StringBuilder();
                string? line;
                while ((line = await reader.ReadLineAsync()) != "END_RESPONSE")
                {
                    if (line == null) break;
                    sb.AppendLine(line);
                }
                Console.WriteLine("Response from client:");
                Console.WriteLine(sb.ToString());
            }
            else
            {
                Console.WriteLine($"Unexpected response: {response}");
            }
        }
    }
}
