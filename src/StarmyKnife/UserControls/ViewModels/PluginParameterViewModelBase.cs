using Prism.Mvvm;
using StarmyKnife.PluginInterfaces;
using System;

namespace StarmyKnife.UserControls.ViewModels
{
    public abstract class PluginParameterViewModelBase : BindableBase
    {
        private readonly IPluginParameter _pluginParameter;
        private readonly Action _onChanged;

        public string Name { get; }
        public string HelpText => _pluginParameter.HelpText ?? string.Empty;
        public bool HasHelpText => !string.IsNullOrWhiteSpace(_pluginParameter.HelpText);

        public PluginParameterViewModelBase(IPluginParameter parameter, Action onChanged)
        {
            _pluginParameter = parameter;
            _onChanged = onChanged;
            Name = parameter.Name;
        }

        protected void NotifyChanged() => _onChanged?.Invoke();
    }
}
