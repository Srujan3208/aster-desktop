using System.Diagnostics;
using System.IO;
using System.Net.Http;
using Microsoft.Win32;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Aster.Desktop.Services;

public sealed class AvailableUpdate
{
    public Version Version { get; set; } = new Version(0, 0);
    public string InstallerPath { get; set; } = string.Empty;
    public string TagName { get; set; } = string.Empty;
}

public sealed class UpdateService
{
    private const string ReleasesApi = "https://api.github.com/repos/Srujan3208/aster-desktop/releases?per_page=30";
    private const long MaximumInstallerBytes = 100L * 1024 * 1024;
    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AsterDesktop-Updater/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    public bool IsInstalled
    {
        get
        {
            try
            {
                var applicationPath = Path.GetFullPath(Assembly.GetEntryAssembly()?.Location ?? string.Empty);
                const string uninstallSubKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{A4D1B0B8-8A0E-4E56-9A62-6D98E4A1F2C7}_is1";
                foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                {
                    try
                    {
                        using (var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                        using (var uninstall = machine.OpenSubKey(uninstallSubKey))
                        {
                            var installLocation = uninstall?.GetValue("InstallLocation") as string;
                            if (string.IsNullOrWhiteSpace(installLocation)) continue;
                            var installRoot = Path.GetFullPath(installLocation).TrimEnd(Path.DirectorySeparatorChar)
                                              + Path.DirectorySeparatorChar;
                            if (applicationPath.StartsWith(installRoot, StringComparison.OrdinalIgnoreCase))
                                return true;
                        }
                    }
                    catch (PlatformNotSupportedException) { }
                    catch (ArgumentException) { }
                }
            }
            catch { }
            return false;
        }
    }

    public Version CurrentVersion =>
        Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0, 0);

    public async Task<AvailableUpdate?> CheckAndDownloadAsync(CancellationToken cancellationToken = default)
    {
        if (!IsInstalled) return null;

        using var response = await Client.GetAsync(ReleasesApi, HttpCompletionOption.ResponseContentRead, cancellationToken)
            .ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        using var document = JsonDocument.Parse(json);
        JsonElement? selectedRelease = null;
        Version? selectedVersion = null;

        foreach (var release in document.RootElement.EnumerateArray())
        {
            if (release.TryGetProperty("draft", out var draft) && draft.GetBoolean()) continue;
            if (!release.TryGetProperty("prerelease", out var prerelease) || !prerelease.GetBoolean()) continue;
            if (!release.TryGetProperty("tag_name", out var tagElement)) continue;

            var tag = tagElement.GetString();
            if (!TryParseReleaseVersion(tag, out var candidate)) continue;
            if (candidate <= CurrentVersion) continue;
            if (selectedVersion is null || candidate > selectedVersion)
            {
                selectedVersion = candidate;
                selectedRelease = release;
            }
        }

        if (selectedRelease is null || selectedVersion is null) return null;

        var assets = selectedRelease.Value.GetProperty("assets");
        string? installerUrl = null;
        string? checksumUrl = null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString();
            var url = asset.GetProperty("browser_download_url").GetString();
            if (string.Equals(name, "Aster-Setup.exe", StringComparison.Ordinal)) installerUrl = url;
            if (string.Equals(name, "Aster-Setup.exe.sha256", StringComparison.Ordinal)) checksumUrl = url;
        }

        ValidateReleaseAssetUrl(installerUrl);
        ValidateReleaseAssetUrl(checksumUrl);

        using var checksumResponse = await Client.GetAsync(checksumUrl!, cancellationToken).ConfigureAwait(false);
        checksumResponse.EnsureSuccessStatusCode();
        var checksumText = await checksumResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
        var expectedHash = ParseSha256(checksumText);

        using var installerResponse = await Client.GetAsync(installerUrl!, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        installerResponse.EnsureSuccessStatusCode();
        if (installerResponse.Content.Headers.ContentLength is long contentLength &&
            (contentLength <= 0 || contentLength > MaximumInstallerBytes))
            throw new InvalidDataException("The update installer has an invalid file size.");

        var updateDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AsterDesktop", "updates");
        Directory.CreateDirectory(updateDirectory);
        var installerPath = Path.Combine(updateDirectory, "Aster-Setup-" + selectedVersion + ".exe");
        var temporaryPath = installerPath + ".download";
        if (File.Exists(installerPath))
        {
            using (var existing = File.OpenRead(installerPath))
            using (var sha256 = SHA256.Create())
            {
                var existingHash = BitConverter.ToString(sha256.ComputeHash(existing)).Replace("-", string.Empty).ToLowerInvariant();
                if (FixedTimeEquals(expectedHash, existingHash))
                {
                    return new AvailableUpdate
                    {
                        Version = selectedVersion,
                        InstallerPath = installerPath,
                        TagName = selectedRelease.Value.GetProperty("tag_name").GetString() ?? string.Empty
                    };
                }
            }
            File.Delete(installerPath);
        }

        try
        {
            string actualHash;
            long totalBytes = 0;
            using (var input = await installerResponse.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var output = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var sha256 = SHA256.Create())
            {
                var buffer = new byte[64 * 1024];
                int bytesRead;
                while ((bytesRead = await input.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    totalBytes += bytesRead;
                    if (totalBytes > MaximumInstallerBytes)
                        throw new InvalidDataException("The update installer exceeds the maximum permitted size.");
                    sha256.TransformBlock(buffer, 0, bytesRead, buffer, 0);
                    await output.WriteAsync(buffer, 0, bytesRead, cancellationToken).ConfigureAwait(false);
                }
                if (totalBytes == 0)
                    throw new InvalidDataException("The update installer is empty.");
                sha256.TransformFinalBlock(new byte[0], 0, 0);
                actualHash = BitConverter.ToString(sha256.Hash!).Replace("-", string.Empty).ToLowerInvariant();
                await output.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            if (!FixedTimeEquals(expectedHash, actualHash))
                throw new CryptographicException("The downloaded update failed SHA-256 integrity verification.");

            if (File.Exists(installerPath)) File.Delete(installerPath);
            File.Move(temporaryPath, installerPath);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }

        return new AvailableUpdate
        {
            Version = selectedVersion,
            InstallerPath = installerPath,
            TagName = selectedRelease.Value.GetProperty("tag_name").GetString() ?? string.Empty
        };
    }

    public static bool TryParseReleaseVersion(string? tagName, out Version version)
    {
        version = new Version(0, 0);
        if (string.IsNullOrWhiteSpace(tagName)) return false;
        var normalized = tagName!.Trim();
        if (normalized.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            normalized = normalized.Substring(1);
        if (!Version.TryParse(normalized, out var parsed) || parsed is null) return false;
        version = parsed;
        return true;
    }

    public static bool IsNewerVersion(string? current, string? candidate)
    {
        return Version.TryParse(current, out var currentVersion) &&
               TryParseReleaseVersion(candidate, out var candidateVersion) &&
               candidateVersion > currentVersion;
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        if (left.Length != right.Length) return false;
        var difference = 0;
        for (var index = 0; index < left.Length; index++)
            difference |= left[index] ^ right[index];
        return difference == 0;
    }

    public static string ParseSha256(string checksumText)
    {
        if (string.IsNullOrWhiteSpace(checksumText))
            throw new InvalidDataException("The update checksum file is empty.");
        var match = Regex.Match(checksumText, @"(?i)\b[0-9a-f]{64}\b");
        if (!match.Success)
            throw new InvalidDataException("The update checksum file does not contain a valid SHA-256 hash.");
        return match.Value.ToLowerInvariant();
    }

    private static void ValidateReleaseAssetUrl(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The release contains an unexpected installer asset URL.");
    }

    public Process StartInstaller(AvailableUpdate update)
    {
        if (!File.Exists(update.InstallerPath))
            throw new FileNotFoundException("The verified update installer is no longer available.", update.InstallerPath);

        var startInfo = new ProcessStartInfo
        {
            FileName = update.InstallerPath,
            Arguments = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /RESTARTAPPLICATIONS /ASTERUPDATE=1",
            WorkingDirectory = Path.GetDirectoryName(update.InstallerPath)!,
            UseShellExecute = true,
            Verb = "runas"
        };
        return Process.Start(startInfo)
            ?? throw new InvalidOperationException("Windows could not start the update installer.");
    }
}
