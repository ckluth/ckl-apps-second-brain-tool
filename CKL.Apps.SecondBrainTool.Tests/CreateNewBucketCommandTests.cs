using CKL.Apps.SecondBrainTool.Commands;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class CreateNewBucketCommandTests
{
    private const string TemplateContent = """
        ---
        type: note
        date: <YYYY-MM-DD>
        tags: []
        ---

        # INDEX of <bucket-name>

        """;

    private string _sandboxPath = "";
    private string _templatesPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-create-bucket-tests-" + Guid.NewGuid().ToString("N"));
        _templatesPath = Path.Combine(_sandboxPath, "templates");
        Directory.CreateDirectory(_templatesPath);
        File.WriteAllText(Path.Combine(_templatesPath, "index.template.md"), TemplateContent);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void CreateBucket_DirectlyUnderRoot_CreatesFolderAndIndexFromTemplate()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "projects");

        Assert.That(result.Succeeded, Is.True);
        var bucketPath = Path.Combine(rootPath, "projects");
        Assert.That(Directory.Exists(bucketPath), Is.True);
        var indexContent = File.ReadAllText(Path.Combine(bucketPath, "index.md"));
        Assert.That(indexContent, Does.Contain("# INDEX of projects"));
        Assert.That(indexContent, Does.Contain($"date: {DateTime.Now:yyyy-MM-dd}"));
    }

    [Test]
    public void CreateBucket_NestedUnderAnotherBucket_CreatesFolderAndIndexFromTemplate()
    {
        var parentBucketPath = Path.Combine(_sandboxPath, "root", "projects");
        Directory.CreateDirectory(parentBucketPath);

        var result = CreateNewBucketCommand.CreateBucket(parentBucketPath, _templatesPath, "ckl-builder");

        Assert.That(result.Succeeded, Is.True);
        var bucketPath = Path.Combine(parentBucketPath, "ckl-builder");
        Assert.That(Directory.Exists(bucketPath), Is.True);
        var indexContent = File.ReadAllText(Path.Combine(bucketPath, "index.md"));
        Assert.That(indexContent, Does.Contain("# INDEX of ckl-builder"));
    }

    [Test]
    public void CreateBucket_ReplacesDateAndBucketNamePlaceholders_InSamePass()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "diary");

        Assert.That(result.Succeeded, Is.True);
        var indexContent = File.ReadAllText(Path.Combine(rootPath, "diary", "index.md"));
        Assert.That(indexContent, Does.Not.Contain("<YYYY-MM-DD>"));
        Assert.That(indexContent, Does.Not.Contain("<bucket-name>"));
    }

    [Test]
    public void CreateBucket_MissingTemplateFile_ReturnsFailure_AndCreatesNoFolder()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);
        File.Delete(Path.Combine(_templatesPath, "index.template.md"));

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "projects");

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("index.template.md"));
        Assert.That(Directory.Exists(Path.Combine(rootPath, "projects")), Is.False);
    }

    [Test]
    public void CreateBucket_BucketAlreadyExists_ReturnsFailure()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(Path.Combine(rootPath, "projects"));

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "projects");

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("already exists"));
    }

    [Test]
    public void CreateBucket_EmptyBucketName_ReturnsFailure()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "  ");

        Assert.That(result.Succeeded, Is.False);
    }
}
