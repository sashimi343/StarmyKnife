using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using StarmyKnife.Contracts.Services;
using StarmyKnife.Core.Contracts.Services;
using StarmyKnife.Core.Models;
using StarmyKnife.PluginInterfaces;
using StarmyKnife.Events;
using StarmyKnife.Helpers;
using StarmyKnife.Models;
using StarmyKnife.UserControls.ViewModels;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Media;

namespace StarmyKnife.ViewModels;

public class GeneratorViewModel : SinglePluginPageViewModelBase<IGenerator>
{
    private readonly UserSettings _userSettings;
    private readonly IMessageService _messageService;
    private int _numberOfGeneration;
    private string _output;

    public GeneratorViewModel(IPluginLoaderService pluginLoader, IEventAggregator eventAggregator, UserSettings userSettings, IMessageService messageService) : base(pluginLoader, eventAggregator)
    {
        GenerateCommand = new DelegateCommand(Generate, () => !HasErrors);
        NumberOfGeneration = 1;
        _userSettings = userSettings;
        _messageService = messageService;

        EventAggregator.GetEvent<UserSettingsChangedEvent>().Subscribe(OnUserSettingsChanged);
    }

    public FontFamily IOFontFamily => _userSettings.IOFontFamily;
    public int IOFontSize => _userSettings.IOFontSize;

    public int NumberOfGeneration
    {
        get
        {
            return _numberOfGeneration;
        }
        set
        {
            if (value < 1)
            {
                Errors.SetErrorsIfChanged(nameof(NumberOfGeneration), Properties.Resources.Common_MustBeGreaterThanOrEqualsTo, Properties.Resources.Generator_NumberOfGeneration, 1);
            }
            else
            {
                Errors.ClearErrors(nameof(NumberOfGeneration));
            }

            // Keep an invalid value too, so that the text box shows what was typed next to the error
            SetProperty(ref _numberOfGeneration, value);
            GenerateCommand.RaiseCanExecuteChanged();
        }
    }

    public string Output
    {
        get { return _output; }
        set { SetProperty(ref _output, value); }
    }

    public bool ClickOutputToCopy => _userSettings.ClickOutputToCopy;

    public DelegateCommand GenerateCommand { get; }

    private void Generate()
    {
        var sb = new StringBuilder();
        var plugin = (IGenerator)SelectedPlugin.Plugin;
        var parameters = PluginBox.Parameters;

        try
        {
            for (int i = 0; i < NumberOfGeneration; i++)
            {
                var result = plugin.Generate(parameters);
                sb.AppendLine(result);
            }

            Output = sb.ToString();
        }
        catch (Exception ex)
        {
            Output = "";
            _messageService.Show(string.Format(Properties.Resources.Generator_ErrorWhileGeneratingString, ex.Message));
        }

    }

    private void OnUserSettingsChanged(string propertyName)
    {
        switch (propertyName)
        {
            case nameof(_userSettings.IOFontFamily):
                RaisePropertyChanged(nameof(IOFontFamily));
                break;
            case nameof(_userSettings.IOFontSize):
                RaisePropertyChanged(nameof(IOFontSize));
                break;
            case nameof(_userSettings.ClickOutputToCopy):
                RaisePropertyChanged(nameof(ClickOutputToCopy));
                break;
            default:
                break;
        }
    }
}
