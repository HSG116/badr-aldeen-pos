using System.Collections.ObjectModel;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly Action<User> _onLoginSuccess;

    [ObservableProperty]
    private ObservableCollection<User> _users = new();

    [ObservableProperty]
    private User? _selectedUser;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _showPinLogin;

    [ObservableProperty]
    private string _pinCode = string.Empty;

    public LoginViewModel(IAuthService authService, Action<User> onLoginSuccess)
    {
        _authService = authService;
        _onLoginSuccess = onLoginSuccess;
        _ = LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        var users = await _authService.GetAllUsersAsync();
        Users = new ObservableCollection<User>(users);
        if (Users.Count > 0) SelectedUser = Users[0];
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (SelectedUser == null) return;

        ErrorMessage = null;
        IsLoading = true;

        try
        {
            var user = await _authService.AuthenticateAsync(SelectedUser.Username, Password);
            if (user != null)
            {
                _onLoginSuccess(user);
            }
            else
            {
                ErrorMessage = "كلمة المرور غير صحيحة";
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoginByPinAsync()
    {
        if (string.IsNullOrWhiteSpace(PinCode)) return;

        ErrorMessage = null;
        IsLoading = true;

        try
        {
            var user = await _authService.AuthenticateByPinAsync(PinCode);
            if (user != null)
            {
                _onLoginSuccess(user);
            }
            else
            {
                ErrorMessage = "رمز PIN غير صحيح";
                PinCode = string.Empty;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void TogglePinLogin()
    {
        ShowPinLogin = !ShowPinLogin;
        ErrorMessage = null;
    }
}
