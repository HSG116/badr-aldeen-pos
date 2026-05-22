using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Customers;

public partial class CustomersPage : UserControl
{
    public CustomersPage()
    {
        InitializeComponent();
    }

    private CustomersViewModel? ViewModel => DataContext as CustomersViewModel;

    private void AddCustomer_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.OpenAddPanelCommand.Execute(null);
    }

    private void CustomerCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Customer customer)
        {
            ViewModel?.SelectCustomerCommand.Execute(customer);
        }
    }
}
