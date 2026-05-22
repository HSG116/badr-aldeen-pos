using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Suppliers;

public partial class SuppliersPage : UserControl
{
    public SuppliersPage()
    {
        InitializeComponent();
    }

    private SuppliersViewModel? ViewModel => DataContext as SuppliersViewModel;

    private void AddSupplier_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.OpenAddPanelCommand.Execute(null);
    }

    private void SupplierCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Supplier supplier)
        {
            ViewModel?.SelectSupplierCommand.Execute(supplier);
        }
    }
}
