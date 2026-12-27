using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

using StarmyKnife.Helpers;

namespace StarmyKnife.UserControls.Views
{
    /// <summary>
    /// ClipboardButton.xaml の相互作用ロジック
    /// </summary>
    public partial class ClipboardButton : UserControl
    {
        public ClipboardButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty CopyTextProperty =
            DependencyProperty.Register(nameof(CopyText), typeof(object), typeof(ClipboardButton), new PropertyMetadata(null));

        /// <summary>
        /// The text to copy: a string, a list of lines, or a function that is called when the button is clicked.
        /// </summary>
        public object CopyText
        {
            get => GetValue(CopyTextProperty);
            set => SetValue(CopyTextProperty, value);
        }

        /// <summary>
        /// The label of the button. Set it when "Copy" does not tell what is copied.
        /// </summary>
        public string Label
        {
            get => LabelText.Text;
            set => LabelText.Text = value;
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            var textToCopy = CopyText switch
            {
                string text => text,
                IEnumerable<string> list => string.Join(Environment.NewLine, list),
                Func<string> getText => getText(),
                _ => string.Empty,
            };

            if (!string.IsNullOrEmpty(textToCopy) && ClipboardHelper.TrySetText(textToCopy))
            {
                CopiedNotification.Show(CopyBtn, PlacementMode.Bottom);
            }
        }
    }
}
