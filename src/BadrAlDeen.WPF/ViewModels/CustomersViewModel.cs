using System.Collections.ObjectModel;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class CustomersViewModel : ViewModelBase
{
    private readonly IUnitOfWork _unitOfWork;

    [ObservableProperty]
    private ObservableCollection<Customer> _customers = new();

    [ObservableProperty]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    private bool _showDetailPanel;

    [ObservableProperty]
    private bool _showAddPanel;

    [ObservableProperty]
    private Customer _editingCustomer = new();

    public CustomersViewModel(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var customers = await _unitOfWork.Customers.FindAsync(c => !c.IsDeleted);
        Customers = new ObservableCollection<Customer>(customers);
    }

    [RelayCommand]
    private void SelectCustomer(Customer customer)
    {
        SelectedCustomer = customer;
        ShowDetailPanel = true;
    }

    [RelayCommand]
    private void OpenAddPanel()
    {
        EditingCustomer = new Customer();
        ShowAddPanel = true;
    }

    [RelayCommand]
    private async Task SaveCustomerAsync()
    {
        if (EditingCustomer.Id == 0)
            await _unitOfWork.Customers.AddAsync(EditingCustomer);
        else
            await _unitOfWork.Customers.UpdateAsync(EditingCustomer);

        await _unitOfWork.SaveChangesAsync();
        ShowAddPanel = false;
        await LoadAsync();
    }

    [RelayCommand]
    private void ClosePanel()
    {
        ShowDetailPanel = false;
        ShowAddPanel = false;
    }
}
