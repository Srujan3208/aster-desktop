using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Aster.Desktop.Services;

public sealed class AppSettings
{
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
    public string Model { get; set; } = "";
    public string EncryptedApiKey { get; set; } = "";
}

public sealed class SettingsService
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AsterDesktop", "settings.json");

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_path)) return new AppSettings();
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_path)) ?? new AppSettings();
        }
        catch { return new AppSettings(); }
    }

    public void Save(string baseUrl, string model, string apiKey)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var settings = Load();
        settings.BaseUrl = baseUrl.Trim().TrimEnd('/');
        settings.Model = model.Trim();
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(apiKey), null, DataProtectionScope.CurrentUser);
            settings.EncryptedApiKey = Convert.ToBase64String(encrypted);
        }
        File.WriteAllText(_path, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }

    public string GetApiKey()
    {
        var value = Load().EncryptedApiKey;
        if (string.IsNullOrWhiteSpace(value)) return "";
        try
        {
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(
                Convert.FromBase64String(value), null, DataProtectionScope.CurrentUser));
        }
        catch (CryptographicException) { return ""; }
    }
}
