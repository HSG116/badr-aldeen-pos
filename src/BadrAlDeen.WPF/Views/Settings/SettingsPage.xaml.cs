using System.Windows;
using System.Windows.Controls;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Settings;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private SettingsViewModel? ViewModel => DataContext as SettingsViewModel;

    private void TabCompany_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectTabCommand.Execute("Company");
    private void TabUsers_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectTabCommand.Execute("Users");
    private void TabPrinters_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectTabCommand.Execute("Printers");
    private void TabBackup_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectTabCommand.Execute("Backup");
}
