using System.Runtime.ExceptionServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

using StarmyKnife.Core.Models;
using StarmyKnife.Core.Services;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.UserControls.Views;

using Xunit;

namespace StarmyKnife.Tests.XUnit;

public class PluginListComboBoxTests
{
    [Theory]
    [InlineData("")]
    [InlineData("url")]
    [InlineData("Wide to narro")]
    public void EditingTextAfterSelection_KeepsTypedTextAndClearsSelection(string typedText)
    {
        RunOnStaThread(() =>
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var plugins = new PluginLoaderService().GetPlugins<IConverter>(out _).ToList();
            var comboBox = new PluginListComboBox { ItemsSource = plugins };
            TextSearch.SetTextPath(comboBox, nameof(PluginHost.Name));
            var window = new Window { Content = comboBox, ShowInTaskbar = false, ShowActivated = false };
            window.Show();
            try
            {
                Wait(50);
                var textBox = (TextBox)comboBox.Template.FindName("PART_EditableTextBox", comboBox);

                // Select a plugin and let the filter be applied to its name
                var selected = plugins.Last(p => !p.SearchText.Contains("url"));
                comboBox.SelectedItem = selected;
                Wait(500);
                Assert.Equal(selected.Name, textBox.Text);
                Assert.Same(selected, comboBox.SelectedItem);

                textBox.Text = typedText;
                Wait(500);

                Assert.Equal(typedText, textBox.Text);
                Assert.Null(comboBox.SelectedItem);

                // A plugin can be selected again from the filtered list
                var next = CollectionViewSource.GetDefaultView(plugins).Cast<PluginHost>().First();
                comboBox.SelectedItem = next;
                Wait(500);
                Assert.Equal(next.Name, textBox.Text);
                Assert.Same(next, comboBox.SelectedItem);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static void Wait(int milliseconds)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(milliseconds) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void RunOnStaThread(Action action)
    {
        ExceptionDispatchInfo error = null;
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ExceptionDispatchInfo.Capture(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        error?.Throw();
    }
}
