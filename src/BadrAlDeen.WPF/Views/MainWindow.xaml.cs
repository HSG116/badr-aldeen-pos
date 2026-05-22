using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void NavItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string tag)
        {
            _viewModel.NavigateToCommand.Execute(tag);
        }
    }

    private void ToggleSidebar_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ToggleSidebarCommand.Execute(null);
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.LogoutCommand.Execute(null);
        var app = (App)System.Windows.Application.Current;
        app.ShowLogin();
        Close();
    }

    private void MinimizeWindow_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseWindow_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Application.Current.Shutdown();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.F1:
                if (_viewModel.SelectedNavItem == "POS")
                {
                    var posVm = _viewModel.CurrentPage as POSViewModel;
                    posVm?.OpenPaymentModalCommand.Execute(null);
                }
                e.Handled = true;
                break;

            case Key.F2:
                if (_viewModel.SelectedNavItem == "POS")
                {
                    var posVm = _viewModel.CurrentPage as POSViewModel;
                    posVm?.NewInvoiceCommand.Execute(null);
                }
                else
                {
                    _viewModel.NavigateToCommand.Execute("POS");
                }
                e.Handled = true;
                break;

            case Key.F4:
                _viewModel.NavigateToCommand.Execute("Inventory");
                e.Handled = true;
                break;

            case Key.Escape:
                if (_viewModel.SelectedNavItem == "POS")
                {
                    var posVm = _viewModel.CurrentPage as POSViewModel;
                    if (posVm?.ShowPaymentModal == true)
                        posVm.ClosePaymentModalCommand.Execute(null);
                }
                e.Handled = true;
                break;
        }
    }
}
