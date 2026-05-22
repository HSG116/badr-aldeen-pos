using System.Windows;
using System.Windows.Threading;

namespace BadrAlDeen.WPF.Views.Auth;

public partial class SplashScreen : Window
{
    public SplashScreen()
    {
        InitializeComponent();

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            DialogResult = true;
            Close();
        };
        timer.Start();
    }
}
