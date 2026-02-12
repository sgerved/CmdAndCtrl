using Microsoft.Extensions.Configuration;

namespace CmdAndCtrl.Client;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string ip = configuration["Server:Ip"] ?? "127.0.0.1";
        int port = int.Parse(configuration["Server:Port"] ?? "8080");

        // Allow overriding via command line
        if (args.Length > 0) ip = args[0];
        if (args.Length > 1) port = int.Parse(args[1]);

        Client client = new Client(ip, port);
        await client.StartAsync();
    }
}
