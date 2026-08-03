using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Apps.SecondBrainTool.Environment;
using CKL.Apps.SecondBrainTool.Menu;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Commands;

/// <inheritdoc cref="ICreateNewBucketCommand" />
public sealed class CreateNewBucketCommand : ICreateNewBucketCommand
{
    private const string IndexTemplateFileName = "index.template.md";
    private const string IndexFileName = "_index.md";
    private const string MainTemplateFileName = "main.template.md";
    private const string MainFileName = "_main.md";
    private const string DatePlaceholder = "<YYYY-MM-DD>";
    private const string BucketNamePlaceholder = "<bucket-name>";
    private const string BucketPathPlaceholder = "bucket-path:";

    // Non-bucket housekeeping folders skipped by the target-folder picker — never valid bucket
    // targets, so never worth showing/descending into (ported from the prior-art picker's own
    // real-world usage, which excluded exactly these two for its "root").
    private static readonly string[] ExcludedTargetFolderNames = [".vs", "ref"];

    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private CreateNewBucketCommand()
    {
    }

    /// <inheritdoc />
    public static Result Execute(string sourceFilePath, string currentLine, string selectedText)
    {
        var environment = ResolveEnvironment(sourceFilePath);
        if (!environment.Succeeded)
        {
            return environment.ToResult();
        }

        var (rootFolderPath, templatesFolderPath, defaultParentFolderPath) = environment.Value;
        var parentFolderPath = SelectTargetFolder(rootFolderPath, defaultParentFolderPath);
        if (parentFolderPath is null)
        {
            Console.WriteLine("Cancelled.");
            return Result.Success;
        }

        var defaultName = DefaultBucketNameGenerator.GenerateDefaultName(parentFolderPath);
        var (bucketName, cancelled) = LineEditor.ReadLine("New bucket name", defaultName);
        if (cancelled)
        {
            Console.WriteLine("Cancelled.");
            return Result.Success;
        }

        var idx = parentFolderPath.IndexOf("root", StringComparison.Ordinal) + 4;
        var shortPath = parentFolderPath[idx..].Replace('\\', '/');

        Console.Write("Create new bucket ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("[");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"{shortPath}/");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(bucketName);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("]");
        Console.ResetColor();
        Console.Write("?");

        var key = Console.ReadKey(true);
        if (key.Key != ConsoleKey.Y && key.Key != ConsoleKey.Enter)
        {
            Console.WriteLine("Cancelled.");
            return Result.Success;
        }

        var result = CreateBucket(parentFolderPath, templatesFolderPath, bucketName);
        if (!result.Succeeded)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(result.ErrorMessage);
            Console.ResetColor();
            return result;
        }

        var bucketPath = Path.Combine(parentFolderPath, bucketName);
        var mainFilePath = Path.Combine(bucketPath, MainFileName);
        result = CreateBackLink(sourceFilePath, mainFilePath, bucketName, int.Parse(currentLine));

        return result;
    }

    /// <summary>
    /// Lets the user pick the bucket-creation target from every folder under
    /// <paramref name="rootFolderPath"/> (root itself included), preselecting
    /// <paramref name="defaultParentFolderPath"/> — the folder <see cref="BucketParentResolver"/>
    /// derived from <c>source-file-path</c>. Returns the absolute path of the chosen folder, or
    /// <c>null</c> when the user cancels (Escape).
    /// </summary>
    private static string? SelectTargetFolder(string rootFolderPath, string defaultParentFolderPath)
    {
        var folderTree = TargetFolderCollector.CollectFolderTree(rootFolderPath, ExcludedTargetFolderNames);
        var defaultTarget = Path.GetRelativePath(rootFolderPath, defaultParentFolderPath);

        var selectedTarget = FolderTreeSelector.SelectFolder(folderTree, defaultTarget);
        if (selectedTarget is null)
        {
            return null;
        }

        return selectedTarget == "." ? rootFolderPath : Path.Combine(rootFolderPath, selectedTarget);
    }

    /// <summary>
    /// Creates the bucket folder <paramref name="bucketName"/> under
    /// <paramref name="parentFolderPath"/> and its <c>_index.md</c> and <c>_main.md</c>, copied
    /// from <c>templates\index.template.md</c> and <c>templates\main.template.md</c> with the
    /// date, bucket-name, and bucket-path placeholders replaced. Exposed as its own method
    /// (beyond the command's <see cref="Execute"/> contract) so this core logic is directly
    /// unit-testable without going through the interactive name prompt.
    /// </summary>
    public static Result CreateBucket(string parentFolderPath, string templatesFolderPath, string bucketName)
    {
        if (string.IsNullOrWhiteSpace(bucketName))
        {
            return Result.Fail("Bucket name must not be empty.");
        }

        var bucketPath = Path.Combine(parentFolderPath, bucketName);
        if (Directory.Exists(bucketPath))
        {
            return Result.Fail($"A bucket named '{bucketName}' already exists.");
        }

        var templateFilePathIndex = Path.Combine(templatesFolderPath, IndexTemplateFileName);
        if (!File.Exists(templateFilePathIndex))
        {
            return Result.Fail($"Template file '{IndexTemplateFileName}' not found in '{templatesFolderPath}'.");
        }
        var indexContent = BuildContent(File.ReadAllText(templateFilePathIndex), bucketName, bucketPath);
        Directory.CreateDirectory(bucketPath);
        File.WriteAllText(Path.Combine(bucketPath, IndexFileName), indexContent);

        var templateFilePathMain = Path.Combine(templatesFolderPath, MainTemplateFileName);
        if (!File.Exists(templateFilePathMain))
        {
            return Result.Fail($"Template file '{MainTemplateFileName}' not found in '{templatesFolderPath}'.");
        }
        var mainContent = BuildContent(File.ReadAllText(templateFilePathMain), bucketName, bucketPath);
        File.WriteAllText(Path.Combine(bucketPath, MainFileName), mainContent);

        return Result.Success;
    }

    /// <summary>
    /// Builds the back-link markdown to the newly created bucket's <c>_main.md</c> (relative to
    /// <paramref name="sourceFilePath"/>, walking back up to and through "root"), copies it to the
    /// clipboard (best-effort — a clipboard failure is logged as a warning, not a command
    /// failure), and inserts it into <paramref name="sourceFilePath"/> at <paramref name="lineNumber"/>.
    /// </summary>
    public static Result CreateBackLink(string sourceFilePath, string mainFilePath, string bucketName, int lineNumber)
    {
        var path = Path.GetDirectoryName(mainFilePath)!;
        path = path[(path.IndexOf(@"root\", StringComparison.Ordinal) + 5)..].Replace('\\', '/');
        path += $"/{Path.GetFileName(mainFilePath)}";
        path = CreatePathPrefix(sourceFilePath) + path;
        var lnk = $"[{bucketName}]({path})";

        var clipboardResult = ClipboardHelper.SetText(lnk);
        if (!clipboardResult.Succeeded)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Warning: could not copy the back-link to the clipboard: {clipboardResult.ErrorMessage}");
            Console.ResetColor();
        }

        InsertLine(sourceFilePath, lnk, lineNumber);

        return Result.Success;

        static string CreatePathPrefix(string path)
        {
            var parts = path.Split('\\');
            var level = parts.Length - Array.IndexOf(parts, "root") - 2;
            return string.Concat(Enumerable.Repeat("../", level));
        }

        static void InsertLine(string filePath, string line, int lineNumber)
        {
            var lines = File.ReadAllLines(filePath).ToList();
            lines.Insert(lineNumber - 1, line);
            File.WriteAllLines(filePath, lines);
        }
    }

    private static Result<(string RootFolderPath, string TemplatesFolderPath, string DefaultParentFolderPath)> ResolveEnvironment(string sourceFilePath)
    {
        var rootResult = RootResolver.Resolve(sourceFilePath);
        if (!rootResult.Succeeded)
        {
            return rootResult.ToResult<(string RootFolderPath, string TemplatesFolderPath, string DefaultParentFolderPath)>();
        }

        var templatesResult = TemplatesResolver.Resolve(rootResult.Value);
        if (!templatesResult.Succeeded)
        {
            return templatesResult.ToResult<(string RootFolderPath, string TemplatesFolderPath, string DefaultParentFolderPath)>();
        }

        var parentResult = BucketParentResolver.Resolve(sourceFilePath, rootResult.Value);
        if (!parentResult.Succeeded)
        {
            return parentResult.ToResult<(string RootFolderPath, string TemplatesFolderPath, string DefaultParentFolderPath)>();
        }

        return (rootResult.Value, templatesResult.Value, parentResult.Value);
    }

    private static string BuildContent(string templateContent, string bucketName, string bucketPath) =>
        templateContent
            .Replace(DatePlaceholder, DateTime.Now.ToString("yyyy-MM-dd"))
            .Replace(BucketNamePlaceholder, bucketName)
            .Replace(BucketPathPlaceholder, $"{BucketPathPlaceholder} {bucketPath[(bucketPath.IndexOf(@"root\", StringComparison.Ordinal) + 5)..].Replace('\\', '/')}");
}
