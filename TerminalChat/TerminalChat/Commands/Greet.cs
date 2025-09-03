using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;

namespace TerminalChat.Commands
{
    public class GreetCommandSettings : CommandSettings
    {
        [CommandOption("-n|--name")]
        [Description("Name of the person to greet")]
        public string Name { get; set; } = "John Doe";
    }

    public class GreetCommand : AsyncCommand<GreetCommandSettings>
    {
        public const string Name = "greet";
        public readonly static string[] ExampleArgs =
        {
            "greet",
            "-n",
            "Pepe",
        };

        public override Task<int> ExecuteAsync(CommandContext context, GreetCommandSettings settings)
        {
            AnsiConsole.MarkupLineInterpolated($"Hello dear [teal]{settings.Name}[/]!");
            return Task.FromResult(0);
        }
    }

    public class InteractiveGreetCommand : AsyncCommand
    {
        public override async Task<int> ExecuteAsync(CommandContext context)
        {
            GreetCommandSettings settings = new();

            settings.Name = AnsiConsole.Ask("[teal]Name[/] of the person to greet", settings.Name);

            var command = new GreetCommand();
            return await command.ExecuteAsync(context, settings);
        }
    }
}
