using System.Text;

namespace PRM.ConsoleClient.Infrastructure;

public static class ConsoleHelper
{
    public const int Width = 48;

    public static void DrawHeader(string title, string? subtitle = null)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("┌" + new string('─', Width - 2) + "┐");
        Console.WriteLine(FormatBoxLine("    " + title));
        if (subtitle != null)
            Console.WriteLine(FormatBoxLine("    " + subtitle));
        Console.WriteLine("└" + new string('─', Width - 2) + "┘");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void DrawDivider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(new string('─', Width));
        Console.ResetColor();
    }

    public static void WriteSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void WriteError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("  " + message);
        Console.ResetColor();
    }

    public static void WriteWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  " + message);
        Console.ResetColor();
    }

    public static void WriteInfo(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintLine(string text = "") => Console.WriteLine(text);

    public static void Clear() => Console.Clear();

    public static void Wait(string message = "[ any key ]")
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  " + message);
        Console.ResetColor();
        Console.ReadKey(intercept: true);
    }

    public static string ReadPassword()
    {
        // VS Code integrated terminal and some CI environments don't support
        // Console.ReadKey — fall back to plain ReadLine when that's the case.
        if (Console.IsInputRedirected)
            return Console.ReadLine() ?? string.Empty;

        var password = new StringBuilder();

        while (true)
        {
            ConsoleKeyInfo key;
            try
            {
                key = Console.ReadKey(intercept: true);
            }
            catch
            {
                // Terminal doesn't support ReadKey — read plain line
                return Console.ReadLine() ?? string.Empty;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Remove(password.Length - 1, 1);
                Console.Write("\b \b");
                continue;
            }

            if (key.Key != ConsoleKey.Backspace)
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }

        return password.ToString();
    }

    // Formats a line to fit inside the box borders
    private static string FormatBoxLine(string text)
    {
        if (text.Length > Width - 2)
            text = text[..(Width - 2)];
        return "│" + text.PadRight(Width - 2) + "│";
    }
}
