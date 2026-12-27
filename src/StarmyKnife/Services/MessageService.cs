using System.Windows;

using StarmyKnife.Contracts.Services;

namespace StarmyKnife.Services;

public class MessageService : IMessageService
{
    public void Show(string message, string caption = "", MessageBoxImage icon = MessageBoxImage.None)
        => MessageBox.Show(message, caption, MessageBoxButton.OK, icon);
}
