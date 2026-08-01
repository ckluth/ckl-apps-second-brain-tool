using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Menu;

/// <summary>One numbered entry in the command menu: its digit, its display title, and the command it runs.</summary>
public sealed record MenuCommand(int Number, string Title, Func<string, string, string, Result> Execute);
