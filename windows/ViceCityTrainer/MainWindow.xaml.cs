using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ViceCityTrainer;

public partial class MainWindow : Window
{
    private readonly string _settingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ViceCityTrainer", "settings.json");
    private AppSettings _settings = new();
    private string _page = "Dashboard";

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
        ShowPage(_settings.StartPage);
    }

    private void LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsPath))
                _settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_settingsPath)) ?? new();
        }
        catch (Exception ex) { StatusText.Text = "Could not read settings: " + ex.Message; }
    }

    private void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true }));
            StatusText.Text = _settings.ShowSaveTimestamp ? "Saved locally • " + DateTime.Now.ToString("HH:mm:ss") : "Saved locally";
        }
        catch (Exception ex) { StatusText.Text = "Save failed: " + ex.Message; }
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button b && b.Tag is string page) ShowPage(page);
    }

    private void ShowPage(string page)
    {
        _page = page;
        PageTitle.Text = page;
        ContentHost.Children.Clear();
        switch (page)
        {
            case "Dashboard": BuildDashboard(); break;
            case "Player": BuildPlayer(); break;
            case "Vehicles": BuildVehicles(); break;
            case "Loadout": BuildLoadout(); break;
            case "World": BuildWorld(); break;
            case "Teleport": BuildTeleport(); break;
            case "Settings": BuildSettings(); break;
            case "Console": BuildConsoleSetup(); break;
            case "PC": BuildPcSetup(); break;
        }
    }

    private Border Panel(string title, string subtitle)
    {
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = title.ToUpperInvariant(), Foreground = Brush("#58DED8"), FontWeight = FontWeights.Bold, FontSize = 11, Margin = new Thickness(0,0,0,5) });
        stack.Children.Add(new TextBlock { Text = subtitle, Foreground = Brush("#8FA4BA"), FontSize = 11, Margin = new Thickness(0,0,0,12) });
        var border = new Border { Background = Brush("#111D2B"), BorderBrush = Brush("#26394E"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(18), Margin = new Thickness(0,0,0,12), Child = stack };
        return border;
    }

    private static SolidColorBrush Brush(string hex) => new((Color)ColorConverter.ConvertFromString(hex));
    private static TextBlock Text(string value, double size = 13) => new() { Text = value, FontSize = size, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,4,0,8) };
    private static Button Action(string label, RoutedEventHandler click) { var b = new Button { Content = label, HorizontalAlignment = HorizontalAlignment.Left, MinWidth = 110 }; b.Click += click; return b; }
    private static TextBox Input(string value, string hint = "") => new() { Text = value, MinWidth = 230, Padding = new Thickness(8), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), BorderBrush = Brush("#30465E"), ToolTip = hint, Margin = new Thickness(0,4,8,8) };

    private void BuildDashboard()
    {
        var p = Panel("Welcome back", "Your desktop companion is running in offline mode.");
        var s = (StackPanel)p.Child;
        s.Children.Add(Text("Player profile: " + _settings.PlayerName, 18));
        s.Children.Add(Text("Selected vehicle preset: " + _settings.VehiclePreset));
        s.Children.Add(Text("Loadout: " + _settings.Weapon + " • " + _settings.Ammo + " demo rounds"));
        s.Children.Add(Text("World preset: " + _settings.Weather + " • " + _settings.Hour.ToString("00") + ":00"));
        s.Children.Add(Text("Saved bookmarks: " + _settings.Bookmarks.Count));
        s.Children.Add(Text("Use the navigation on the left to edit and save your local presets. These settings do not control the game.", 12));
        ContentHost.Children.Add(p);
        var q = Panel("Quick actions", "Local utility actions");
        var qs = (StackPanel)q.Child;
        qs.Children.Add(Action("Save all settings", (_,_) => { SaveSettings(); StatusText.Text = "All local settings saved."; }));
        qs.Children.Add(Action("Open settings folder", (_,_) => { Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!); System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", Path.GetDirectoryName(_settingsPath)!) { UseShellExecute = true }); }));
        ContentHost.Children.Add(q);
    }

    private void BuildPlayer()
    {
        var p = Panel("Player profile", "Store a local profile and UI preferences.");
        var s = (StackPanel)p.Child;
        var name = Input(_settings.PlayerName, "Profile display name");
        s.Children.Add(Text("Profile name")); s.Children.Add(name);
        var notes = Input(_settings.PlayerNote, "Optional notes");
        s.Children.Add(Text("Profile notes")); s.Children.Add(notes);
        s.Children.Add(Action("Save player profile", (_,_) => { _settings.PlayerName = name.Text.Trim(); _settings.PlayerNote = notes.Text.Trim(); SaveSettings(); ShowPage("Player"); }));
        ContentHost.Children.Add(p);
        var info = Panel("Gameplay controls", "These are unavailable until a supported official modding interface exists.");
        ((StackPanel)info.Child).Children.Add(Text("God mode, wanted level, stamina and movement options are intentionally not presented as working game cheats.", 12));
        ContentHost.Children.Add(info);
    }

    private void BuildVehicles()
    {
        var p = Panel("Vehicle mod shop", "Build and save a custom vehicle setup locally. Changes are not applied to GTA 6.");
        var s = (StackPanel)p.Child;

        var model = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Street Coupe", "Sports Car", "Supercar", "Off-Road 4x4", "Muscle Car", "Luxury Sedan", "Motorcycle", "Custom" }, SelectedItem = _settings.VehiclePreset };
        var primary = Input(_settings.PrimaryPaint, "Example: Metallic midnight blue");
        var secondary = Input(_settings.SecondaryPaint, "Example: Gloss black");
        var wheels = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Sport", "Street", "Track", "Off-road", "Classic", "Luxury" }, SelectedItem = _settings.WheelStyle };
        var tint = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "None", "Light", "Dark", "Limo" }, SelectedItem = _settings.WindowTint };
        var plate = Input(_settings.PlateText, "Custom plate text (local note)");
        var engine = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Stock", "Street", "Sport", "Race" }, SelectedItem = _settings.EngineUpgrade };
        var brakes = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Stock", "Street", "Sport", "Race" }, SelectedItem = _settings.BrakeUpgrade };
        var suspension = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Stock", "Street", "Sport", "Competition", "Low stance" }, SelectedItem = _settings.Suspension };
        var turbo = new CheckBox { Content = "Turbo upgrade selected", IsChecked = _settings.Turbo, Margin = new Thickness(0,8,0,12) };

        s.Children.Add(Text("Vehicle class / preset")); s.Children.Add(model);
        s.Children.Add(Text("Primary paint colour")); s.Children.Add(primary);
        s.Children.Add(Text("Secondary paint colour")); s.Children.Add(secondary);
        s.Children.Add(Text("Wheel style")); s.Children.Add(wheels);
        s.Children.Add(Text("Window tint")); s.Children.Add(tint);
        s.Children.Add(Text("Number plate concept")); s.Children.Add(plate);
        s.Children.Add(Text("Engine upgrade")); s.Children.Add(engine);
        s.Children.Add(Text("Brake upgrade")); s.Children.Add(brakes);
        s.Children.Add(Text("Suspension setup")); s.Children.Add(suspension);
        s.Children.Add(turbo);
        s.Children.Add(Action("Save custom build", (_,_) =>
        {
            _settings.VehiclePreset = model.SelectedItem?.ToString() ?? "Street Coupe";
            _settings.PrimaryPaint = primary.Text.Trim();
            _settings.SecondaryPaint = secondary.Text.Trim();
            _settings.WheelStyle = wheels.SelectedItem?.ToString() ?? "Sport";
            _settings.WindowTint = tint.SelectedItem?.ToString() ?? "None";
            _settings.PlateText = plate.Text.Trim();
            _settings.EngineUpgrade = engine.SelectedItem?.ToString() ?? "Stock";
            _settings.BrakeUpgrade = brakes.SelectedItem?.ToString() ?? "Stock";
            _settings.Suspension = suspension.SelectedItem?.ToString() ?? "Stock";
            _settings.Turbo = turbo.IsChecked == true;
            SaveSettings();
            ShowPage("Vehicles");
        }));
        ContentHost.Children.Add(p);

        var preview = Panel("Saved build summary", "Your currently saved local customisation preset.");
        var summary = (StackPanel)preview.Child;
        summary.Children.Add(Text($"{_settings.VehiclePreset} • {_settings.PrimaryPaint} / {_settings.SecondaryPaint}"));
        summary.Children.Add(Text($"Wheels: {_settings.WheelStyle} • Tint: {_settings.WindowTint} • Plate: {_settings.PlateText}"));
        summary.Children.Add(Text($"Engine: {_settings.EngineUpgrade} • Brakes: {_settings.BrakeUpgrade} • Suspension: {_settings.Suspension} • Turbo: {(_settings.Turbo ? "Yes" : "No")}"));
        ContentHost.Children.Add(preview);

        var note = Panel("Game integration", "Saved custom builds are design presets only.");
        ((StackPanel)note.Child).Children.Add(Text("Vehicle spawning, paint, wheels, tint and performance upgrades will only affect the game after a compatible GTA 6 Story Mode modding interface is available and verified.", 12));
        ContentHost.Children.Add(note);
    }

    private void BuildLoadout()
    {
        var p = Panel("Loadout preset", "Save a sample inventory configuration locally.");
        var s = (StackPanel)p.Child;
        var weapon = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Unarmed", "Compact Pistol", "Service Pistol", "SMG", "Carbine Rifle", "Shotgun" }, SelectedItem = _settings.Weapon };
        var ammo = Input(_settings.Ammo.ToString(), "Number only");
        s.Children.Add(Text("Primary slot")); s.Children.Add(weapon); s.Children.Add(Text("Demo ammo count")); s.Children.Add(ammo);
        s.Children.Add(Action("Save loadout", (_,_) => { if (!int.TryParse(ammo.Text, out int count) || count < 0 || count > 9999) { StatusText.Text = "Enter an ammo count from 0 to 9999."; return; } _settings.Weapon = weapon.SelectedItem?.ToString() ?? "Unarmed"; _settings.Ammo = count; SaveSettings(); ShowPage("Loadout"); }));
        ContentHost.Children.Add(p);
        var note = Panel("Game integration", "Weapon spawning and ammunition changes are not available.");
        ((StackPanel)note.Child).Children.Add(Text("This is a saved loadout note only. It does not give weapons or ammunition in GTA 6.", 12));
        ContentHost.Children.Add(note);
    }

    private void BuildWorld()
    {
        var p = Panel("World preset", "Store preferred environment values as a local note.");
        var s = (StackPanel)p.Child;
        var weather = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Clear", "Sunny", "Cloudy", "Overcast", "Rain", "Storm", "Fog" }, SelectedItem = _settings.Weather };
        var hour = Input(_settings.Hour.ToString(), "24-hour value, 0 to 23");
        s.Children.Add(Text("Weather preference")); s.Children.Add(weather); s.Children.Add(Text("Hour (0–23)")); s.Children.Add(hour);
        s.Children.Add(Action("Save world preset", (_,_) => { if (!int.TryParse(hour.Text, out int h) || h < 0 || h > 23) { StatusText.Text = "Enter a valid hour from 0 to 23."; return; } _settings.Weather = weather.SelectedItem?.ToString() ?? "Clear"; _settings.Hour = h; SaveSettings(); ShowPage("World"); }));
        ContentHost.Children.Add(p);
        var note = Panel("Game integration", "Live weather and time control are not available.");
        ((StackPanel)note.Child).Children.Add(Text("This stores a preferred setting only; it does not change the game's weather or clock.", 12));
        ContentHost.Children.Add(note);
    }

    private void BuildTeleport()
    {
        var p = Panel("Location bookmarks", "Save names of places you want to remember. These are not game coordinates.");
        var s = (StackPanel)p.Child;
        var name = Input("", "Bookmark name");
        s.Children.Add(Text("New bookmark")); s.Children.Add(name);
        s.Children.Add(Action("Add bookmark", (_,_) => { var value = name.Text.Trim(); if (value.Length == 0) { StatusText.Text = "Enter a bookmark name."; return; } if (_settings.Bookmarks.Contains(value, StringComparer.OrdinalIgnoreCase)) { StatusText.Text = "That bookmark already exists."; return; } _settings.Bookmarks.Add(value); SaveSettings(); ShowPage("Teleport"); }));
        foreach (var bookmark in _settings.Bookmarks.ToArray())
        {
            var row = new DockPanel { Margin = new Thickness(0,5,0,5) };
            var remove = Action("Remove", (_,_) => { _settings.Bookmarks.Remove(bookmark); SaveSettings(); ShowPage("Teleport"); });
            DockPanel.SetDock(remove, Dock.Right); row.Children.Add(remove); row.Children.Add(Text(bookmark)); s.Children.Add(row);
        }
        ContentHost.Children.Add(p);
        var note = Panel("Game integration", "Actual teleportation requires a supported in-game interface and verified coordinates.");
        ((StackPanel)note.Child).Children.Add(Text("The bookmark list is a local organizer only.", 12));
        ContentHost.Children.Add(note);
    }

    private void BuildConsoleSetup()
    {
        var p = Panel("Console companion setup", "Choose the console profile this companion is designed around.");
        var s = (StackPanel)p.Child;
        var platform = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Xbox Series X", "Xbox Series S", "PlayStation 5" }, SelectedItem = _settings.ConsolePlatform };
        var mode = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Controller-friendly companion", "Phone companion profile", "Desktop keyboard and mouse" }, SelectedItem = _settings.ControlMode };
        s.Children.Add(Text("Console")); s.Children.Add(platform);
        s.Children.Add(Text("Companion control layout")); s.Children.Add(mode);
        s.Children.Add(Action("Save console profile", (_,_) =>
        {
            _settings.ConsolePlatform = platform.SelectedItem?.ToString() ?? "Xbox Series X";
            _settings.ControlMode = mode.SelectedItem?.ToString() ?? "Controller-friendly companion";
            SaveSettings();
            ShowPage("Console");
        }));
        ContentHost.Children.Add(p);
        var limits = Panel("Connection status", "No supported GTA 6 console control interface is currently available.");
        var ls = (StackPanel)limits.Child;
        ls.Children.Add(Text("This profile configures the companion app only. It cannot pair with the console to inject game commands, install mods, or change GTA 6 Story Mode.", 12));
        ls.Children.Add(Text("Console profile: " + _settings.ConsolePlatform, 13));
        ls.Children.Add(Text("Layout: " + _settings.ControlMode, 13));
        ContentHost.Children.Add(limits);
        var features = Panel("Companion features", "Available locally in this app.");
        var fs = (StackPanel)features.Child;
        fs.Children.Add(Text("• Save vehicle build presets and customisation notes"));
        fs.Children.Add(Text("• Save player, loadout and world preferences"));
        fs.Children.Add(Text("• Keep named location bookmarks"));
        fs.Children.Add(Text("• Choose a console-specific companion profile"));
        ContentHost.Children.Add(features);
    }

    private void BuildPcSetup()
    {
        var p = Panel("Native Windows PC setup", "Configure the desktop companion for a future supported PC Story Mode release.");
        var s = (StackPanel)p.Child;
        var store = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Rockstar Games Launcher", "Steam", "Epic Games", "Other / not sure" }, SelectedItem = _settings.PcStore };
        var input = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Keyboard and mouse", "Xbox controller", "PlayStation controller", "Mixed input" }, SelectedItem = _settings.PcInputMode };
        var path = Input(_settings.GameInstallPath, "Optional local game installation folder");
        s.Children.Add(Text("PC game launcher")); s.Children.Add(store);
        s.Children.Add(Text("Preferred controls")); s.Children.Add(input);
        s.Children.Add(Text("Game installation folder (optional)")); s.Children.Add(path);
        s.Children.Add(Action("Save PC setup", (_, _) =>
        {
            _settings.PcStore = store.SelectedItem?.ToString() ?? "Other / not sure";
            _settings.PcInputMode = input.SelectedItem?.ToString() ?? "Keyboard and mouse";
            _settings.GameInstallPath = path.Text.Trim();
            SaveSettings();
            ShowPage("PC");
        }));
        ContentHost.Children.Add(p);

        var status = Panel("Game connection", "No native PC game integration is active.");
        var details = (StackPanel)status.Child;
        details.Children.Add(Text("This setup page does not attach to, inject into, or modify a running game. A native PC release and a verified Story Mode modding interface are required before live trainer controls can be implemented.", 12));
        details.Children.Add(Text("Launcher: " + _settings.PcStore));
        details.Children.Add(Text("Input: " + _settings.PcInputMode));
        details.Children.Add(Text("Install folder: " + (string.IsNullOrWhiteSpace(_settings.GameInstallPath) ? "Not set" : _settings.GameInstallPath)));
        ContentHost.Children.Add(status);

        var planned = Panel("Planned Story Mode controls", "These are planned features, not currently working cheats.");
        var features = (StackPanel)planned.Child;
        features.Children.Add(Text("• Player: health, armour, stamina and wanted level"));
        features.Children.Add(Text("• Vehicles: spawn, repair, upgrade and save presets"));
        features.Children.Add(Text("• Weapons: loadouts and ammunition"));
        features.Children.Add(Text("• World: weather, time and teleport bookmarks"));
        ContentHost.Children.Add(planned);
    }

    private void BuildSettings()
    {
        var p = Panel("Application settings", "Manage local settings and keyboard shortcuts.");
        var s = (StackPanel)p.Child;
        var shortcut = new CheckBox { Content = "Enable Ctrl+S to save local settings", IsChecked = _settings.SaveShortcut, Margin = new Thickness(0,8,0,12) };
        var startPage = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Dashboard", "Player", "Vehicles", "Loadout", "World", "Teleport", "PC", "Console", "Settings" }, SelectedItem = _settings.StartPage };
        var confirmReset = new CheckBox { Content = "Ask for confirmation before resetting presets", IsChecked = _settings.ConfirmReset, Margin = new Thickness(0,8,0,12) };
        var showStatus = new CheckBox { Content = "Show save timestamp in status bar", IsChecked = _settings.ShowSaveTimestamp, Margin = new Thickness(0,8,0,12) };
        s.Children.Add(Text("Startup page")); s.Children.Add(startPage);
        s.Children.Add(shortcut);
        s.Children.Add(confirmReset);
        s.Children.Add(showStatus);
        s.Children.Add(Action("Save preferences", (_,_) => {
            _settings.SaveShortcut = shortcut.IsChecked == true;
            _settings.StartPage = startPage.SelectedItem?.ToString() ?? "Dashboard";
            _settings.ConfirmReset = confirmReset.IsChecked == true;
            _settings.ShowSaveTimestamp = showStatus.IsChecked == true;
            SaveSettings();
            StatusText.Text = "Preferences saved locally.";
        }));
        s.Children.Add(Action("Open settings folder", (_,_) => { Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!); System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", Path.GetDirectoryName(_settingsPath)!) { UseShellExecute = true }); }));
        s.Children.Add(Action("Reset local settings", (_,_) => {
            if (!_settings.ConfirmReset || MessageBox.Show("Reset all saved local presets and preferences?", "Confirm reset", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes) {
                _settings = new();
                SaveSettings();
                ShowPage("Settings");
            }
        }));
        ContentHost.Children.Add(p);
        ContentHost.Children.Add(Panel("Storage location", _settingsPath));
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control && _settings.SaveShortcut) { SaveSettings(); e.Handled = true; }
    }
}

public sealed class AppSettings
{
    public string PcStore { get; set; } = "Other / not sure";
    public string PcInputMode { get; set; } = "Keyboard and mouse";
    public string GameInstallPath { get; set; } = "";
    public string ConsolePlatform { get; set; } = "Xbox Series X";
    public string ControlMode { get; set; } = "Controller-friendly companion";
    public string PlayerName { get; set; } = "Player 01";
    public string PlayerNote { get; set; } = "";
    public string VehiclePreset { get; set; } = "Street Coupe";
    public string PrimaryPaint { get; set; } = "Metallic midnight blue";
    public string SecondaryPaint { get; set; } = "Gloss black";
    public string WheelStyle { get; set; } = "Sport";
    public string WindowTint { get; set; } = "Dark";
    public string PlateText { get; set; } = "VICECITY";
    public string EngineUpgrade { get; set; } = "Sport";
    public string BrakeUpgrade { get; set; } = "Sport";
    public string Suspension { get; set; } = "Sport";
    public bool Turbo { get; set; } = false;
    public string Weapon { get; set; } = "Unarmed";
    public int Ammo { get; set; } = 60;
    public string Weather { get; set; } = "Clear";
    public int Hour { get; set; } = 12;
    public List<string> Bookmarks { get; set; } = new();
    public bool SaveShortcut { get; set; } = true;\n    public string StartPage { get; set; } = "Dashboard";\n    public bool ConfirmReset { get; set; } = true;\n    public bool ShowSaveTimestamp { get; set; } = true;
}