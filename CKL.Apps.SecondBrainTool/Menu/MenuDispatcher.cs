namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>
/// Resolves a pressed key against the numbered menu — pure, no console I/O, so it is directly
/// unit-testable.
/// </summary>
public static class MenuDispatcher
{
    /// <summary>
    /// Returns the command whose number matches the pressed digit key, or <c>null</c> when the key
    /// selects nothing — including ESC, which always cancels with no command run.
    /// </summary>
    public static MenuCommand? ResolveCommand(ConsoleKeyInfo key, IReadOnlyList<MenuCommand> commands)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            return null;
        }

        var digit = KeyToDigit(key);
        if (digit is null)
        {
            return null;
        }

        return commands.FirstOrDefault(c => c.Number == digit);
    }

    private static int? KeyToDigit(ConsoleKeyInfo key)
    {
        if (key.Key is >= ConsoleKey.D1 and <= ConsoleKey.D9)
        {
            return key.Key - ConsoleKey.D0;
        }

        if (key.Key is >= ConsoleKey.NumPad1 and <= ConsoleKey.NumPad9)
        {
            return key.Key - ConsoleKey.NumPad0;
        }

        if (char.IsDigit(key.KeyChar))
        {
            return key.KeyChar - '0';
        }

        return null;
    }
}
