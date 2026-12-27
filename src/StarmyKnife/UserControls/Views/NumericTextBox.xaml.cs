using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using StarmyKnife.Helpers;

namespace StarmyKnife.UserControls.Views
{
    /// <summary>
    /// NumericTextBox.xaml の相互作用ロジック
    /// </summary>
    public partial class NumericTextBox : TextBox
    {
        private const string RegexUnnecessarySign = @"(^\.|\.$|^[-.]+$|[-.][-.]+)";

        public bool IsInteger { get; set; } = true;

        public NumericTextBox()
        {
            InitializeComponent();
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = (TextBox)sender;
            e.Handled = !NumericInputValidator.IsValid(e.Text, textBox.Text, textBox.SelectedText, textBox.CaretIndex, IsInteger);
        }

        private void TextBox_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var textBox = (TextBox)sender;
            var currentStr = textBox.Text;
            textBox.Text = Regex.Replace(currentStr, RegexUnnecessarySign, "");
        }
    }
}
