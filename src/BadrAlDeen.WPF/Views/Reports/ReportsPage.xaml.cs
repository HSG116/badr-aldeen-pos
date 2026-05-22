using System.Windows;
using System.Windows.Controls;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Reports;

public partial class ReportsPage : UserControl
{
    public ReportsPage()
    {
        InitializeComponent();
    }

    private ReportsViewModel? ViewModel => DataContext as ReportsViewModel;

    private void PeriodToday_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectPeriodCommand.Execute("today");
    private void PeriodWeek_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectPeriodCommand.Execute("week");
    private void PeriodMonth_Click(object sender, RoutedEventArgs e) => ViewModel?.SelectPeriodCommand.Execute("month");
}
