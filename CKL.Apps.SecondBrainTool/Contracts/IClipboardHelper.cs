using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Contracts;

/// <summary>
/// Puts plain text on the Windows clipboard via the Win32 clipboard API, so a command can hand
/// the user something (e.g. a generated back-link) ready to paste, without shelling out to a
/// third-party clipboard package.
/// </summary>
public interface IClipboardHelper
{
    /// <summary>
    /// Replaces the clipboard's contents with <paramref name="text"/> as Unicode text. Returns a
    /// <see cref="Result"/> failure — never throws — when the clipboard can't be opened or
    /// populated (e.g. no desktop/window-station access).
    /// </summary>
    static abstract Result SetText(string text);
}
