namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>
/// A reusable interactive picker for a list of strings: Up/Down arrow navigation highlights an
/// entry, Enter confirms, Escape cancels.
/// </summary>
/// <remarks>
/// Console I/O like this is not practically unit-testable; a redirected-input fallback (mirroring
/// <see cref="ConsoleKeyReader"/> and <see cref="LineEditor"/>) matches a piped line against a
/// 1-based index or an exact item — an empty line falls back to <c>preselected</c>, like
/// <see cref="LineEditor"/>'s default-input handling — so callers stay scriptable/testable
/// non-interactively, but the fully interactive path is verified manually.
/// </remarks>
public static class StringSelector
{
    /// <summary>
    /// Prompts the user to pick one entry of <paramref name="items"/>, initially highlighting
    /// <paramref name="preselected"/> when it matches an item (falling back to the first item
    /// otherwise). Returns the selected item, or <c>null</c> when <paramref name="items"/> is
    /// empty, or the user cancels — Escape interactively; an Escape-prefixed line, or a
    /// non-empty line matching neither a valid 1-based index nor an item, when redirected. An
    /// empty redirected line accepts <paramref name="preselected"/> (or cancels if it doesn't
    /// match an item).
    /// </summary>
    public static string? SelectString(IReadOnlyList<string> items, string? preselected = null)
    {
        if (items is null || items.Count == 0)
        {
            return null;
        }

        return Console.IsInputRedirected
            ? SelectRedirected(items, preselected)
            : SelectInteractive(items, preselected);
    }

    private static string? SelectRedirected(IReadOnlyList<string> items, string? preselected)
    {
        var line = Console.In.ReadLine();
        if (string.IsNullOrEmpty(line))
        {
            return preselected is null
                ? null
                : items.FirstOrDefault(item => string.Equals(item, preselected, StringComparison.OrdinalIgnoreCase));
        }

        if (line[0] == '\x1b')
        {
            return null;
        }

        var trimmed = line.Trim();
        if (int.TryParse(trimmed, out var oneBasedIndex) && oneBasedIndex >= 1 && oneBasedIndex <= items.Count)
        {
            return items[oneBasedIndex - 1];
        }

        return items.FirstOrDefault(item => string.Equals(item, trimmed, StringComparison.OrdinalIgnoreCase));
    }

    private static string? SelectInteractive(IReadOnlyList<string> items, string? preselected)
    {
        var selectedIndex = FindPreselectedIndex(items, preselected);
        Console.CursorVisible = false;

        Render();

        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = (selectedIndex - 1 + items.Count) % items.Count;
                    Render();
                    break;

                case ConsoleKey.DownArrow:
                    selectedIndex = (selectedIndex + 1) % items.Count;
                    Render();
                    break;

                case ConsoleKey.Enter:
                    Console.CursorVisible = true;
                    return items[selectedIndex];

                case ConsoleKey.Escape:
                    Console.CursorVisible = true;
                    return null;

                default:
                    // Ignore all other keys.
                    break;
            }
        }

        void Render()
        {
            Console.Clear();
            for (var i = 0; i < items.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.BackgroundColor = ConsoleColor.Gray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {items[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {items[i]}");
                }
            }
        }
    }

    private static int FindPreselectedIndex(IReadOnlyList<string> items, string? preselected)
    {
        if (preselected is null)
        {
            return 0;
        }

        for (var i = 0; i < items.Count; i++)
        {
            if (string.Equals(items[i], preselected, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return 0;
    }
}
