using InstalledAppsExplorerCLI.Models;

namespace InstalledAppsExplorerCLI.Services;

public static class ExportService
{
    public static readonly string ExportDirectory =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "InstalledAppsExport");

    public static string ExportToText(List<AppInfo> apps)
    {
        Directory.CreateDirectory(ExportDirectory);
        var filePath = Path.Combine(ExportDirectory, $"InstalledApps_{Timestamp()}.txt");

        var lines = new List<string>
        {
            "=== INSTALLED APPLICATIONS REPORT ===",
            $"Generated : {DateTime.Now}",
            $"Total Apps: {apps.Count}",
            new string('=', 60),
            ""
        };

        foreach (var app in apps)
        {
            lines.Add($"Name                 : {app.Name}");
            lines.Add($"Version              : {app.Version}");
            lines.Add($"Publisher            : {app.Publisher}");
            lines.Add($"Install Date         : {app.InstallDate}");
            lines.Add($"Install Location     : {app.InstallLocation}");
            lines.Add($"Uninstall String     : {app.UninstallString}");
            lines.Add($"Quiet Uninstall Str  : {app.QuietUninstallString}");
            lines.Add($"Estimated Size       : {app.EstimatedSize}");
            lines.Add($"Architecture         : {app.Architecture}");
            lines.Add($"Registry Key         : {app.RegistryKey}");
            lines.Add(new string('-', 60));
        }

        File.WriteAllLines(filePath, lines);
        return filePath;
    }

    public static string ExportToHtml(List<AppInfo> apps)
    {
        Directory.CreateDirectory(ExportDirectory);
        var filePath = Path.Combine(ExportDirectory, $"InstalledApps_{Timestamp()}.html");

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang='en'><head>");
        sb.AppendLine("<meta charset='UTF-8'>");
        sb.AppendLine("<title>Installed Applications Report</title>");
        sb.AppendLine(@"<style>
            body { font-family: Segoe UI, sans-serif; background: #f5f5f5; color: #333; margin: 0; padding: 20px; }
            h1 { background: #0078d4; color: white; padding: 16px 24px; margin: -20px -20px 24px; }
            .meta { color: #666; margin-bottom: 20px; font-size: 14px; }
            table { width: 100%; border-collapse: collapse; background: white;
                    box-shadow: 0 1px 4px rgba(0,0,0,.1); border-radius: 6px; overflow: hidden; }
            th { background: #0078d4; color: white; padding: 10px 14px; text-align: left; font-size: 13px; }
            td { padding: 9px 14px; font-size: 13px; border-bottom: 1px solid #eee; word-break: break-word; max-width: 260px; }
            tr:hover td { background: #e8f4fd; }
            tr:last-child td { border-bottom: none; }
            .badge { display:inline-block; padding:2px 8px; border-radius:10px; font-size:11px; font-weight:600; }
            .x64 { background:#dff0d8; color:#3c763d; }
            .x86 { background:#fcf8e3; color:#8a6d3b; }
        </style></head><body>");
        sb.AppendLine("<h1>📦 Installed Applications Report</h1>");
        sb.AppendLine($"<div class='meta'>Generated: {DateTime.Now} &nbsp;|&nbsp; Total: {apps.Count} apps</div>");
        sb.AppendLine("<table><thead><tr>");
        sb.AppendLine("<th>#</th><th>Name</th><th>Version</th><th>Publisher</th><th>Install Date</th><th>Size</th><th>Arch</th><th>Uninstall String</th>");
        sb.AppendLine("</tr></thead><tbody>");

        int i = 1;
        foreach (var app in apps)
        {
            var arch = app.Architecture == "x64"
                ? "<span class='badge x64'>x64</span>"
                : "<span class='badge x86'>x86</span>";
            sb.AppendLine($"<tr><td>{i++}</td><td>{Escape(app.Name)}</td><td>{Escape(app.Version)}</td>" +
                          $"<td>{Escape(app.Publisher)}</td><td>{Escape(app.InstallDate)}</td>" +
                          $"<td>{Escape(app.EstimatedSize)}</td><td>{arch}</td>" +
                          $"<td>{Escape(app.UninstallString)}</td></tr>");
        }

        sb.AppendLine("</tbody></table></body></html>");
        File.WriteAllText(filePath, sb.ToString());
        return filePath;
    }

    private static string Timestamp() => DateTime.Now.ToString("yyyyMMdd_HHmmss");

    private static string Escape(string s) =>
        (s ?? "")
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
}