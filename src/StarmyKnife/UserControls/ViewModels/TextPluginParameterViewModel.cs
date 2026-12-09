using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using StarmyKnife.PluginInterfaces.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xaml;

namespace StarmyKnife.UserControls.ViewModels
{
    public class TextPluginParameterViewModel : PluginParameterViewModelBase
    {
        private TextPluginParameter _parameter;
        private string _text;

        public string Text
        {
            get
            {
                return _text;
            }
            set
            {
                _parameter.Text = value;
                SetProperty(ref _text, value);
                NotifyChanged();
            }
        }

        public TextPluginParameterViewModel(TextPluginParameter parameter, Action onChanged) : base(parameter, onChanged)
        {
            _parameter = parameter;
            Text = _parameter.Text;
        }
    }
}
