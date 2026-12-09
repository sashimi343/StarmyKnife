using System.Runtime.InteropServices;
using System.Windows;

namespace StarmyKnife.Helpers;

/// <summary>
/// Clipboard access that does not crash when another application holds the clipboard.
/// </summary>
internal static class ClipboardHelper
{
    internal static bool TrySetText(string text)
    {
        try
        {
            Clipboard.SetText(text);
            return true;
        }
        catch (COMException)
        {
            ShowAccessFailed();
            return false;
        }
    }

    internal static bool TryGetText(out string text)
    {
        try
        {
            text = Clipboard.GetText();
            return true;
        }
        catch (COMException)
        {
            text = string.Empty;
            ShowAccessFailed();
            return false;
        }
    }

    private static void ShowAccessFailed()
        => MessageBox.Show(Properties.Resources.Common_ClipboardAccessFailed, Properties.Resources.AppDisplayName, MessageBoxButton.OK, MessageBoxImage.Warning);
}
