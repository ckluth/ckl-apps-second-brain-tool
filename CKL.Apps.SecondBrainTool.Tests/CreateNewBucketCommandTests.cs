using CKL.Apps.SecondBrainTool.Commands;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class CreateNewBucketCommandTests
{
    private const string IndexTemplateContent = """
        ---
        type: note
        date: <YYYY-MM-DD>
        tags: []
        ---

        # INDEX of <bucket-name>
        bucket-path:

        """;

    private const string MainTemplateContent = """
        ---
        type: note
        date: <YYYY-MM-DD>
        tags: []
        ---

        # MAIN of <bucket-name>
        bucket-path:

        """;

    private string _sandboxPath = "";
    private string _templatesPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-create-bucket-tests-" + Guid.NewGuid().ToString("N"));
        _templatesPath = Path.Combine(_sandboxPath, "templates");
        Directory.CreateDirectory(_templatesPath);
        File.WriteAllText(Path.Combine(_templatesPath, "index.template.md"), IndexTemplateContent);
        File.WriteAllText(Path.Combine(_templatesPath, "main.template.md"), MainTemplateContent);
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
        var indexContent = File.ReadAllText(Path.Combine(bucketPath, "_index.md"));
        Assert.That(indexContent, Does.Contain("# INDEX of projects"));
        Assert.That(indexContent, Does.Contain($"date: {DateTime.Now:yyyy-MM-dd}"));
    }

    [Test]
    public void CreateBucket_DirectlyUnderRoot_CreatesMainFromTemplate()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "projects");

        Assert.That(result.Succeeded, Is.True);
        var bucketPath = Path.Combine(rootPath, "projects");
        Assert.That(File.Exists(Path.Combine(bucketPath, "_main.md")), Is.True);
        var mainContent = File.ReadAllText(Path.Combine(bucketPath, "_main.md"));
        Assert.That(mainContent, Does.Contain("# MAIN of projects"));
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
        var indexContent = File.ReadAllText(Path.Combine(bucketPath, "_index.md"));
        Assert.That(indexContent, Does.Contain("# INDEX of ckl-builder"));
    }

    [Test]
    public void CreateBucket_ReplacesDateAndBucketNamePlaceholders_InSamePass()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "diary");

        Assert.That(result.Succeeded, Is.True);
        var indexContent = File.ReadAllText(Path.Combine(rootPath, "diary", "_index.md"));
        Assert.That(indexContent, Does.Not.Contain("<YYYY-MM-DD>"));
        Assert.That(indexContent, Does.Not.Contain("<bucket-name>"));
    }

    [Test]
    public void CreateBucket_ReplacesBucketPathPlaceholder_WithRootRelativePath()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "diary");

        Assert.That(result.Succeeded, Is.True);
        var indexContent = File.ReadAllText(Path.Combine(rootPath, "diary", "_index.md"));
        Assert.That(indexContent, Does.Contain("bucket-path: diary"));
    }

    [Test]
    public void CreateBucket_MissingIndexTemplateFile_ReturnsFailure_AndCreatesNoFolder()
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
    public void CreateBucket_MissingMainTemplateFile_ReturnsFailure()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);
        File.Delete(Path.Combine(_templatesPath, "main.template.md"));

        var result = CreateNewBucketCommand.CreateBucket(rootPath, _templatesPath, "projects");

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("main.template.md"));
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

    [Test]
    public void CreateBackLink_InsertsLinkAtGivenLine()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var bucketPath = Path.Combine(rootPath, "projects");
        Directory.CreateDirectory(bucketPath);
        var mainFilePath = Path.Combine(bucketPath, "_main.md");
        File.WriteAllText(mainFilePath, "# MAIN of projects");
        var sourceFilePath = Path.Combine(rootPath, "notes.md");
        File.WriteAllText(sourceFilePath, "line one\nline two\nline three");

        var result = CreateNewBucketCommand.CreateBackLink(sourceFilePath, mainFilePath, "projects", 2);

        Assert.That(result.Succeeded, Is.True);
        var lines = File.ReadAllLines(sourceFilePath);
        Assert.That(lines[1], Does.Contain("[projects]"));
    }

    [Test]
    public void CreateBackLink_BuildsRelativeLinkPath_WalkingUpToRoot()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var bucketPath = Path.Combine(rootPath, "projects");
        Directory.CreateDirectory(bucketPath);
        var mainFilePath = Path.Combine(bucketPath, "_main.md");
        File.WriteAllText(mainFilePath, "# MAIN of projects");
        var sourceBucketPath = Path.Combine(rootPath, "diary");
        Directory.CreateDirectory(sourceBucketPath);
        var sourceFilePath = Path.Combine(sourceBucketPath, "notes.md");
        File.WriteAllText(sourceFilePath, "line one");

        var result = CreateNewBucketCommand.CreateBackLink(sourceFilePath, mainFilePath, "projects", 1);

        Assert.That(result.Succeeded, Is.True);
        var lines = File.ReadAllLines(sourceFilePath);
        Assert.That(lines[0], Does.Contain("(../projects/_main.md)"));
    }
}
