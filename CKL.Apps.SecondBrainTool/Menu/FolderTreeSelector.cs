using CKL.Apps.SecondBrainTool.Environment;

namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>
/// A reusable interactive tree picker for a <see cref="FolderNode"/> tree: Up/Down navigates the
/// current level — a synthetic first entry, ".", selects that level's own folder — Right expands
/// into the highlighted subfolder, Left collapses back up a level, Enter confirms whichever entry
/// is currently highlighted (no need to expand into a folder to pick it directly), Escape cancels.
/// A letter key jumps to the next sibling starting with that letter (pressing the same letter
/// again cycles to the next same-letter sibling). Ported from a prior-art console folder-tree
/// picker (background-only, no ADR provenance), preserving its visual style as-is — breadcrumb,
/// icons, and color highlighting — with only its (German) text translated to English; replaces
/// the flat <see cref="StringSelector"/> list picker for <c>create-new-bucket</c>'s target-folder
/// prompt, which becomes impractical once "root" holds many nested buckets.
/// </summary>
/// <remarks>
/// Console I/O like this is not practically unit-testable; a redirected-input fallback (mirroring
/// <see cref="StringSelector"/>) matches a piped line against a 1-based index or an exact
/// root-relative path in the tree's depth-first order — an empty line falls back to
/// <c>preselectedRelativePath</c> — so callers stay scriptable/testable non-interactively, but the
/// fully interactive path is verified manually.
/// </remarks>
public static class FolderTreeSelector
{
    private const int DefaultMaxVisibleRows = 15;

    private readonly record struct Frame(FolderNode Node, int SelectedIndex, int ScrollOffset);

    private readonly record struct ScreenLine(string Text, ConsoleColor Foreground, ConsoleColor Background);

    /// <summary>
    /// Prompts the user to pick a folder from <paramref name="root"/>'s tree (root itself
    /// included). Returns the chosen folder's path relative to root (<c>"."</c> for root itself),
    /// or <c>null</c> when the user cancels — Escape interactively; an Escape-prefixed line, or a
    /// non-empty line matching neither a valid 1-based index nor a folder, when redirected.
    /// <paramref name="preselectedRelativePath"/> is highlighted initially (interactively, with
    /// every ancestor level already expanded) or accepted on an empty redirected line.
    /// <paramref name="maxVisibleRows"/> caps how many entries the interactive picker shows before
    /// scrolling (redirected input never scrolls, since it isn't rendered).
    /// </summary>
    public static string? SelectFolder(FolderNode root, string? preselectedRelativePath = null, int maxVisibleRows = DefaultMaxVisibleRows)
    {
        return Console.IsInputRedirected
            ? SelectRedirected(root, preselectedRelativePath)
            : SelectInteractive(root, preselectedRelativePath, maxVisibleRows);
    }

    // ----- Redirected fallback -----

    private static string? SelectRedirected(FolderNode root, string? preselectedRelativePath)
    {
        var relativePaths = FlattenDepthFirst(root);

        var line = Console.In.ReadLine();
        if (string.IsNullOrEmpty(line))
        {
            return preselectedRelativePath is null
                ? null
                : relativePaths.FirstOrDefault(path => string.Equals(path, preselectedRelativePath, StringComparison.OrdinalIgnoreCase));
        }

        if (line[0] == '\x1b')
        {
            return null;
        }

        var trimmed = line.Trim();
        if (int.TryParse(trimmed, out var oneBasedIndex) && oneBasedIndex >= 1 && oneBasedIndex <= relativePaths.Count)
        {
            return relativePaths[oneBasedIndex - 1];
        }

        return relativePaths.FirstOrDefault(path => string.Equals(path, trimmed, StringComparison.OrdinalIgnoreCase));
    }

    private static List<string> FlattenDepthFirst(FolderNode node)
    {
        var relativePaths = new List<string> { node.RelativePath };
        foreach (var child in node.Children)
        {
            relativePaths.AddRange(FlattenDepthFirst(child));
        }

        return relativePaths;
    }

    // ----- Interactive tree navigation -----

    private static string? SelectInteractive(FolderNode root, string? preselectedRelativePath, int maxVisibleRows)
    {
        var stack = BuildInitialStack(root, preselectedRelativePath);

        Console.CursorVisible = false;
        Console.Clear();

        List<ScreenLine>? previousLines = null;
        var lastLetterPressed = '\0';

        try
        {
            while (true)
            {
                previousLines = RenderFrame(stack, previousLines, maxVisibleRows);

                var keyInfo = Console.ReadKey(intercept: true);
                var isLetterKey = char.IsLetter(keyInfo.KeyChar);
                if (!isLetterKey)
                {
                    lastLetterPressed = '\0';
                }

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        MoveSelection(stack, delta: -1);
                        break;

                    case ConsoleKey.DownArrow:
                        MoveSelection(stack, delta: 1);
                        break;

                    case ConsoleKey.Home:
                        SetSelectedIndex(stack, 0);
                        break;

                    case ConsoleKey.End:
                        SetSelectedIndex(stack, TotalEntries(stack[^1].Node) - 1);
                        break;

                    case ConsoleKey.RightArrow:
                        ExpandSelection(stack);
                        break;

                    case ConsoleKey.LeftArrow:
                        if (stack.Count > 1)
                        {
                            stack.RemoveAt(stack.Count - 1);
                        }
                        break;

                    case ConsoleKey.Enter:
                        return ResolveSelection(stack);

                    case ConsoleKey.Escape:
                        return null;

                    default:
                        if (isLetterKey)
                        {
                            lastLetterPressed = JumpToLetter(stack, char.ToUpperInvariant(keyInfo.KeyChar), lastLetterPressed);
                        }
                        break;
                }
            }
        }
        finally
        {
            Console.CursorVisible = true;
            Console.ResetColor();

            // Clears the picker's own rendered rows before returning control (Enter, Escape, or
            // an exception alike), so whatever the caller prints next (e.g. LineEditor's prompt)
            // starts on a clean screen instead of overwriting leftover rows mid-line — mirroring
            // the prior art's Program.cs, which cleared right after SelectFolder returned.
            Console.Clear();
        }
    }

    /// <summary>
    /// Builds the initial navigation stack with every ancestor of
    /// <paramref name="preselectedRelativePath"/> already expanded, so its immediate parent level
    /// is shown with it highlighted — falling back to root, nothing highlighted beyond itself,
    /// once a path segment can no longer be matched (e.g. the folder was renamed since).
    /// </summary>
    private static List<Frame> BuildInitialStack(FolderNode root, string? preselectedRelativePath)
    {
        var stack = new List<Frame> { new(root, SelectedIndex: 0, ScrollOffset: 0) };
        if (string.IsNullOrEmpty(preselectedRelativePath) || preselectedRelativePath == ".")
        {
            return stack;
        }

        var segments = preselectedRelativePath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var current = root;

        for (var i = 0; i < segments.Length; i++)
        {
            var childIndex = FindChildIndexByName(current.Children, segments[i]);
            if (childIndex < 0)
            {
                break;
            }

            stack[^1] = stack[^1] with { SelectedIndex = childIndex + 1 };

            var child = current.Children[childIndex];
            if (i == segments.Length - 1)
            {
                break;
            }

            stack.Add(new Frame(child, SelectedIndex: 0, ScrollOffset: 0));
            current = child;
        }

        return stack;
    }

    private static int TotalEntries(FolderNode node) => node.Children.Count + 1; // +1 for the self entry (".")

    private static void MoveSelection(List<Frame> stack, int delta)
    {
        var frame = stack[^1];
        var total = TotalEntries(frame.Node);
        var newIndex = ((frame.SelectedIndex + delta) % total + total) % total;
        stack[^1] = frame with { SelectedIndex = newIndex };
    }

    private static void SetSelectedIndex(List<Frame> stack, int index)
    {
        stack[^1] = stack[^1] with { SelectedIndex = index };
    }

    private static void ExpandSelection(List<Frame> stack)
    {
        var frame = stack[^1];
        if (frame.SelectedIndex == 0)
        {
            return; // the self entry has nothing to expand into
        }

        var child = frame.Node.Children[frame.SelectedIndex - 1];
        if (child.Children.Count > 0)
        {
            stack.Add(new Frame(child, SelectedIndex: 0, ScrollOffset: 0));
        }
    }

    private static string ResolveSelection(List<Frame> stack)
    {
        var frame = stack[^1];
        return frame.SelectedIndex == 0
            ? frame.Node.RelativePath
            : frame.Node.Children[frame.SelectedIndex - 1].RelativePath;
    }

    private static char JumpToLetter(List<Frame> stack, char letter, char lastLetterPressed)
    {
        var frame = stack[^1];
        var children = frame.Node.Children;
        if (children.Count == 0)
        {
            return letter;
        }

        // -1 when the self entry is highlighted; repeating the same letter resumes right after
        // the currently highlighted child instead of restarting from the top.
        var currentChildIndex = frame.SelectedIndex - 1;
        var searchStart = letter == lastLetterPressed ? currentChildIndex + 1 : 0;

        var match = FindNextMatchByLetter(children, letter, searchStart);
        if (match >= 0)
        {
            stack[^1] = frame with { SelectedIndex = match + 1 };
        }

        return letter;
    }

    private static int FindChildIndexByName(IReadOnlyList<FolderNode> children, string name)
    {
        for (var i = 0; i < children.Count; i++)
        {
            if (string.Equals(children[i].Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    private static int FindNextMatchByLetter(IReadOnlyList<FolderNode> children, char letter, int searchStart)
    {
        for (var offset = 0; offset < children.Count; offset++)
        {
            var i = (searchStart + offset) % children.Count;
            if (children[i].Name.Length > 0 && char.ToUpperInvariant(children[i].Name[0]) == letter)
            {
                return i;
            }
        }

        return -1;
    }

    // ----- Rendering -----

    private static List<ScreenLine> RenderFrame(List<Frame> stack, List<ScreenLine>? previousLines, int maxVisibleRows)
    {
        AdjustScrollOffset(stack, maxVisibleRows);
        var lines = BuildLines(stack, maxVisibleRows);
        RenderDiff(previousLines, lines);
        return lines;
    }

    private static void AdjustScrollOffset(List<Frame> stack, int maxVisibleRows)
    {
        var frame = stack[^1];
        var scrollOffset = frame.ScrollOffset;
        if (frame.SelectedIndex < scrollOffset)
        {
            scrollOffset = frame.SelectedIndex;
        }
        else if (frame.SelectedIndex >= scrollOffset + maxVisibleRows)
        {
            scrollOffset = frame.SelectedIndex - maxVisibleRows + 1;
        }

        stack[^1] = frame with { ScrollOffset = scrollOffset };
    }

    private static List<ScreenLine> BuildLines(List<Frame> stack, int maxVisibleRows)
    {
        var frame = stack[^1];
        var totalEntries = TotalEntries(frame.Node);
        var lines = new List<ScreenLine>
        {
            new("🗂️  " + string.Join(" › ", stack.Select(f => f.Node.Name)), ConsoleColor.Cyan, ConsoleColor.Black),
            new(new string('─', 50), ConsoleColor.DarkGray, ConsoleColor.Black),
            frame.ScrollOffset > 0
                ? new ScreenLine("   ▲ more entries …", ConsoleColor.DarkGray, ConsoleColor.Black)
                : new ScreenLine("", ConsoleColor.Gray, ConsoleColor.Black),
        };

        var visibleEnd = Math.Min(frame.ScrollOffset + maxVisibleRows, totalEntries);
        for (var i = frame.ScrollOffset; i < visibleEnd; i++)
        {
            lines.Add(BuildEntryLine(frame, i));
        }

        for (var i = visibleEnd; i < frame.ScrollOffset + maxVisibleRows; i++)
        {
            lines.Add(new ScreenLine("", ConsoleColor.Gray, ConsoleColor.Black));
        }

        lines.Add(totalEntries > frame.ScrollOffset + maxVisibleRows
            ? new ScreenLine("   ▼ more entries …", ConsoleColor.DarkGray, ConsoleColor.Black)
            : new ScreenLine("", ConsoleColor.Gray, ConsoleColor.Black));
        lines.Add(new ScreenLine("", ConsoleColor.Gray, ConsoleColor.Black));
        lines.Add(new ScreenLine(
            "↑/↓ Select    →/← Change level    ⏎ Choose    Esc Cancel",
            ConsoleColor.DarkGray, ConsoleColor.Black));

        return lines;
    }

    private static ScreenLine BuildEntryLine(Frame frame, int index)
    {
        var isSelected = index == frame.SelectedIndex;
        var marker = isSelected ? "➤ " : "  ";

        string text;
        if (index == 0)
        {
            text = $" {marker}📌 .  (select this folder)";
        }
        else
        {
            var child = frame.Node.Children[index - 1];
            var expandHint = child.Children.Count > 0 ? "▶️.." : "    ";
            text = $" {marker}📁 {child.Name} {expandHint}";
        }

        return isSelected
            ? new ScreenLine(text, ConsoleColor.Black, ConsoleColor.Yellow)
            : new ScreenLine(text, ConsoleColor.White, ConsoleColor.Black);
    }

    private static void RenderDiff(List<ScreenLine>? previous, List<ScreenLine> current)
    {
        var width = Math.Max(Console.WindowWidth - 1, 10);

        for (var row = 0; row < current.Count; row++)
        {
            var line = current[row];
            if (previous != null && row < previous.Count && previous[row].Equals(line))
            {
                continue; // unchanged -> skip to avoid flicker
            }

            Console.SetCursorPosition(0, row);
            Console.ForegroundColor = line.Foreground;
            Console.BackgroundColor = line.Background;

            var text = line.Text.Length > width ? line.Text[..width] : line.Text;
            Console.Write(text.PadRight(width));

            Console.ResetColor();
        }
    }
}
