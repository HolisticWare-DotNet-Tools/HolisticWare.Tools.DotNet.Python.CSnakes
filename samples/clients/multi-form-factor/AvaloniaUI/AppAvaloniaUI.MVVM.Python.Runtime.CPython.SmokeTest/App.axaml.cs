using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest.ViewModels;
using AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest.Views;

namespace AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}