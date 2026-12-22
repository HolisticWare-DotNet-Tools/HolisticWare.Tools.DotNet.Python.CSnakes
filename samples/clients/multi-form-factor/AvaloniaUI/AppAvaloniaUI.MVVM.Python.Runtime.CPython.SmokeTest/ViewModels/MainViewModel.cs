using CommunityToolkit.Mvvm.ComponentModel;
using CSnakes.Runtime;
using Core.Data.Science.Python.Runtime.CPython;
using Microsoft.Extensions.DependencyInjection;

namespace AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial string PythonStatus { get; set; } = "Resolving CPython runtime...";

    public MainViewModel()
    {
        // Same minimal end-to-end check as the console SmokeTest: resolve a real
        // IPythonEnvironment and make the cheapest possible real call into libpython.
        ServiceCollection services = new ServiceCollection();
        services.AddHolisticWareCPythonRuntime();

        using ServiceProvider provider = services.BuildServiceProvider();

        try
        {
            IPythonEnvironment env = provider.GetRequiredService<IPythonEnvironment>();
            string greeting = env.CsnakesDemo().HelloFromPython("Avalonia MVVM");
            PythonStatus = $"CPython runtime OK -- Py_GetVersion() = {env.Version}\n{greeting}";
        }
        catch (System.Exception ex)
        {
            PythonStatus = $"FAILED: {ex.GetType().Name}: {ex.Message}";
        }
    }
}
