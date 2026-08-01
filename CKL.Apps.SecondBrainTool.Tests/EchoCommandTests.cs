using CKL.Apps.SecondBrainTool.Commands;
using CKL.Libs.ResultPattern;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class EchoCommandTests
{
    [Test]
    public void Execute_WithArguments_Succeeds()
    {
        var result = EchoCommand.Execute("C:\\notes\\file.md", "12", "selected text");

        Assert.That(result.Succeeded, Is.True);
    }

    [Test]
    public void Execute_WithArguments_PrintsAllThreeValues()
    {
        var writer = new StringWriter();
        var previousOut = Console.Out;
        Console.SetOut(writer);

        try
        {
            EchoCommand.Execute("C:\\notes\\file.md", "12", "selected text");
        }
        finally
        {
            Console.SetOut(previousOut);
        }

        var output = writer.ToString();

        Assert.That(output, Does.Contain("C:\\notes\\file.md"));
        Assert.That(output, Does.Contain("12"));
        Assert.That(output, Does.Contain("selected text"));
    }

    [Test]
    public void Execute_WithEmptyArguments_SucceedsAndPrintsEmptyValues()
    {
        var writer = new StringWriter();
        var previousOut = Console.Out;
        Console.SetOut(writer);

        Result result;
        try
        {
            result = EchoCommand.Execute("", "", "");
        }
        finally
        {
            Console.SetOut(previousOut);
        }

        Assert.That(result.Succeeded, Is.True);
        Assert.That(writer.ToString(), Does.Contain("source-file-path: "));
    }
}
