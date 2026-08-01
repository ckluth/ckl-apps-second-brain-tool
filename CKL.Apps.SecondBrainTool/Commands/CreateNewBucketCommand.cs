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

        var (parentFolderPath, templatesFolderPath) = environment.Value;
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

    private static Result<(string ParentFolderPath, string TemplatesFolderPath)> ResolveEnvironment(string sourceFilePath)
    {
        var rootResult = RootResolver.Resolve(sourceFilePath);
        if (!rootResult.Succeeded)
        {
            return rootResult.ToResult<(string ParentFolderPath, string TemplatesFolderPath)>();
        }

        var templatesResult = TemplatesResolver.Resolve(rootResult.Value);
        if (!templatesResult.Succeeded)
        {
            return templatesResult.ToResult<(string ParentFolderPath, string TemplatesFolderPath)>();
        }

        var parentResult = BucketParentResolver.Resolve(sourceFilePath, rootResult.Value);
        if (!parentResult.Succeeded)
        {
            return parentResult.ToResult<(string ParentFolderPath, string TemplatesFolderPath)>();
        }

        return (parentResult.Value, templatesResult.Value);
    }

    private static string BuildIndexContent(string templateContent, string bucketName) =>
        templateContent
            .Replace(DatePlaceholder, DateTime.Now.ToString("yyyy-MM-dd"))
            .Replace(BucketNamePlaceholder, bucketName);
}
