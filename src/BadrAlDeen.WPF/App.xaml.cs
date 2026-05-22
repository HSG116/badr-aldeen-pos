using System.Windows;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Application.Services;
using BadrAlDeen.Domain.Interfaces;
using BadrAlDeen.Infrastructure.Data;
using BadrAlDeen.Infrastructure.Repositories;
using BadrAlDeen.WPF.ViewModels;
using BadrAlDeen.WPF.Views;
using BadrAlDeen.WPF.Views.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BadrAlDeen.WPF;

public partial class App : System.Windows.Application
{
    private IServiceProvider _serviceProvider = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // Seed database
        using (var scope = _serviceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await DbSeeder.SeedAsync(context);
        }

        // Show splash
        var splash = new Views.Auth.SplashScreen();
        splash.ShowDialog();

        // Show login
        ShowLogin();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Database
        var dbPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BadrAlDeen", "pos.db");
        var dir = System.IO.Path.GetDirectoryName(dbPath)!;
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IInvoiceService, InvoiceService>();

        // ViewModels
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<POSViewModel>();
        services.AddTransient<InventoryViewModel>();
        services.AddTransient<CustomersViewModel>();
        services.AddTransient<SuppliersViewModel>();
        services.AddTransient<ReportsViewModel>();
        services.AddTransient<SettingsViewModel>();
    }

    public void ShowLogin()
    {
        using var scope = _serviceProvider.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

        var loginVm = new LoginViewModel(authService, user =>
        {
            var mainVm = new MainViewModel(_serviceProvider);
            mainVm.Initialize(user);

            var mainWindow = new MainWindow(mainVm);
            mainWindow.Show();

            // Close login
            foreach (Window window in Windows)
            {
                if (window is LoginWindow)
                {
                    window.Close();
                    break;
                }
            }
        });

        var loginWindow = new LoginWindow(loginVm);
        loginWindow.Show();
    }
}
