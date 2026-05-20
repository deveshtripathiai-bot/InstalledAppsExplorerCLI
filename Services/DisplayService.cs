using InstalledAppsExplorerCLI.Models;

namespace InstalledAppsExplorerCLI.Services;

public static class DisplayService
{
    // ── Colour helpers ────────────────────────────────────────
    private static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    private static void WriteLine(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    // ── Header banner ─────────────────────────────────────────
    public static void ShowBanner()
    {
        Console.Clear();
        int w = Math.Min(Console.WindowWidth, 70);
        WriteLine(new string('═', w), ConsoleColor.DarkCyan);
        WriteLine("  📦  Installed Apps Explorer  —  CLI Edition", ConsoleColor.Cyan);
        WriteLine(new string('═', w), ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    // ── App table ─────────────────────────────────────────────
    public static void ShowTable(List<AppInfo> apps)
    {
        if (apps.Count == 0)
        {
            WriteLine("  No apps found.", ConsoleColor.Yellow);
            return;
        }

        // Column widths
        int nameW = Math.Min(apps.Max(a => a.Name.Length) + 2, 40);
        int verW  = Math.Min(apps.Max(a => a.Version.Length) + 2, 16);
        int pubW  = Math.Min(apps.Max(a => a.Publisher.Length) + 2, 30);

        // Header
        Console.WriteLine();
        Write($"  {"#",-5}", ConsoleColor.DarkGray);
        Write(Pad("Name", nameW), ConsoleColor.White);
        Write(Pad("Version", verW), ConsoleColor.White);
        Write(Pad("Publisher", pubW), ConsoleColor.White);
        Write(Pad("Date", 12), ConsoleColor.White);
        Write(Pad("Size", 10), ConsoleColor.White);
        WriteLine(Pad("Arch", 6), ConsoleColor.White);

        WriteLine("  " + new string('─', nameW + verW + pubW + 33), ConsoleColor.DarkGray);

        // Rows
        for (int i = 0; i < apps.Count; i++)
        {
            var app = apps[i];
            bool alt = i % 2 == 0;
            var rowColor = alt ? ConsoleColor.Gray : ConsoleColor.DarkGray;

            Write($"  {i + 1,-5}", ConsoleColor.DarkGray);
            Write(Pad(Truncate(app.Name, nameW - 1), nameW), ConsoleColor.Cyan);
            Write(Pad(Truncate(app.Version, verW - 1), verW), rowColor);
            Write(Pad(Truncate(app.Publisher, pubW - 1), pubW), rowColor);
            Write(Pad(app.InstallDate, 12), rowColor);
            Write(Pad(app.EstimatedSize, 10), rowColor);

            var archColor = app.Architecture == "x64"
                ? ConsoleColor.Green : ConsoleColor.Yellow;
            WriteLine(Pad(app.Architecture, 6), archColor);
        }

        Console.WriteLine();
        WriteLine($"  Total: {apps.Count} application(s)", ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    // ── Detail view ───────────────────────────────────────────
    public static void ShowDetail(AppInfo app)
    {
        Console.WriteLine();
        int w = Math.Min(Console.WindowWidth, 70);
        WriteLine(new string('─', w), ConsoleColor.DarkCyan);
        WriteLine($"  {app.Name}", ConsoleColor.Cyan);
        WriteLine(new string('─', w), ConsoleColor.DarkCyan);

        var fields = new (string Label, string Value)[]
        {
            ("Name",                   app.Name),
            ("Version",                app.Version),
            ("Publisher",              app.Publisher),
            ("Install Date",           app.InstallDate),
            ("Install Location",       app.InstallLocation),
            ("Estimated Size",         app.EstimatedSize),
            ("Architecture",           app.Architecture),
            ("Uninstall String",       app.UninstallString),
            ("Quiet Uninstall String", app.QuietUninstallString),
            ("Display Icon",           app.DisplayIcon),
            ("Registry Key",           app.RegistryKey),
        };

        foreach (var (label, value) in fields)
        {
            Write($"  {label,-25}: ", ConsoleColor.DarkGray);
            WriteLine(string.IsNullOrWhiteSpace(value) ? "—" : value,
                string.IsNullOrWhiteSpace(value) ? ConsoleColor.DarkGray : ConsoleColor.White);
        }

        Console.WriteLine();
    }

    // ── Menu ──────────────────────────────────────────────────
    public static void ShowMenu()
    {
        WriteLine("  ┌─────────────────────────────────────────┐", ConsoleColor.DarkCyan);
        WriteLine("  │              MAIN MENU                  │", ConsoleColor.DarkCyan);
        WriteLine("  ├─────────────────────────────────────────┤", ConsoleColor.DarkCyan);
        WriteLine("  │  [1]  List all apps                     │", ConsoleColor.White);
        WriteLine("  │  [2]  Search apps                       │", ConsoleColor.White);
        WriteLine("  │  [3]  View app details                  │", ConsoleColor.White);
        WriteLine("  │  [4]  Export to HTML                    │", ConsoleColor.White);
        WriteLine("  │  [5]  Export to TXT                     │", ConsoleColor.White);
        WriteLine("  │  [6]  Refresh app list                  │", ConsoleColor.White);
        WriteLine("  │  [Q]  Quit                              │", ConsoleColor.White);
        WriteLine("  └─────────────────────────────────────────┘", ConsoleColor.DarkCyan);
        Console.WriteLine();
        Write("  Your choice: ", ConsoleColor.Yellow);
    }

    public static void ShowSuccess(string msg) =>
        WriteLine($"  ✔  {msg}", ConsoleColor.Green);

    public static void ShowError(string msg) =>
        WriteLine($"  ✖  {msg}", ConsoleColor.Red);

    public static void ShowInfo(string msg) =>
        WriteLine($"  ℹ  {msg}", ConsoleColor.DarkCyan);

    public static void Pause()
    {
        Console.WriteLine();
        Write("  Press any key to continue…", ConsoleColor.DarkGray);
        Console.ReadKey(intercept: true);
        Console.WriteLine();
    }

    // ── Helpers ───────────────────────────────────────────────
    private static string Pad(string s, int width) =>
        (s ?? "").PadRight(width)[..Math.Min((s ?? "").PadRight(width).Length, width)];

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s[..(max - 1)] + "…";
}