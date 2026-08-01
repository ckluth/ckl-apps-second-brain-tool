using CKL.Apps.SecondBrainTool.Menu;
using CKL.Libs.ResultPattern;
using NUnit.Framework;

namespace CKL.Apps.SecondBrainTool.Tests;

[TestFixture]
public class MenuDispatcherTests
{
    private static IReadOnlyList<MenuCommand> OneCommand() =>
    [
        new MenuCommand(1, "Echo", (_, _, _) => Result.Success),
    ];

    [Test]
    public void ResolveCommand_WithMatchingDigitKey_ReturnsCommand()
    {
        var commands = OneCommand();
        var key = new ConsoleKeyInfo('1', ConsoleKey.D1, false, false, false);

        var resolved = MenuDispatcher.ResolveCommand(key, commands);

        Assert.That(resolved, Is.Not.Null);
        Assert.That(resolved!.Number, Is.EqualTo(1));
    }

    [Test]
    public void ResolveCommand_WithMatchingNumPadKey_ReturnsCommand()
    {
        var commands = OneCommand();
        var key = new ConsoleKeyInfo('1', ConsoleKey.NumPad1, false, false, false);

        var resolved = MenuDispatcher.ResolveCommand(key, commands);

        Assert.That(resolved, Is.Not.Null);
        Assert.That(resolved!.Number, Is.EqualTo(1));
    }

    [Test]
    public void ResolveCommand_WithEscapeKey_ReturnsNull()
    {
        var commands = OneCommand();
        var key = new ConsoleKeyInfo('\x1b', ConsoleKey.Escape, false, false, false);

        var resolved = MenuDispatcher.ResolveCommand(key, commands);

        Assert.That(resolved, Is.Null);
    }

    [TestCase('0')]
    [TestCase('9')]
    [TestCase('x')]
    public void ResolveCommand_WithUnrecognizedKey_ReturnsNull(char pressed)
    {
        var commands = OneCommand();
        var key = new ConsoleKeyInfo(pressed, ConsoleKey.NoName, false, false, false);

        var resolved = MenuDispatcher.ResolveCommand(key, commands);

        Assert.That(resolved, Is.Null);
    }

    [Test]
    public void ResolveCommand_WithEscapeKey_NeverInvokesACommand()
    {
        var invoked = false;
        IReadOnlyList<MenuCommand> commands =
        [
            new MenuCommand(1, "Echo", (_, _, _) =>
            {
                invoked = true;
                return Result.Success;
            }),
        ];
        var key = new ConsoleKeyInfo('\x1b', ConsoleKey.Escape, false, false, false);

        var resolved = MenuDispatcher.ResolveCommand(key, commands);

        Assert.That(resolved, Is.Null);
        Assert.That(invoked, Is.False);
    }
}
