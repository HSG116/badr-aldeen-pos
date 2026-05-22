using System.Collections.ObjectModel;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly IUnitOfWork _unitOfWork;

    [ObservableProperty]
    private string _selectedTab = "Company";

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    [ObservableProperty]
    private User? _selectedUser;

    [ObservableProperty]
    private string _companyName = "محمصة بدر الدين";

    [ObservableProperty]
    private string _companyPhone = "";

    [ObservableProperty]
    private string _companyAddress = "";

    [ObservableProperty]
    private string _receiptPrinter = "";

    [ObservableProperty]
    private string _barcodePrinter = "";

    public SettingsViewModel(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var users = await _unitOfWork.Users.FindAsync(u => !u.IsDeleted);
        Users = new ObservableCollection<User>(users);
    }

    [RelayCommand]
    private void SelectTab(string tab)
    {
        SelectedTab = tab;
    }

    [RelayCommand]
    private void SelectUser(User user)
    {
        SelectedUser = user;
    }

    [RelayCommand]
    private async Task SaveUserPermissionsAsync()
    {
        if (SelectedUser == null) return;
        await _unitOfWork.Users.UpdateAsync(SelectedUser);
        await _unitOfWork.SaveChangesAsync();
    }
}
