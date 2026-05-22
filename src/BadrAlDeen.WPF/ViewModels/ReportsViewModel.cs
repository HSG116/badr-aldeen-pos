using System.Collections.ObjectModel;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class ReportsViewModel : ViewModelBase
{
    private readonly IInvoiceService _invoiceService;
    private readonly IProductService _productService;

    [ObservableProperty]
    private DateTime _dateFrom = DateTime.Today.AddDays(-7);

    [ObservableProperty]
    private DateTime _dateTo = DateTime.Today;

    [ObservableProperty]
    private string _selectedPeriod = "week";

    [ObservableProperty]
    private decimal _totalSales;

    [ObservableProperty]
    private decimal _totalProfit;

    [ObservableProperty]
    private int _totalInvoices;

    [ObservableProperty]
    private ObservableCollection<Invoice> _invoices = new();

    [ObservableProperty]
    private Dictionary<string, decimal> _salesChart = new();

    public ReportsViewModel(IInvoiceService invoiceService, IProductService productService)
    {
        _invoiceService = invoiceService;
        _productService = productService;
        _ = LoadReportAsync();
    }

    [RelayCommand]
    private async Task LoadReportAsync()
    {
        IsLoading = true;
        try
        {
            var invoices = await _invoiceService.GetInvoicesByDateRangeAsync(DateFrom, DateTo);
            Invoices = new ObservableCollection<Invoice>(invoices);
            TotalSales = invoices.Sum(i => i.TotalAmount);
            TotalInvoices = invoices.Count();
            TotalProfit = await _invoiceService.GetTodayProfitAsync();
            SalesChart = await _invoiceService.GetWeeklySalesAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectPeriod(string period)
    {
        SelectedPeriod = period;
        DateTo = DateTime.Today;
        DateFrom = period switch
        {
            "today" => DateTime.Today,
            "week" => DateTime.Today.AddDays(-7),
            "month" => DateTime.Today.AddMonths(-1),
            _ => DateFrom
        };
        _ = LoadReportAsync();
    }
}
