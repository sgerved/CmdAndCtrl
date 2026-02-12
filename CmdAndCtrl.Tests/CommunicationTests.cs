using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using CmdAndCtrl.Client;
using CmdAndCtrl.Server;

namespace CmdAndCtrl.Tests;

public class CommunicationTests
{
    [Fact]
    public async Task Client_ShouldExecuteCommandAndSendResponse()
    {
        int port = 9000;
        string commandToSend = OperatingSystem.IsWindows() ? "echo hello" : "echo hello";
        string expectedOutput = "hello";

        // Start a mock server
        var serverTask = Task.Run(async () =>
        {
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            using TcpClient client = await listener.AcceptTcpClientAsync();
            using NetworkStream stream = client.GetStream();
            StreamReader reader = new StreamReader(stream, Encoding.UTF8);
            StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            await writer.WriteLineAsync(commandToSend);

            string? startLine = await reader.ReadLineAsync();
            Assert.Equal("START_RESPONSE", startLine);

            StringBuilder sb = new StringBuilder();
            string? line;
            while ((line = await reader.ReadLineAsync()) != "END_RESPONSE")
            {
                sb.AppendLine(line);
            }
            listener.Stop();
            return sb.ToString().Trim();
        });

        // Start client
        CmdAndCtrl.Client.Client client = new CmdAndCtrl.Client.Client("127.0.0.1", port);
        var clientTask = Task.Run(async () => {
            // We need a way to stop the client after one command for testing
            // But for now let's just let it run and it will fail when server closes connection
            await client.StartAsync();
        });

        var result = await serverTask;
        Assert.Contains(expectedOutput, result);
    }
}
