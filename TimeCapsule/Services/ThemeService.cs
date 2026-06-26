using System.Linq;
using System.Windows;
using TimeCapsule.Models;

namespace TimeCapsule.Services;

public class ThemeService
{
    private readonly SettingsService _settingsService;
    private readonly LocalizationService _localizationService;

    public AppTheme Current { get; private set; }

    public ThemeService(SettingsService settingsService, LocalizationService localizationService)
    {
        _settingsService = settingsService;
        _localizationService = localizationService;
    }

    public void Apply(AppTheme theme)
    {
        Current = theme;
        SwapDictionary("Theme", GetThemeUri(theme));
        PersistSettings();
    }

    public void ApplyFromSettings(AppSettings settings)
    {
        Current = settings.Theme;
        SwapDictionary("Theme", GetThemeUri(settings.Theme));
    }

    private static void SwapDictionary(string tag, Uri uri)
    {
        var merged = Application.Current.Resources.MergedDictionaries;
        var old = merged.FirstOrDefault(d => d.Source?.OriginalString.Contains(tag) == true);
        if (old != null) merged.Remove(old);
        merged.Add(new ResourceDictionary { Source = uri });
    }

    private void PersistSettings()
    {
        _settingsService.Save(new AppSettings { Theme = Current, Language = _localizationService.Current });
    }

    private static Uri GetThemeUri(AppTheme theme) =>
        new(theme == AppTheme.Dark
            ? "Resources/Themes/DarkTheme.xaml"
            : "Resources/Themes/LightTheme.xaml",
            UriKind.Relative);
}
