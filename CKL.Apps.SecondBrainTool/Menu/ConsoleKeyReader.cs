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
        return c switch
        {
            27 => new ConsoleKeyInfo('\x1b', ConsoleKey.Escape, false, false, false),
            >= '0' and <= '9' => new ConsoleKeyInfo((char)c, ConsoleKey.D0 + (c - '0'), false, false, false),
            _ => new ConsoleKeyInfo(c < 0 ? '\0' : (char)c, ConsoleKey.NoName, false, false, false),
        };
    }
}
