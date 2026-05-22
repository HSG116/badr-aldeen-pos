using CommunityToolkit.Mvvm.ComponentModel;

namespace BadrAlDeen.WPF.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;
}
