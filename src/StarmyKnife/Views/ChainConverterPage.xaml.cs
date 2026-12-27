using System.Windows;
using System.Windows.Controls;

using StarmyKnife.ViewModels;

namespace StarmyKnife.Views;

public partial class ChainConverterPage : UserControl
{
    public ChainConverterPage()
    {
        InitializeComponent();
        Loaded += FocusInputOnStartup;
    }

    // Lets the user paste a text right after launching the application
    private void FocusInputOnStartup(object sender, RoutedEventArgs e)
    {
        Loaded -= FocusInputOnStartup;
        InputBox.Focus();
    }

    private void InputBox_TextChanged(object sender, TextChangedEventArgs e)
        => (DataContext as ChainConverterViewModel)?.CheckAutoConvertCommand.Execute();
}
