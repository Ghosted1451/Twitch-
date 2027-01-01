using System.Windows;
using System.Windows.Controls;

namespace ViceCityTrainer;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string page) return;
        PageTitle.Text = page;
        bool dashboard = page == "Dashboard";
        DashboardPage.Visibility = dashboard ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPage.Visibility = dashboard ? Visibility.Collapsed : Visibility.Visible;
        PlaceholderTitle.Text = page;
        ActivityText.Text = $"Opened {page} section.";
    }

    private void DemoToggle_Changed(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
            ActivityText.Text = $"{checkBox.Content}: {(checkBox.IsChecked == true ? "enabled" : "disabled")} (demo only)";
    }

    private void DemoAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
            ActivityText.Text = $"{button.Content} — UI demonstration only.";
    }
}