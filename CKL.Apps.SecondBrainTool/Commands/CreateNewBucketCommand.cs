using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Apps.SecondBrainTool.Environment;
using CKL.Apps.SecondBrainTool.Menu;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Commands;

/// <inheritdoc cref="ICreateNewBucketCommand" />
public sealed class CreateNewBucketCommand : ICreateNewBucketCommand
{
    private const string TemplateFileName = "index.template.md";
    private const string IndexFileName = "index.md";
    private const string DatePlaceholder = "<YYYY-MM-DD>";
    private const string BucketNamePlaceholder = "<bucket-name>";

    // Non-bucket housekeeping folders skipped by the target-folder picker — never valid bucket
    // targets, so never worth showing/descending into (ported from the prior-art picker's own
    // real-world usage, which excluded exactly these two for its "root").
    private static readonly string[] ExcludedTargetFolderNames = [".vs", "ref"];

    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private CreateNewBucketCommand()
    {
    }


    //--------------












    //--------------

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

        var result = CreateBucket(parentFolderPath, templatesFolderPath, bucketName);
        if (result.Succeeded)
        {
            Console.WriteLine($"Created bucket '{bucketName}'.");
        }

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
    /// <paramref name="parentFolderPath"/> and its <c>index.md</c>, copied from
    /// <c>templates\index.template.md</c> with the date and bucket-name placeholders replaced.
    /// Exposed as its own method (beyond the command's <see cref="Execute"/> contract) so this
    /// core logic is directly unit-testable without going through the interactive name prompt.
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

        var templateFilePath = Path.Combine(templatesFolderPath, TemplateFileName);
        if (!File.Exists(templateFilePath))
        {
            return Result.Fail($"Template file '{TemplateFileName}' not found in '{templatesFolderPath}'.");
        }

        var indexContent = BuildIndexContent(File.ReadAllText(templateFilePath), bucketName);

        Directory.CreateDirectory(bucketPath);
        File.WriteAllText(Path.Combine(bucketPath, IndexFileName), indexContent);

        return Result.Success;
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

    private static string BuildIndexContent(string templateContent, string bucketName) =>
        templateContent
            .Replace(DatePlaceholder, DateTime.Now.ToString("yyyy-MM-dd"))
            .Replace(BucketNamePlaceholder, bucketName);
}
