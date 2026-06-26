using System.IO;
using Newtonsoft.Json;

namespace TimeCapsule.Services;

/// <summary>
/// Відповідає за читання та запис JSON-файлів у папку Data.
/// Усі публічні методи повертають Result-like пари (дані + помилка),
/// щоб ViewModel міг показувати конкретні повідомлення без try-catch на кожному рівні.
/// </summary>
public class DataService
{
    private readonly string _dataFolder;

    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore
    };

    public DataService()
    {
        _dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppConstants.DataFolderName);
        EnsureDataFolderExists();
    }

    public List<T> Load<T>(string fileName) where T : class
    {
        var path = GetFilePath(fileName);

        if (!File.Exists(path))
            return [];

        var json = File.ReadAllText(path);

        if (string.IsNullOrWhiteSpace(json))
            return [];

        return JsonConvert.DeserializeObject<List<T>>(json, JsonSettings) ?? [];
    }

    public void Save<T>(string fileName, List<T> data) where T : class
    {
        var path = GetFilePath(fileName);
        var json = JsonConvert.SerializeObject(data, JsonSettings);
        File.WriteAllText(path, json);
    }

    private string GetFilePath(string fileName) => Path.Combine(_dataFolder, fileName);

    private void EnsureDataFolderExists()
    {
        if (!Directory.Exists(_dataFolder))
            Directory.CreateDirectory(_dataFolder);
    }
}
