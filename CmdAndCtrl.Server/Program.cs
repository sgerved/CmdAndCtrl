namespace CmdAndCtrl.Server;

class Program
{
    static async Task Main(string[] args)
    {
        int port = args.Length > 0 ? int.Parse(args[0]) : 8080;
        
        Server server = new Server(port);
        await server.StartAsync();
    }
}
