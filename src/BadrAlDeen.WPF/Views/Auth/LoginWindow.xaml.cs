using System.Windows;
using System.Windows.Input;
using BadrAlDeen.WPF.ViewModels;

namespace BadrAlDeen.WPF.Views.Auth;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.Password = PasswordBox.Password;
        await _viewModel.LoginCommand.ExecuteAsync(null);
    }

    private void PinToggle_Click(object sender, MouseButtonEventArgs e)
    {
        _viewModel.TogglePinLoginCommand.Execute(null);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Application.Current.Shutdown();
    }
}
