using InstalledAppsExplorerCLI.Models;
using InstalledAppsExplorerCLI.Services;

// ── Boot ──────────────────────────────────────────────────────
DisplayService.ShowBanner();
DisplayService.ShowInfo("Scanning registry, please wait…");

var apps = await Task.Run(RegistryService.GetInstalledApps);
var filtered = new List<AppInfo>(apps);

DisplayService.ShowSuccess($"Found {apps.Count} installed applications.");
DisplayService.Pause();

// ── Main loop ────────────────────────────────────────────────
while (true)
{
    DisplayService.ShowBanner();
    DisplayService.ShowInfo($"Apps loaded: {apps.Count}  |  Showing: {filtered.Count}");
    DisplayService.ShowMenu();

    var choice = Console.ReadLine()?.Trim().ToUpperInvariant();
    Console.WriteLine();

    switch (choice)
    {
        // ── [1] List all ──────────────────────────────────────
        case "1":
            filtered = new List<AppInfo>(apps);
            DisplayService.ShowBanner();
            DisplayService.ShowTable(filtered);
            DisplayService.Pause();
            break;

        // ── [2] Search ────────────────────────────────────────
        case "2":
            DisplayService.ShowBanner();
            Write("  Enter search term: ", ConsoleColor.Yellow);

            var query = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(query))
            {
                DisplayService.ShowError("No search term entered.");
                DisplayService.Pause();
                break;
            }

            filtered = apps
                .Where(a =>
                    a.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    a.Publisher.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    a.Version.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DisplayService.ShowBanner();
            DisplayService.ShowInfo($"Results for \"{query}\":");
            DisplayService.ShowTable(filtered);
            DisplayService.Pause();
            break;

        // ── [3] Detail ────────────────────────────────────────
        case "3":
            DisplayService.ShowBanner();
            DisplayService.ShowTable(filtered);

            Write("  Enter app number: ", ConsoleColor.Yellow);
            var input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out int idx) && idx >= 1 && idx <= filtered.Count)
            {
                DisplayService.ShowBanner();
                DisplayService.ShowDetail(filtered[idx - 1]);
            }
            else
            {
                DisplayService.ShowError("Invalid number.");
            }
            DisplayService.Pause();
            break;

        // ── [4] Export HTML ───────────────────────────────────
        case "4":
            try
            {
                var htmlPath = ExportService.ExportToHtml(filtered);
                DisplayService.ShowSuccess($"HTML exported → {htmlPath}");
                Write("  Open in browser? [Y/N]: ", ConsoleColor.Yellow);
                if (Console.ReadLine()?.Trim().ToUpper() == "Y")
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(htmlPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                DisplayService.ShowError($"Export failed: {ex.Message}");
            }
            DisplayService.Pause();
            break;

        // ── [5] Export TXT ────────────────────────────────────
        case "5":
            try
            {
                var txtPath = ExportService.ExportToText(filtered);
                DisplayService.ShowSuccess($"TXT exported → {txtPath}");
                Write("  Open in Notepad? [Y/N]: ", ConsoleColor.Yellow);
                if (Console.ReadLine()?.Trim().ToUpper() == "Y")
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(txtPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                DisplayService.ShowError($"Export failed: {ex.Message}");
            }
            DisplayService.Pause();
            break;

        // ── [6] Refresh ───────────────────────────────────────
        case "6":
            DisplayService.ShowBanner();
            DisplayService.ShowInfo("Refreshing app list…");
            apps = await Task.Run(RegistryService.GetInstalledApps);
            filtered = new List<AppInfo>(apps);
            DisplayService.ShowSuccess($"Refreshed — {apps.Count} apps found.");
            DisplayService.Pause();
            break;

        // ── [Q] Quit ──────────────────────────────────────────
        case "Q":
            DisplayService.ShowBanner();
            DisplayService.ShowInfo("Goodbye!");
            return;

        default:
            DisplayService.ShowError("Invalid option, please try again.");
            DisplayService.Pause();
            break;
    }
}

// ── Local helper (top-level statements scope) ─────────────────
void Write(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.Write(text);
    Console.ResetColor();
}