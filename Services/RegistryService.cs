using InstalledAppsExplorerCLI.Models;
using Microsoft.Win32;

namespace InstalledAppsExplorerCLI.Services;

public static class RegistryService
{
    private static readonly (string Path, string Arch)[] RegistryPaths =
    [
        (@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", "x64"),
        (@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall", "x86"),
    ];

    public static List<AppInfo> GetInstalledApps()
    {
        var apps = new List<AppInfo>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (path, arch) in RegistryPaths)
        {
            ScanHive(Registry.LocalMachine, path, arch, apps, seen);
            ScanHive(Registry.CurrentUser, path, arch, apps, seen);
        }

        return apps
            .Where(a => !string.IsNullOrWhiteSpace(a.Name))
            .OrderBy(a => a.Name)
            .ToList();
    }

    private static void ScanHive(
        RegistryKey hive,
        string path,
        string arch,
        List<AppInfo> apps,
        HashSet<string> seen)
    {
        try
        {
            using var key = hive.OpenSubKey(path, writable: false);
            if (key is null) return;

            foreach (var subKeyName in key.GetSubKeyNames())
            {
                try
                {
                    using var subKey = key.OpenSubKey(subKeyName, writable: false);
                    if (subKey is null) continue;

                    var name = GetValue(subKey, "DisplayName");
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    if (GetValue(subKey, "SystemComponent") == "1") continue;

                    var releaseType = GetValue(subKey, "ReleaseType");
                    if (releaseType is "Update" or "Hotfix") continue;

                    var uniqueKey = $"{name}|{arch}";
                    if (!seen.Add(uniqueKey)) continue;

                    var rawSize = subKey.GetValue("EstimatedSize");
                    var sizeKb = rawSize is int kb ? FormatSize(kb) : "";

                    apps.Add(new AppInfo
                    {
                        Name                 = name,
                        Version              = GetValue(subKey, "DisplayVersion"),
                        Publisher            = GetValue(subKey, "Publisher"),
                        InstallDate          = FormatDate(GetValue(subKey, "InstallDate")),
                        InstallLocation      = GetValue(subKey, "InstallLocation"),
                        UninstallString      = GetValue(subKey, "UninstallString"),
                        QuietUninstallString = GetValue(subKey, "QuietUninstallString"),
                        DisplayIcon          = GetValue(subKey, "DisplayIcon"),
                        EstimatedSize        = sizeKb,
                        RegistryKey          = $"{hive.Name}\\{path}\\{subKeyName}",
                        Architecture         = arch,
                    });
                }
                catch { }
            }
        }
        catch { }
    }

    private static string GetValue(RegistryKey key, string name)
        => key.GetValue(name)?.ToString()?.Trim() ?? "";

    private static string FormatSize(int kb)
    {
        if (kb <= 0) return "";
        if (kb < 1024) return $"{kb} KB";
        if (kb < 1024 * 1024) return $"{kb / 1024.0:F1} MB";
        return $"{kb / (1024.0 * 1024):F2} GB";
    }

    private static string FormatDate(string raw)
    {
        if (raw.Length == 8 && raw.All(char.IsDigit))
            return $"{raw[..4]}-{raw[4..6]}-{raw[6..8]}";
        return raw;
    }
}