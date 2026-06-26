using System.IO;
using Newtonsoft.Json;
using TimeCapsule.Models;

namespace TimeCapsule.Services;

public class SettingsService
{
    private static readonly JsonSerializerSettings JsonOpts = new() { Formatting = Formatting.Indented };
    private readonly string _path;

    public SettingsService()
    {
        var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppConstants.DataFolderName);
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, AppConstants.SettingsFileName);
    }

    public AppSettings Load()
    {
        if (!File.Exists(_path)) return new AppSettings();
        try
        {
            var json = File.ReadAllText(_path);
            return JsonConvert.DeserializeObject<AppSettings>(json, JsonOpts) ?? new AppSettings();
        }
        catch { return new AppSettings(); }
    }

    public void Save(AppSettings settings)
    {
        try { File.WriteAllText(_path, JsonConvert.SerializeObject(settings, JsonOpts)); }
        catch { /* settings are non-critical, swallow */ }
    }
}
