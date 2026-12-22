namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

// Was MainPage.xaml(.cs) -- renamed/moved here as part of the 4-page navigation
// added for debugging/troubleshooting (docs/prompts/p20261220-1838-build-runtime-errors/).
// Original backed up before the navigation split.
public partial class InitializationPage : ContentPage
{
	public InitializationPage()
	{
		InitializeComponent();
		PythonResultEditor.Text = MauiProgram.PythonSmokeTestResult
			?? "Python initialization did not produce a result. Check the application log.";
	}

	private async void OnCopyResultClicked(object? sender, EventArgs e)
	{
		try
		{
			await Clipboard.Default.SetTextAsync(PythonResultEditor.Text ?? string.Empty);
			CopyStatusLabel.Text = "Copied.";
		}
		catch (Exception ex)
		{
			CopyStatusLabel.Text = $"Copy failed: {ex.Message}. Select the text to copy it manually.";
		}
	}
}
