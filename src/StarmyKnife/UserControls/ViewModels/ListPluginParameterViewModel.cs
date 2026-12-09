using Prism.Events;
using Prism.Navigation;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.PluginInterfaces.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace StarmyKnife.UserControls.ViewModels
{
    public class ListPluginParameterViewModel : PluginParameterViewModelBase
    {
        private readonly ListPluginParameter _parameter;
        private int _selectedIndex;

        public IEnumerable<ListItem> Items => _parameter.Items;

        public int SelectedIndex
        {
            get
            {
                return _selectedIndex;
            }
            set
            {
                _parameter.SelectedIndex = value;
                SetProperty(ref _selectedIndex, value);
                NotifyChanged();
            }
        }

        public ListPluginParameterViewModel(ListPluginParameter parameter, Action onChanged) : base(parameter, onChanged)
        {
            _parameter = parameter;
            _selectedIndex = _parameter.SelectedIndex;
        }
    }
}
