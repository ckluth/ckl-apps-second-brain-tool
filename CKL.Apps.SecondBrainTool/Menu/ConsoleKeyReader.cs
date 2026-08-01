namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>
/// Reads the menu selection key, supporting both an interactive console (single intercepted key
/// press) and redirected input (a single character read from the stream) — mirroring
/// <c>mark-flow.cs</c>'s approach so the dispatcher stays testable/scriptable non-interactively.
/// </summary>
public static class ConsoleKeyReader
{
    /// <summary>Reads the single key selecting a menu entry or cancelling (ESC).</summary>
    public static ConsoleKeyInfo ReadMenuKey()
    {
        if (Console.IsInputRedirected)
        {
            return ReadRedirectedKey();
        }

        return Console.ReadKey(intercept: true);
    }

    private static ConsoleKeyInfo ReadRedirectedKey()
    {
        var c = Console.Read();
        ConsumeTrailingNewline();

        return c switch
        {
            27 => new ConsoleKeyInfo('\x1b', ConsoleKey.Escape, false, false, false),
            >= '0' and <= '9' => new ConsoleKeyInfo((char)c, ConsoleKey.D0 + (c - '0'), false, false, false),
            _ => new ConsoleKeyInfo(c < 0 ? '\0' : (char)c, ConsoleKey.NoName, false, false, false),
        };
    }

    // A piped "1\n" (or "1\r\n") leaves the newline unread after the single-character key read
    // above; without discarding it, a subsequent redirected LineEditor.ReadLine() would read that
    // leftover empty line instead of the caller's next piped line.
    private static void ConsumeTrailingNewline()
    {
        if (Console.In.Peek() == '\r')
        {
            Console.Read();
        }

        if (Console.In.Peek() == '\n')
        {
            Console.Read();
        }
    }
}
