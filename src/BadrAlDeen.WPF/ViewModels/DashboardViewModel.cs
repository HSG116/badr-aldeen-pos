using System.Collections.ObjectModel;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BadrAlDeen.WPF.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IInvoiceService _invoiceService;
    private readonly IProductService _productService;

    [ObservableProperty]
    private decimal _todaySales;

    [ObservableProperty]
    private int _todayInvoiceCount;

    [ObservableProperty]
    private int _lowStockProductCount;

    [ObservableProperty]
    private decimal _todayProfit;

    [ObservableProperty]
    private ObservableCollection<Invoice> _recentInvoices = new();

    [ObservableProperty]
    private ObservableCollection<Product> _lowStockProducts = new();

    [ObservableProperty]
    private Dictionary<string, decimal> _weeklySales = new();

    public DashboardViewModel(IInvoiceService invoiceService, IProductService productService)
    {
        _invoiceService = invoiceService;
        _productService = productService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            TodaySales = await _invoiceService.GetTodaySalesAsync();
            TodayInvoiceCount = await _invoiceService.GetTodayInvoiceCountAsync();
            TodayProfit = await _invoiceService.GetTodayProfitAsync();

            var lowStock = await _productService.GetLowStockProductsAsync();
            LowStockProducts = new ObservableCollection<Product>(lowStock);
            LowStockProductCount = LowStockProducts.Count;

            var recent = await _invoiceService.GetRecentInvoicesAsync(5);
            RecentInvoices = new ObservableCollection<Invoice>(recent);

            WeeklySales = await _invoiceService.GetWeeklySalesAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }
}
