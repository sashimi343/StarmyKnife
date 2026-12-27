using MaterialDesignThemes.Wpf;

using Prism.Commands;
using Prism.Mvvm;

using StarmyKnife.Contracts.Services;
using StarmyKnife.Core.Contracts.Models;
using StarmyKnife.Core.Models;
using StarmyKnife.Events;
using StarmyKnife.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace StarmyKnife.ViewModels;

public class XPathFinderViewModel : BindableBase
{
    private const int PopupDisplaySeconds = 2;

    private readonly UserSettings _userSettings;
    private readonly IEventAggregator _eventAggregator;
    private readonly IMessageService _messageService;
    private PathType _selectedPathType;
    private string _inputXml;
    private string _selectedXPath;
    private ObservableCollection<string> _xPaths;
    private ObservableCollection<string> _searchResults;

    private readonly XPathSearchTextHistories _xPathSearchTextHistories;
    private readonly JsonPathSearchTextHistories _jsonPathSearchTextHistories;

    public XPathFinderViewModel(UserSettings userSettings, IEventAggregator eventAggregator, IMessageService messageService)
    {
        _userSettings = userSettings;
        _eventAggregator = eventAggregator;
        _messageService = messageService;
        _xPathSearchTextHistories = new XPathSearchTextHistories(userSettings);
        _jsonPathSearchTextHistories = new JsonPathSearchTextHistories(userSettings);

        XPaths = new ObservableCollection<string>();
        SelectedPathType = PathType.XPath;
        InputXml = string.Empty;
        SearchResults = new ObservableCollection<string>();

        SearchCommand = new DelegateCommand(Search);

        _eventAggregator.GetEvent<UserSettingsChangedEvent>().Subscribe(OnUserSettingsChanged);
    }

    public FontFamily IOFontFamily => _userSettings.IOFontFamily;
    public int IOFontSize => _userSettings.IOFontSize;

    public PathType SelectedPathType
    {
        get => _selectedPathType;
        set
        {
            SetProperty(ref _selectedPathType, value);
            RaisePropertyChanged(nameof(InputTypeName));
            ReloadSearchHistories();
        }
    }

    public string InputTypeName => SelectedPathType switch
    {
        PathType.XPath => "XML",
        PathType.JSONPath => "JSON",
        _ => throw new NotImplementedException(),
    };

    public string InputXml
    {
        get => _inputXml;
        set => SetProperty(ref _inputXml, value);
    }

    public string SelectedXPath
    {
        get => _selectedXPath;
        set => SetProperty(ref _selectedXPath, value);
    }

    public ObservableCollection<string> XPaths
    {
        get => _xPaths;
        set => SetProperty(ref _xPaths, value);
    }

    public ObservableCollection<string> SearchResults
    {
        get => _searchResults;
        set => SetProperty(ref _searchResults, value);
    }

    public DelegateCommand SearchCommand { get; }
    public DelegateCommand CopyToClipboardCommand { get; }

    private void Search()
    {
        var searcher = GetPathSearcher();
        if (!searcher.TryLoadInput(InputXml, out var error))
        {
            _messageService.Show(error, "Error", MessageBoxImage.Warning);
            SearchResults.Clear();
            return;
        }

        try
        {
            var results = searcher.FindAllNodes(SelectedXPath);

            SearchResults.Clear();
            foreach (var result in results)
            {
                SearchResults.Add(result);
            }
            SaveSearchHistory();

            // Reloading clears the text of the combo box if it was selected from the histories
            var expression = SelectedXPath;
            ReloadSearchHistories();
            SelectedXPath = expression;
        }
        catch (Exception ex)
        {
            _messageService.Show("Error while searching data: " + ex.Message, "Error", MessageBoxImage.Warning);
            SearchResults.Clear();
        }
    }

    private IPathSearcher GetPathSearcher()
    {
        return SelectedPathType switch
        {
            PathType.XPath => new XPathSearcher(),
            PathType.JSONPath => new JSONPathSearcher(),
            _ => throw new NotImplementedException(),
        };
    }

    private void SaveSearchHistory()
    {
        GetHistoryInstance().Push(SelectedXPath);
    }

    private void ReloadSearchHistories()
    {
        XPaths.Clear();
        XPaths.AddRange(GetHistoryInstance().GetAll());
    }

    private HistoriesBase GetHistoryInstance()
    {
        return SelectedPathType switch
        {
            PathType.XPath => _xPathSearchTextHistories,
            PathType.JSONPath => _jsonPathSearchTextHistories,
            _ => throw new NotImplementedException(),
        };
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
        }
    }
}
