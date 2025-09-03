using Spectre.Console;
using Spectre.Console.Rendering;

namespace TerminalChat
{
    public static class Message
    {
        public static IRenderable OutgoingMessage(string message)
        {
            return Align.Right(new Panel(Markup.FromInterpolated($"[springgreen1]{message}[/]"))
                .Padding(new Padding(4, 1))
                .BorderColor(Color.SpringGreen1)
                .Header("[springgreen1]Local[/]"));
        }

        public static IRenderable IncomingMessage(string message)
        {
            return Align.Left(new Panel(Markup.FromInterpolated($"[red]{message}[/]"))
                .Padding(new Padding(4, 1))
                .BorderColor(Color.Red)
                .Header("[red]Remote[/]"));
        }
    }
}
