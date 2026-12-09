using Prism.Events;
using StarmyKnife.PluginInterfaces.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarmyKnife.UserControls.ViewModels
{
    public class NumericPluginParameterViewModel : PluginParameterViewModelBase
    {
        private NumericPluginParameter _parameter;
        private decimal _value;

        public decimal Value
        {
            get
            {
                return _value;
            }
            set
            {
                _parameter.Value = value;
                SetProperty(ref _value, value);
                NotifyChanged();
            }
        }

        public NumericPluginParameterViewModel(NumericPluginParameter parameter, Action onChanged) : base(parameter, onChanged)
        {
            _parameter = parameter;
            Value = parameter.Value;
        }
    }
}
