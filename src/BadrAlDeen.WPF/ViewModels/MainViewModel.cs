using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private User _currentUser = null!;

    [ObservableProperty]
    private ViewModelBase _currentPage = null!;

    [ObservableProperty]
    private string _currentTime = DateTime.Now.ToString("hh:mm tt");

    [ObservableProperty]
    private string _currentDate = DateTime.Now.ToString("yyyy/MM/dd");

    [ObservableProperty]
    private bool _isSidebarCollapsed;

    [ObservableProperty]
    private string _selectedNavItem = "Dashboard";

    [ObservableProperty]
    private int _lowStockCount;

    private readonly IServiceProvider _serviceProvider;
    private System.Timers.Timer? _clockTimer;

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        StartClock();
    }

    public void Initialize(User user)
    {
        CurrentUser = user;
        NavigateTo("Dashboard");
    }

    private void StartClock()
    {
        _clockTimer = new System.Timers.Timer(1000);
        _clockTimer.Elapsed += (_, _) =>
        {
            CurrentTime = DateTime.Now.ToString("hh:mm:ss tt");
            CurrentDate = DateTime.Now.ToString("yyyy/MM/dd - dddd");
        };
        _clockTimer.Start();
    }

    [RelayCommand]
    private void NavigateTo(string page)
    {
        SelectedNavItem = page;
        CurrentPage = page switch
        {
            "Dashboard" => (ViewModelBase)_serviceProvider.GetService(typeof(DashboardViewModel))!,
            "POS" => (ViewModelBase)_serviceProvider.GetService(typeof(POSViewModel))!,
            "Inventory" => (ViewModelBase)_serviceProvider.GetService(typeof(InventoryViewModel))!,
            "Customers" => (ViewModelBase)_serviceProvider.GetService(typeof(CustomersViewModel))!,
            "Suppliers" => (ViewModelBase)_serviceProvider.GetService(typeof(SuppliersViewModel))!,
            "Reports" => (ViewModelBase)_serviceProvider.GetService(typeof(ReportsViewModel))!,
            "Settings" => (ViewModelBase)_serviceProvider.GetService(typeof(SettingsViewModel))!,
            _ => CurrentPage
        };
    }

    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
    }

    [RelayCommand]
    private void Logout()
    {
        _clockTimer?.Stop();
    }
}
