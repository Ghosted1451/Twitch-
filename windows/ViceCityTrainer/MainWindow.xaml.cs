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
        ShowPage("Dashboard");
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
            StatusText.Text = "Saved locally • " + DateTime.Now.ToString("HH:mm:ss");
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
        var p = Panel("Vehicle presets", "Save a preferred vehicle concept for your own notes.");
        var s = (StackPanel)p.Child;
        var select = new ComboBox { MinWidth = 250, Padding = new Thickness(7), Background = Brush("#091421"), Foreground = Brush("#EDF5FF"), ItemsSource = new[] { "Street Coupe", "Off-Road 4x4", "Sport Bike", "Luxury Sedan", "Classic Muscle", "Custom" }, SelectedItem = _settings.VehiclePreset };
        s.Children.Add(Text("Preferred vehicle preset")); s.Children.Add(select);
        s.Children.Add(Action("Save vehicle preset", (_,_) => { _settings.VehiclePreset = select.SelectedItem?.ToString() ?? "Street Coupe"; SaveSettings(); ShowPage("Vehicles"); }));
        ContentHost.Children.Add(p);
        var note = Panel("Game integration", "Vehicle spawning and modification are not available.");
        ((StackPanel)note.Child).Children.Add(Text("This section saves your preferred preset locally. It does not spawn, modify or access game vehicles.", 12));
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

    private void BuildSettings()
    {
        var p = Panel("Application settings", "Manage local settings and keyboard shortcuts.");
        var s = (StackPanel)p.Child;
        var shortcut = new CheckBox { Content = "Enable Ctrl+S to save local settings", IsChecked = _settings.SaveShortcut, Margin = new Thickness(0,8,0,12) };
        s.Children.Add(shortcut);
        s.Children.Add(Action("Save preferences", (_,_) => { _settings.SaveShortcut = shortcut.IsChecked == true; SaveSettings(); }));
        s.Children.Add(Action("Open settings folder", (_,_) => { Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!); System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", Path.GetDirectoryName(_settingsPath)!) { UseShellExecute = true }); }));
        s.Children.Add(Action("Reset local settings", (_,_) => { if (MessageBox.Show("Reset all saved local presets?", "Confirm reset", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes) { _settings = new(); SaveSettings(); ShowPage("Settings"); } }));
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
    public string PlayerName { get; set; } = "Player 01";
    public string PlayerNote { get; set; } = "";
    public string VehiclePreset { get; set; } = "Street Coupe";
    public string Weapon { get; set; } = "Unarmed";
    public int Ammo { get; set; } = 60;
    public string Weather { get; set; } = "Clear";
    public int Hour { get; set; } = 12;
    public List<string> Bookmarks { get; set; } = new();
    public bool SaveShortcut { get; set; } = true;
}