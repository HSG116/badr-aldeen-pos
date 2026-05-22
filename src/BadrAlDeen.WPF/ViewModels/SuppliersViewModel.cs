using System.Collections.ObjectModel;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IUnitOfWork _unitOfWork;

    [ObservableProperty]
    private ObservableCollection<Supplier> _suppliers = new();

    [ObservableProperty]
    private Supplier? _selectedSupplier;

    [ObservableProperty]
    private bool _showDetailPanel;

    [ObservableProperty]
    private bool _showAddPanel;

    [ObservableProperty]
    private Supplier _editingSupplier = new();

    public SuppliersViewModel(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var suppliers = await _unitOfWork.Suppliers.FindAsync(s => !s.IsDeleted);
        Suppliers = new ObservableCollection<Supplier>(suppliers);
    }

    [RelayCommand]
    private void SelectSupplier(Supplier supplier)
    {
        SelectedSupplier = supplier;
        ShowDetailPanel = true;
    }

    [RelayCommand]
    private void OpenAddPanel()
    {
        EditingSupplier = new Supplier();
        ShowAddPanel = true;
    }

    [RelayCommand]
    private async Task SaveSupplierAsync()
    {
        if (EditingSupplier.Id == 0)
            await _unitOfWork.Suppliers.AddAsync(EditingSupplier);
        else
            await _unitOfWork.Suppliers.UpdateAsync(EditingSupplier);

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
