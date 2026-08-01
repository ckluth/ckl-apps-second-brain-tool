namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>
/// A reusable single-line console prompt: an optional default value, cursor movement
/// (Left/Right/Home/End), Backspace/Delete, Enter to confirm, Escape to cancel. Adapted from
/// mark-flow-ckl's <c>line-editor.cs</c> (background-only prior art per ADR-0033) — the F3
/// date-shortcut and menu-chrome-specific cursor math are dropped, since this runs as a
/// standalone prompt on the current console line.
/// </summary>
/// <remarks>
/// Console I/O like this is not practically unit-testable; a redirected-input fallback (a single
/// plain line, falling back to <c>defaultInput</c> when empty, and cancelling when the line starts
/// with Escape) mirrors <see cref="ConsoleKeyReader"/> so callers stay scriptable/testable
/// non-interactively, but the fully interactive path is verified manually.
/// </remarks>
public static class LineEditor
{
    /// <summary>
    /// Prompts on the current console line and reads a single line of input. Returns the entered
    /// text (trimmed) and whether the user cancelled (Escape) instead of confirming (Enter).
    /// </summary>
    public static (string Input, bool Cancelled) ReadLine(string prompt, string? defaultInput = null)
    {
        return Console.IsInputRedirected
            ? ReadRedirectedLine(defaultInput)
            : ReadInteractiveLine(prompt, defaultInput);
    }

    private static (string Input, bool Cancelled) ReadRedirectedLine(string? defaultInput)
    {
        var line = Console.In.ReadLine();
        if (string.IsNullOrEmpty(line))
        {
            return (defaultInput ?? "", false);
        }

        if (line[0] == '\x1b')
        {
            return ("", true);
        }

        var trimmed = line.Trim();
        return (trimmed.Length == 0 ? defaultInput ?? "" : trimmed, false);
    }

    private static (string Input, bool Cancelled) ReadInteractiveLine(string prompt, string? defaultInput)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write(prompt);
        Console.ResetColor();
        Console.Write(" : ");

        var inputBuilder = new System.Text.StringBuilder();
        var cursorPosition = 0;

        var inputStartLeft = Console.CursorLeft;
        var inputStartTop = Console.CursorTop;

        void RedrawInput()
        {
            Console.SetCursorPosition(inputStartLeft, inputStartTop);
            Console.Write(new string(' ', Console.WindowWidth - inputStartLeft - 1)); // Clear line
            Console.SetCursorPosition(inputStartLeft, inputStartTop);
            Console.Write(inputBuilder.ToString());
            Console.SetCursorPosition(inputStartLeft + cursorPosition, inputStartTop);
        }

        if (!string.IsNullOrEmpty(defaultInput))
        {
            inputBuilder.Insert(cursorPosition, defaultInput);
            cursorPosition += defaultInput.Length;
            RedrawInput();
        }

        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);

            switch (keyInfo.Key)
            {
                case ConsoleKey.Escape:
                    Console.WriteLine();
                    return ("", true);

                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return (inputBuilder.ToString().Trim(), false);

                case ConsoleKey.Backspace:
                    if (cursorPosition > 0)
                    {
                        inputBuilder.Remove(cursorPosition - 1, 1);
                        cursorPosition--;
                        RedrawInput();
                    }
                    break;

                case ConsoleKey.Delete:
                    if (cursorPosition < inputBuilder.Length)
                    {
                        inputBuilder.Remove(cursorPosition, 1);
                        RedrawInput();
                    }
                    break;

                case ConsoleKey.LeftArrow:
                    if (cursorPosition > 0)
                    {
                        cursorPosition--;
                        Console.SetCursorPosition(inputStartLeft + cursorPosition, inputStartTop);
                    }
                    break;

                case ConsoleKey.RightArrow:
                    if (cursorPosition < inputBuilder.Length)
                    {
                        cursorPosition++;
                        Console.SetCursorPosition(inputStartLeft + cursorPosition, inputStartTop);
                    }
                    break;

                case ConsoleKey.Home:
                    cursorPosition = 0;
                    Console.SetCursorPosition(inputStartLeft + cursorPosition, inputStartTop);
                    break;

                case ConsoleKey.End:
                    cursorPosition = inputBuilder.Length;
                    Console.SetCursorPosition(inputStartLeft + cursorPosition, inputStartTop);
                    break;

                default:
                    if (!char.IsControl(keyInfo.KeyChar))
                    {
                        inputBuilder.Insert(cursorPosition, keyInfo.KeyChar);
                        cursorPosition++;
                        RedrawInput();
                    }
                    break;
            }
        }
    }
}
