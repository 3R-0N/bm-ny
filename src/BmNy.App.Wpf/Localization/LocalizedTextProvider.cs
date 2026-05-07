using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BmNy.App.Wpf.Localization;

public sealed class LocalizedTextProvider : INotifyPropertyChanged
{
    private readonly IReadOnlyDictionary<UiLanguage, IReadOnlyDictionary<string, string>> _texts =
        new Dictionary<UiLanguage, IReadOnlyDictionary<string, string>>
        {
            {
                UiLanguage.English,
                new Dictionary<string, string>
                {
                    ["WindowTitle"] = "Modern Bokmal - Nynorsk Translator",
                    ["InterfaceLabel"] = "Interface language",
                    ["DirectionLabel"] = "Direction",
                    ["DirectionBmToNn"] = "Bokmal -> Nynorsk (modern norm)",
                    ["DirectionNnToBm"] = "Nynorsk -> Bokmal",
                    ["SwapDirectionButton"] = "Swap direction",
                    ["TranslateButton"] = "Translate",
                    ["SourceLabel"] = "Source text",
                    ["TargetLabel"] = "Translated text",
                    ["StatusReady"] = "Ready.",
                    ["StatusEmptyInput"] = "Type text to translate.",
                    ["StatusNoUnknown"] = "Translation complete. No unknown words.",
                    ["StatusUnknownWordsFormat"] = "Unknown words: {0}",
                    ["StatusHeuristicsFormat"] = "Heuristic rules used: {0}"
                }
            },
            {
                UiLanguage.Norwegian,
                new Dictionary<string, string>
                {
                    ["WindowTitle"] = "Moderne bokmal - nynorsk omsetjar",
                    ["InterfaceLabel"] = "Sprak i grensesnittet",
                    ["DirectionLabel"] = "Retning",
                    ["DirectionBmToNn"] = "Bokmal -> Nynorsk (moderne norm)",
                    ["DirectionNnToBm"] = "Nynorsk -> Bokmal",
                    ["SwapDirectionButton"] = "Byt retning",
                    ["TranslateButton"] = "Omset",
                    ["SourceLabel"] = "Kjeldetekst",
                    ["TargetLabel"] = "Omsett tekst",
                    ["StatusReady"] = "Klar.",
                    ["StatusEmptyInput"] = "Skriv tekst som skal omsetjast.",
                    ["StatusNoUnknown"] = "Omsetjing fullfort utan ukjende ord.",
                    ["StatusUnknownWordsFormat"] = "Ukjende ord: {0}",
                    ["StatusHeuristicsFormat"] = "Heuristiske reglar brukte: {0}"
                }
            }
        };

    public UiLanguage CurrentLanguage { get; private set; } = UiLanguage.English;

    public string this[string key]
    {
        get
        {
            if (_texts.TryGetValue(CurrentLanguage, out var languageTexts) &&
                languageTexts.TryGetValue(key, out var value))
            {
                return value;
            }

            return key;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void SetLanguage(UiLanguage language)
    {
        if (CurrentLanguage == language)
        {
            return;
        }

        CurrentLanguage = language;
        OnPropertyChanged(nameof(CurrentLanguage));
        OnPropertyChanged("Item[]");
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
