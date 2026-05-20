namespace InstalledAppsExplorerCLI.Models;

public class AppInfo
{
    public string Name { get; set; } = "";
    public string Version { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string InstallDate { get; set; } = "";
    public string InstallLocation { get; set; } = "";
    public string UninstallString { get; set; } = "";
    public string QuietUninstallString { get; set; } = "";
    public string DisplayIcon { get; set; } = "";
    public string EstimatedSize { get; set; } = "";
    public string RegistryKey { get; set; } = "";
    public string Architecture { get; set; } = "";
}