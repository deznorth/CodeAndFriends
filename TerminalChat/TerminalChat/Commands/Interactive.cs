using Spectre.Console;
using Spectre.Console.Cli;
using System.Reflection;

namespace TerminalChat.Commands
{
    public class InteractiveCommand : AsyncCommand
    {
        public override async Task<int> ExecuteAsync(CommandContext context)
        {
            var exitCalled = false;
            var facility = (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).GetName().Name;

            AnsiConsole.MarkupLine($"[springgreen1]{facility}![/]");

            var commands = new Dictionary<string, Func<Task<int>>>()
            {
                {
                    "Connect",
                    () => new InteractiveConnectCommand().ExecuteAsync(context)
                },
                {
                    "Exit",
                    () =>
                    {
                        AnsiConsole.MarkupLine($"[teal]Goodbye![/]");
                        exitCalled = true;
                        return Task.FromResult(0);
                    }
                }
            };

            

            while (!exitCalled)
            {
                var command = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("What would you like to do?")
                        .AddChoices(commands.Keys));

                if (commands.TryGetValue(command, out var action))
                {
                    await action.Invoke();
                }
            }

            return 0;
        }
    }
}
