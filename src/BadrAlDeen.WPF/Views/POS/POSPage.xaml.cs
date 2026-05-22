using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.POS;

public partial class POSPage : UserControl
{
    public POSPage()
    {
        InitializeComponent();
    }

    private POSViewModel? ViewModel => DataContext as POSViewModel;

    private void ProductCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Product product)
        {
            ViewModel?.AddToCartCommand.Execute(product);
        }
    }

    private void AllCategoriesButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.SelectCategoryCommand.Execute(null);
    }

    private void CategoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Category category)
        {
            ViewModel?.SelectCategoryCommand.Execute(category);
        }
    }

    private void IncrementQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is CartItem item)
        {
            ViewModel?.IncrementQuantityCommand.Execute(item);
        }
    }

    private void DecrementQuantity_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is CartItem item)
        {
            ViewModel?.DecrementQuantityCommand.Execute(item);
        }
    }

    private void ClearCart_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.ClearCartCommand.Execute(null);
    }

    private void PayButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.OpenPaymentModalCommand.Execute(null);
    }

    private void ClosePaymentModal_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.ClosePaymentModalCommand.Execute(null);
    }

    private async void CompleteSale_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
            await ViewModel.CompleteSaleCommand.ExecuteAsync(null);
    }

    private void PaymentMethodCash_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.SelectPaymentMethodCommand.Execute("Cash");
    }

    private void PaymentMethodCard_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.SelectPaymentMethodCommand.Execute("Card");
    }

    private void PaymentMethodCredit_Click(object sender, RoutedEventArgs e)
    {
        ViewModel?.SelectPaymentMethodCommand.Execute("Credit");
    }
}
