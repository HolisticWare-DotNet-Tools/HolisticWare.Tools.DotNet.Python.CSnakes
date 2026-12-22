using Microsoft.Extensions.DependencyInjection;

namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}