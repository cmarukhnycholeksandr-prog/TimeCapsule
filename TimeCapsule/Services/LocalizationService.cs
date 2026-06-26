using System.Linq;
using System.Windows;
using TimeCapsule.Models;

namespace TimeCapsule.Services;

public class LocalizationService
{
    private readonly SettingsService _settingsService;

    public AppLanguage Current { get; private set; }

    public LocalizationService(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public void Apply(AppLanguage language)
    {
        Current = language;
        SwapDictionary("Localization", GetLangUri(language));
    }

    public void ApplyFromSettings(AppSettings settings)
    {
        Current = settings.Language;
        SwapDictionary("Localization", GetLangUri(settings.Language));
    }

    private static void SwapDictionary(string tag, Uri uri)
    {
        var merged = Application.Current.Resources.MergedDictionaries;
        var old = merged.FirstOrDefault(d => d.Source?.OriginalString.Contains(tag) == true);
        if (old != null) merged.Remove(old);
        merged.Add(new ResourceDictionary { Source = uri });
    }

    private static Uri GetLangUri(AppLanguage lang) =>
        new(lang == AppLanguage.Ukrainian
            ? "Resources/Localization/uk-UA.xaml"
            : "Resources/Localization/en-US.xaml",
            UriKind.Relative);
}
