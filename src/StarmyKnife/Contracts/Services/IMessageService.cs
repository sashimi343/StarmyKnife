using System.Windows;

namespace StarmyKnife.Contracts.Services;

public interface IMessageService
{
    void Show(string message, string caption = "", MessageBoxImage icon = MessageBoxImage.None);
}
