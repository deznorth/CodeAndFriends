using TerminalChat.Commands;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Help;

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
var currentDirectory = Directory.GetCurrentDirectory();

var app = new CommandApp<InteractiveConnectCommand>();

app.Configure(config =>
{
    config.Settings.HelpProviderStyles = new HelpProviderStyle
    {
        Description = new DescriptionStyle
        {
            Header = "bold",
        },
    };

    // Register Commands Below
    config.AddCommand<ConnectCommand>(ConnectCommand.Name)
        .WithExample(ConnectCommand.ExampleArgs);
});

var exitCode = null as int?;

try
{
    exitCode = app.Run(args);
}
catch (Exception ex)
{
    AnsiConsole.WriteException(ex);
}

return exitCode ?? 1;