using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

using StarmyKnife.UserControls.ViewModels;

namespace StarmyKnife.UserControls.Views
{
    /// <summary>
    /// Editor of a chain of converters, shared by the pages whose view model has a list of plugin boxes.
    /// The boxes are reordered by dragging their handle, or with the arrow keys while the handle has the focus.
    /// </summary>
    public partial class PluginChainView : UserControl
    {
        private const double AutoScrollMargin = 24;
        private const double AutoScrollStep = 12;

        private readonly DispatcherTimer _autoScrollTimer;
        private Thumb _draggedThumb;
        private int _dragIndex;
        private int _dropIndex;

        public PluginChainView()
        {
            InitializeComponent();

            // Keeps scrolling while the mouse is held still at the edge
            _autoScrollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            _autoScrollTimer.Tick += (_, _) => AutoScroll();
        }

        private ObservableCollection<PluginParameterBoxViewModel> PluginBoxes
            => (ObservableCollection<PluginParameterBoxViewModel>)Boxes.ItemsSource;

        /// <summary>
        /// Gets the index that the dragged box will have when it is dropped at the specified position.
        /// </summary>
        /// <param name="boxes">Top and height of each box in the current order.</param>
        public static int GetDropIndex(IReadOnlyList<(double Top, double Height)> boxes, int dragIndex, double y)
            => boxes.Where((box, i) => i != dragIndex && box.Top + box.Height / 2 < y).Count();

        private void Boxes_DragStarted(object sender, DragStartedEventArgs e)
        {
            if (e.OriginalSource is not Thumb { DataContext: PluginParameterBoxViewModel box } thumb)
            {
                return; // Thumb of a scroll bar
            }

            _draggedThumb = thumb;
            _dragIndex = _dropIndex = PluginBoxes.IndexOf(box);
            GetContainer(_dragIndex).Opacity = 0.5;
            FocusHandle(_dragIndex); // To receive the Escape key
            _autoScrollTimer.Start();
        }

        private void Boxes_DragDelta(object sender, DragDeltaEventArgs e)
        {
            if (_draggedThumb != null)
            {
                UpdateDropIndex();
            }
        }

        private void Boxes_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            if (_draggedThumb == null)
            {
                return;
            }

            _draggedThumb = null;
            _autoScrollTimer.Stop();
            DropIndicator.Visibility = Visibility.Collapsed;
            GetContainer(_dragIndex)?.ClearValue(OpacityProperty);

            if (!e.Canceled && _dropIndex != _dragIndex)
            {
                PluginBoxes.Move(_dragIndex, _dropIndex);
            }
        }

        private void Boxes_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_draggedThumb != null)
            {
                if (e.Key == Key.Escape)
                {
                    _draggedThumb.CancelDrag();
                }
                e.Handled = true; // The order must not change while dragging
                return;
            }

            if (e.Key is not (Key.Up or Key.Down)
                || e.OriginalSource is not Thumb { DataContext: PluginParameterBoxViewModel box })
            {
                return;
            }

            e.Handled = true;
            var index = PluginBoxes.IndexOf(box);
            var newIndex = index + (e.Key == Key.Up ? -1 : 1);
            if (newIndex < 0 || newIndex >= PluginBoxes.Count)
            {
                return;
            }

            PluginBoxes.Move(index, newIndex);

            // Moving a box takes the focus away from it. Give it back so that the key can be pressed repeatedly
            Boxes.UpdateLayout();
            GetContainer(newIndex).BringIntoView();
            FocusHandle(newIndex);
        }

        private void FocusHandle(int index)
            => GetContainer(index).MoveFocus(new TraversalRequest(FocusNavigationDirection.First));

        private void UpdateDropIndex()
        {
            var boxes = Enumerable.Range(0, PluginBoxes.Count)
                .Select(GetContainer)
                .Select(c => (Top: c.TranslatePoint(default, Boxes).Y, Height: c.ActualHeight))
                .ToList();
            _dropIndex = GetDropIndex(boxes, _dragIndex, Mouse.GetPosition(Boxes).Y);

            var target = boxes[_dropIndex];
            // Center the indicator in the gap (the top margin of a box) above or below the target
            var y = _dropIndex < _dragIndex ? target.Top : target.Top + target.Height;
            DropIndicator.Margin = new Thickness(0, y + 2, 0, 0);
            DropIndicator.Visibility = _dropIndex == _dragIndex ? Visibility.Collapsed : Visibility.Visible;
        }

        private void AutoScroll()
        {
            var y = Mouse.GetPosition(BoxesScrollViewer).Y;
            var step = y < AutoScrollMargin ? -AutoScrollStep
                : y > BoxesScrollViewer.ActualHeight - AutoScrollMargin ? AutoScrollStep
                : 0;
            if (step != 0 && BoxesScrollViewer.ScrollableHeight > 0)
            {
                BoxesScrollViewer.ScrollToVerticalOffset(BoxesScrollViewer.VerticalOffset + step);
                UpdateDropIndex();
            }
        }

        private FrameworkElement GetContainer(int index)
            => (FrameworkElement)Boxes.ItemContainerGenerator.ContainerFromIndex(index);
    }
}
