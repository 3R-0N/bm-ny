using BmNy.App.Wpf.Localization;

namespace BmNy.App.Wpf.ViewModels;

public sealed class UiLanguageOption
{
    public UiLanguageOption(UiLanguage language, string displayName)
    {
        Language = language;
        DisplayName = displayName;
    }

    public UiLanguage Language { get; }

    public string DisplayName { get; }
}
