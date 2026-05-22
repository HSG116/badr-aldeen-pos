using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Inventory;

public partial class InventoryPage : UserControl
{
    public InventoryPage()
    {
        InitializeComponent();
    }

    private InventoryViewModel? ViewModel => DataContext as InventoryViewModel;

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.OpenAddPanelCommand.Execute(null);
    }

    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Product product)
        {
            ViewModel?.OpenEditPanelCommand.Execute(product);
        }
    }

    private void ClosePanel_Click(object sender, object e)
    {
        ViewModel?.ClosePanelCommand.Execute(null);
    }

    private async void SaveProduct_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
            await ViewModel.SaveProductCommand.ExecuteAsync(null);
    }
}
