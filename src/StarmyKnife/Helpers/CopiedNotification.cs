using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace StarmyKnife.Helpers;

/// <summary>
/// Short-lived popup that tells the user that a text has been copied to the clipboard.
/// </summary>
internal static class CopiedNotification
{
    private static readonly TimeSpan DisplayTime = TimeSpan.FromSeconds(1.5);
    private static Popup _current;

    internal static void Show(UIElement target, PlacementMode placement)
    {
        if (_current != null)
        {
            _current.IsOpen = false;
        }

        var text = new TextBlock { Text = Properties.Resources.Common_CopiedToClipboardMessage };
        text.SetResourceReference(TextBlock.ForegroundProperty, "MahApps.Brushes.ThemeBackground");
        var border = new Border { Child = text, Padding = new Thickness(8, 4, 8, 4), CornerRadius = new CornerRadius(4) };
        border.SetResourceReference(Border.BackgroundProperty, "MahApps.Brushes.ThemeForeground");

        var popup = new Popup
        {
            Child = border,
            PlacementTarget = target,
            Placement = placement,
            VerticalOffset = 4,
            AllowsTransparency = true,
            IsHitTestVisible = false,
            PopupAnimation = PopupAnimation.Fade,
            IsOpen = true,
        };
        _current = popup;

        var timer = new DispatcherTimer { Interval = DisplayTime };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            popup.IsOpen = false;
        };
        timer.Start();
    }
}
