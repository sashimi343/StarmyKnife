using Prism.Events;
using StarmyKnife.PluginInterfaces.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarmyKnife.UserControls.ViewModels
{
    public class FlagPluginParameterViewModel : PluginParameterViewModelBase
    {
        private readonly FlagPluginParameter _parameter;
        private bool _isChecked;

        public bool IsChecked
        {
            get
            {
                return _parameter.Value;
            }
            set
            {
                _parameter.Value = value;
                SetProperty(ref _isChecked, value);
                NotifyChanged();
            }
        }

        public FlagPluginParameterViewModel(FlagPluginParameter parameter, Action onChanged) : base(parameter, onChanged)
        {
            _parameter = parameter;
            IsChecked = _parameter.Value;
        }
    }
}
