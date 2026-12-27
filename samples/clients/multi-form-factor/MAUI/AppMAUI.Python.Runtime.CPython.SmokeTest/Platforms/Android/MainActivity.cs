using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    // See the sibling AppMAUIBlazor sample's copy of this override (report-09) for
    // the full investigation. This sample's own Toolbar/title already rendered
    // correctly on the API 35 emulator this was verified on, so this listener is a
    // no-op here; added anyway for consistency with the sibling sample and so a
    // future layout change here does not silently reintroduce the same clipping.
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        ViewCompat.SetOnApplyWindowInsetsListener(Window!.DecorView, new SystemBarsInsetsListener());
    }

    // AndroidX's C# binding exposes IOnApplyWindowInsetsListener as an interface,
    // not a delegate-compatible type, so a lambda cannot be passed directly here.
    private sealed class SystemBarsInsetsListener : Java.Lang.Object, IOnApplyWindowInsetsListener
    {
        public WindowInsetsCompat? OnApplyWindowInsets(Android.Views.View? v, WindowInsetsCompat? insets)
        {
            if (v is null || insets is null)
            {
                return insets;
            }

            var systemBars = insets.GetInsets(WindowInsetsCompat.Type.SystemBars())!;
            v!.SetPadding(systemBars.Left, systemBars.Top, systemBars.Right, systemBars.Bottom);
            return insets;
        }
    }
}
