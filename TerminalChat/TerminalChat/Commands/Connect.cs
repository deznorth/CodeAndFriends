using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Rendering;
using System.ComponentModel;
using System.Net;

namespace TerminalChat.Commands
{
    public class ConnectCommandSettings : CommandSettings
    {
        [CommandOption("-h|--host")]
        [Description("Host name or IP to connect to")]
        public string Host { get; set; } = "localhost";

        [CommandOption("-p|--port")]
        [Description("Port to connect on")]
        public int Port { get; set; } = 2319;

        [CommandOption("-t|--target-port")]
        [Description("Port to connect on")]
        public int TargetPort { get; set; } = 2318;
    }

    public class ConnectCommand : AsyncCommand<ConnectCommandSettings>
    {
        public const string Name = "connect";
        public readonly static string[] ExampleArgs =
        {
            "connect",
        };

        public override async Task<int> ExecuteAsync(CommandContext context, ConnectCommandSettings settings)
        {
            using (var client = await Client.CreateClient(settings.Host, settings.TargetPort, settings.Port))
            {
                var messages = new List<IRenderable>();

                Task.Run(() => client.Listen(message =>
                {
                    messages.Add(message);
                    AnsiConsole.Clear();
                    AnsiConsole.Write(new Rows(messages));
                    AnsiConsole.Write(new Rule());
                    AnsiConsole.Write("Message: ");
                }));

                AnsiConsole.Write(new Rule());
                AnsiConsole.Write("Message: ");
                while (true)
                {
                    var message = await AnsiConsole.AskAsync<string>("");

                    if (message == "q") break;

                    await client.Send(message);
                    messages.Add(Message.OutgoingMessage(message));

                    AnsiConsole.Clear();
                    AnsiConsole.Write(new Rows(messages));
                    AnsiConsole.Write(new Rule());
                    AnsiConsole.Write("Message: ");
                }
            }

            return await Task.FromResult(0);
        }
    }

    public class InteractiveConnectCommand : AsyncCommand
    {
        public override async Task<int> ExecuteAsync(CommandContext context)
        {
            ConnectCommandSettings settings = new();

            settings.Host = AnsiConsole.Ask("[teal]Address or IP[/] to connect to", settings.Host);
            settings.TargetPort = AnsiConsole.Ask("[teal]Port[/] to connect on", settings.TargetPort);
            settings.Port = AnsiConsole.Ask("[teal]Port[/] to listen for connections on", settings.Port);

            var command = new ConnectCommand();
            return await command.ExecuteAsync(context, settings);
        }
    }
}
