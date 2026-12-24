using Avalonia.Controls;
using CSnakes.Runtime;
using Core.Data.Science.Python.Runtime.CPython;
using Microsoft.Extensions.DependencyInjection;

namespace AppAvaloniaUI.Python.Runtime.CPython.SmokeTest;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Same minimal end-to-end check as the console SmokeTest: resolve a real
        // IPythonEnvironment and make the cheapest possible real call into libpython.
        ServiceCollection services = new ServiceCollection();
        services.AddHolisticWareCPythonRuntime();

        using ServiceProvider provider = services.BuildServiceProvider();

        try
        {
            IPythonEnvironment env = provider.GetRequiredService<IPythonEnvironment>();
            PythonVersionText.Text = $"CPython runtime OK -- Py_GetVersion() = {env.Version}";
            PythonGreetingText.Text = env.CsnakesDemo().HelloFromPython("Avalonia");
        }
        catch (System.Exception ex)
        {
            PythonVersionText.Text = $"FAILED: {ex.GetType().Name}: {ex.Message}";
        }
    }
}
