using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BmNy.App.Wpf.Infrastructure;
using BmNy.App.Wpf.Localization;
using BmNy.Core.Abstractions;
using BmNy.Core.Models;

namespace BmNy.App.Wpf.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly ITranslatorService _translator;

    private TranslationDirection _direction = TranslationDirection.BokmalToNynorsk;
    private UiLanguageOption _selectedUiLanguage;
    private string _inputText = string.Empty;
    private string _outputText = string.Empty;
    private string _statusText;

    public MainViewModel(ITranslatorService translator)
    {
        _translator = translator;

        Texts = new LocalizedTextProvider();
        Texts.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == "Item[]")
            {
                OnPropertyChanged(nameof(CurrentDirectionLabel));
                RefreshStatusLanguage();
            }
        };

        UiLanguages = new ObservableCollection<UiLanguageOption>
        {
            new(UiLanguage.English, "English"),
            new(UiLanguage.Norwegian, "Norsk")
        };

        _selectedUiLanguage = UiLanguages[1];
        Texts.SetLanguage(_selectedUiLanguage.Language);

        _statusText = Texts["StatusReady"];

        TranslateCommand = new RelayCommand(_ => Translate());
        SwapDirectionCommand = new RelayCommand(_ => SwapDirection());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public LocalizedTextProvider Texts { get; }

    public ObservableCollection<UiLanguageOption> UiLanguages { get; }

    public RelayCommand TranslateCommand { get; }

    public RelayCommand SwapDirectionCommand { get; }

    public UiLanguageOption SelectedUiLanguage
    {
        get => _selectedUiLanguage;
        set
        {
            if (value is null || !SetProperty(ref _selectedUiLanguage, value))
            {
                return;
            }

            Texts.SetLanguage(value.Language);
        }
    }

    public string InputText
    {
        get => _inputText;
        set => SetProperty(ref _inputText, value);
    }

    public string OutputText
    {
        get => _outputText;
        private set => SetProperty(ref _outputText, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string CurrentDirectionLabel =>
        _direction == TranslationDirection.BokmalToNynorsk
            ? Texts["DirectionBmToNn"]
            : Texts["DirectionNnToBm"];

    private void SwapDirection()
    {
        _direction = _direction == TranslationDirection.BokmalToNynorsk
            ? TranslationDirection.NynorskToBokmal
            : TranslationDirection.BokmalToNynorsk;

        OnPropertyChanged(nameof(CurrentDirectionLabel));

        Translate();
    }

    private void Translate()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            OutputText = string.Empty;
            StatusText = Texts["StatusEmptyInput"];
            return;
        }

        var result = _translator.Translate(InputText, _direction);
        OutputText = result.TargetText;

        var statusParts = new List<string>();

        if (result.UnmappedWords.Count > 0)
        {
            var words = string.Join(", ", result.UnmappedWords.Take(8));
            if (result.UnmappedWords.Count > 8)
            {
                words += ", ...";
            }

            statusParts.Add(string.Format(Texts["StatusUnknownWordsFormat"], words));
        }

        if (result.HeuristicChanges.Count > 0)
        {
            var changes = string.Join(", ", result.HeuristicChanges.Take(4));
            if (result.HeuristicChanges.Count > 4)
            {
                changes += ", ...";
            }

            statusParts.Add(string.Format(Texts["StatusHeuristicsFormat"], changes));
        }

        StatusText = statusParts.Count == 0
            ? Texts["StatusNoUnknown"]
            : string.Join(" | ", statusParts);
    }

    private void RefreshStatusLanguage()
    {
        if (string.IsNullOrWhiteSpace(InputText))
        {
            StatusText = Texts["StatusReady"];
            return;
        }

        Translate();
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
