using System.Runtime.InteropServices;
using CKL.Apps.SecondBrainTool.Contracts;
using CKL.Libs.ResultPattern;

namespace CKL.Apps.SecondBrainTool.Environment;

/// <inheritdoc cref="IClipboardHelper" />
public sealed class ClipboardHelper : IClipboardHelper
{
    private const uint CfUnicodeText = 13;
    private const uint GmemMoveable = 0x0002;

    // Never instantiated — the type only exists to carry the static, Result-native API below.
    private ClipboardHelper()
    {
    }

    /// <inheritdoc />
    public static Result SetText(string text)
    {
        if (!OpenClipboard(IntPtr.Zero))
        {
            return Result.Fail("Failed to open the clipboard.");
        }

        try
        {
            return CopyToClipboard(text);
        }
        catch (Exception ex)
        {
            return ex;
        }
        finally
        {
            CloseClipboard();
        }
    }

    private static Result CopyToClipboard(string text)
    {
        EmptyClipboard();

        var byteCount = (text.Length + 1) * sizeof(char); // UTF-16 + null terminator
        var globalHandle = GlobalAlloc(GmemMoveable, (UIntPtr)byteCount);
        if (globalHandle == IntPtr.Zero)
        {
            return Result.Fail("Failed to allocate global memory for the clipboard.");
        }

        var target = GlobalLock(globalHandle);
        Marshal.Copy(text.ToCharArray(), 0, target, text.Length);
        GlobalUnlock(globalHandle);

        return SetClipboardData(CfUnicodeText, globalHandle) == IntPtr.Zero
            ? Result.Fail("Failed to set the clipboard data.")
            : Result.Success;
    }

    [DllImport("user32.dll")]
    private static extern bool OpenClipboard(IntPtr hWndOwner);

    [DllImport("user32.dll")]
    private static extern bool CloseClipboard();

    [DllImport("user32.dll")]
    private static extern bool EmptyClipboard();

    [DllImport("user32.dll")]
    private static extern IntPtr SetClipboardData(uint uFormat, IntPtr hMem);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GlobalLock(IntPtr hMem);

    [DllImport("kernel32.dll")]
    private static extern bool GlobalUnlock(IntPtr hMem);
}
