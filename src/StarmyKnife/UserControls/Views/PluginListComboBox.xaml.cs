using StarmyKnife.Core.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace StarmyKnife.UserControls.Views
{
    /// <summary>
    /// PartialSearchComboBox.xaml の相互作用ロジック
    /// </summary>
    public partial class PluginListComboBox : ComboBox
    {
        private TextBox _textBox = null;
        private Popup _popUp = null;

        // デバウンス用（Task.Delay + CancellationTokenSource）
        private CancellationTokenSource _debounceCts;
        private const int DebounceMilliseconds = 300;

        // 正規化済みの現在の検索クエリ（Filter はこれを参照する）
        private string _currentQueryNormalized = string.Empty;

        public static readonly DependencyProperty SubmitCommandProperty =
            DependencyProperty.Register(nameof(SubmitCommand), typeof(ICommand), typeof(PluginListComboBox), new PropertyMetadata(null));

        /// <summary>
        /// Executed when the user decides on a plugin by clicking it or by pressing Enter.
        /// </summary>
        public ICommand SubmitCommand
        {
            get => (ICommand)GetValue(SubmitCommandProperty);
            set => SetValue(SubmitCommandProperty, value);
        }

        public PluginListComboBox()
        {
            InitializeComponent();
            this.Loaded += OnLoaded;
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            // Clear the selection when the text is edited. Otherwise, refreshing the filter makes
            // ComboBox overwrite the text being typed with the name of the selected plugin.
            // This must be done here, not in TextBox.TextChanged: ComboBox does not touch the text
            // on selection changes only while it is updating the Text property.
            if (e.Property == TextProperty && SelectedItem is PluginHost selected && Text != selected.Name)
            {
                SetCurrentValue(SelectedItemProperty, null);
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.None && !string.IsNullOrWhiteSpace(Text))
            {
                e.Handled = true;
                SubmitSelectedOrFirstMatch();
                return;
            }

            base.OnPreviewKeyDown(e);
        }

        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseLeftButtonUp(e);

            if (e.OriginalSource is DependencyObject source && ContainerFromElement(source) is ComboBoxItem)
            {
                // The item is selected after this event
                Dispatcher.BeginInvoke(Submit);
            }
        }

        private void SubmitSelectedOrFirstMatch()
        {
            if (SelectedItem == null)
            {
                // The filter may not be up to date because it is debounced
                _debounceCts?.Cancel();
                var query = SearchTextNormalizer.Normalize(Text);
                var match = ItemsSource?.OfType<PluginHost>().FirstOrDefault(p => p.SearchText.Contains(query));
                if (query.Length == 0 || match == null)
                {
                    return;
                }

                _currentQueryNormalized = query;
                CollectionViewSource.GetDefaultView(ItemsSource).Refresh();
                SetCurrentValue(SelectedItemProperty, match);
            }

            SetCurrentValue(IsDropDownOpenProperty, false);
            Submit();
        }

        private void Submit()
        {
            if (SelectedItem != null && SubmitCommand?.CanExecute(null) == true)
            {
                SubmitCommand.Execute(null);
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // 同一 Loaded が複数回呼ばれても二重登録しない
            if (_textBox != null)
            {
                return;
            }

            _textBox = this.Template.FindName("PART_EditableTextBox", this) as TextBox;
            _popUp = this.Template.FindName("PART_Popup", this) as Popup;

            if (_textBox != null)
            {
                // ItemsSource に CollectionView を設定
                var collectionView = CollectionViewSource.GetDefaultView(this.ItemsSource);
                if (collectionView != null)
                {
                    collectionView.Filter = FilterPredicate;
                }

                _textBox.TextChanged += OnTextBoxTextChanged;

                _textBox.GotFocus += delegate
                {
                    if (!_popUp?.IsOpen ?? false)
                    {
                        _popUp.IsOpen = true;
                    }
                };

                _textBox.LostFocus += delegate
                {
                    if (_popUp?.IsOpen ?? false)
                    {
                        _popUp.IsOpen = false;
                    }
                };
            }
        }

        private async void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
        {
            var text = _textBox?.Text ?? string.Empty;

            // 既存の待機があるならキャンセル
            _debounceCts?.Cancel();
            _debounceCts?.Dispose();
            _debounceCts = new CancellationTokenSource();
            var token = _debounceCts.Token;

            // 入力があるときにポップアップを開く（即時）
            if (!string.IsNullOrEmpty(text) && !(_popUp?.IsOpen ?? false))
            {
                _popUp.IsOpen = true;
            }

            // 空文字ならすぐに検索結果をリセット（ユーザーの操作感向上）
            if (string.IsNullOrEmpty(text))
            {
                // キャンセル不要、すぐに反映
                _currentQueryNormalized = string.Empty;
                Dispatcher.Invoke(() =>
                {
                    var collectionView = CollectionViewSource.GetDefaultView(this.ItemsSource);
                    collectionView.Refresh();
                });
                return;
            }

            try
            {
                // デバウンス待機（キャンセル可能）
                await Task.Delay(DebounceMilliseconds, token);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            // キャンセルされていなければ正規化して UI スレッドで反映
            var normalized = SearchTextNormalizer.Normalize(text);
            _currentQueryNormalized = normalized;

            // UI スレッドで Items.Refresh を呼び出す
            Dispatcher.Invoke(() =>
            {
                var collectionView = CollectionViewSource.GetDefaultView(this.ItemsSource);
                collectionView.Refresh();
            });
        }

        private bool FilterPredicate(object obj)
        {
            if (string.IsNullOrEmpty(_currentQueryNormalized))
            {
                return true;
            }

            var item = obj as PluginHost;
            return item?.SearchText.Contains(_currentQueryNormalized) ?? false;
        }
    }
}
