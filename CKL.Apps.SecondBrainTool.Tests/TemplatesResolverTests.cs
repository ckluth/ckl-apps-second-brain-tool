using CKL.Apps.SecondBrainTool.Environment;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class TemplatesResolverTests
{
    private string _sandboxPath = "";

    [SetUp]
    public void SetUp()
    {
        _sandboxPath = Path.Combine(Path.GetTempPath(), "sbt-templates-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_sandboxPath);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(_sandboxPath, recursive: true);
    }

    [Test]
    public void Resolve_TemplatesFolderPresent_ReturnsTemplatesPath()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        var templatesPath = Path.Combine(_sandboxPath, "templates");
        Directory.CreateDirectory(rootPath);
        Directory.CreateDirectory(templatesPath);

        var result = TemplatesResolver.Resolve(rootPath);

        Assert.That(result.Succeeded, Is.True);
        Assert.That(result.Value, Is.EqualTo(templatesPath));
    }

    [Test]
    public void Resolve_TemplatesFolderMissing_ReturnsFailure()
    {
        var rootPath = Path.Combine(_sandboxPath, "root");
        Directory.CreateDirectory(rootPath);

        var result = TemplatesResolver.Resolve(rootPath);

        Assert.That(result.Succeeded, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("'templates'"));
    }
}
