using Prism.Commands;
using Prism.Mvvm;
using StarmyKnife.Core.Models;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.PluginInterfaces.Internal;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace StarmyKnife.UserControls.ViewModels
{
    public class PluginParameterBoxViewModel : BindableBase
    {
        private readonly PluginHost _pluginHost;
        private readonly PluginParameterCollection _parameters;
        private List<PluginParameterViewModelBase> _parameterViewModels;
        private bool _canMoveUp;
        private bool _canMoveDown;
        private bool _isEnabled;

        public ObservableCollection<PluginParameterViewModelBase> ParametersViewModels
        {
            get
            {
                return new ObservableCollection<PluginParameterViewModelBase>(_parameterViewModels);
            }
            set
            {
                SetProperty(ref _parameterViewModels, value.ToList());
            }
        }

        public IPlugin Plugin => _pluginHost.Plugin;
        public PluginParameterCollection Parameters => _parameters;

        public string Name => _pluginHost.Name;

        public bool IsDeletable { get; set; } = false;

        public bool IsDisablable { get; set; } = false;

        public Visibility DisabledCheckboxVisibility
        {
            get
            {
                return IsDisablable ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public Visibility DeleteButtonVisibility
        {
            get
            {
                return IsDeletable ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public bool IsMovable { get; set; } = false;

        public Visibility MoveButtonVisibility
        {
            get
            {
                return IsMovable ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public bool CanMoveUp
        {
            get { return _canMoveUp; }
            set { SetProperty(ref _canMoveUp, value); }
        }

        public bool CanMoveDown
        {
            get { return _canMoveDown; }
            set { SetProperty(ref _canMoveDown, value); }
        }

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set
            {
                SetProperty(ref _isEnabled, value);
                OnParameterChanged();
            }
        }

        public Visibility NoParametersLabelVisibility
        {
            get
            {
                // In a chain, a box without parameters is clear enough without the label
                return _parameterViewModels.Count == 0 && !IsDeletable ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        public event EventHandler Changed;

        public string HelpText => _pluginHost.HelpText;
        public bool HasHelpText => _pluginHost.HasHelpText;

        public PluginParameterBoxViewModel(PluginHost pluginHost)
        {
            _pluginHost = pluginHost;
            _parameters = _pluginHost.Plugin.GetParametersSchema();
            _parameterViewModels = new List<PluginParameterViewModelBase>();
            IsEnabled = true;

            foreach (var parameter in _parameters.Values)
            {
                if (parameter is FlagPluginParameter flagParameter)
                {
                    _parameterViewModels.Add(new FlagPluginParameterViewModel(flagParameter, OnParameterChanged));
                }
                else if (parameter is TextPluginParameter textParameter)
                {
                    _parameterViewModels.Add(new TextPluginParameterViewModel(textParameter, OnParameterChanged));
                }
                else if (parameter is ListPluginParameter listParameter)
                {
                    _parameterViewModels.Add(new ListPluginParameterViewModel(listParameter, OnParameterChanged));
                }
                else if (parameter is NumericPluginParameter numericParameter)
                {
                    _parameterViewModels.Add(new NumericPluginParameterViewModel(numericParameter, OnParameterChanged));
                }
                else
                {
                    throw new NotImplementedException();
                }
            }
        }

        private void OnParameterChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
