using CSnakes.Runtime;
using CSnakes.Runtime.Locators;
using Core.Data.Science.Python.Runtime.CPython;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;

namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

public static class MauiProgram
{
	public static string? PythonSmokeTestResult { get; private set; }

	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Phase 2 (desktop/Mac Catalyst/Windows) shares one locator via
		// AddHolisticWareCPythonRuntime(). Phase 3 (mobile) needs a different locator per
		// platform -- see Platforms/Android/AndroidCPythonRuntimeLocator.cs and
		// Platforms/iOS/IosCPythonRuntimeLocator.cs for why they can't just extend that
		// same shared desktop-only locator class.
#if ANDROID
		builder.Services.AddSingleton<PythonLocator>(new AndroidCPythonRuntimeLocator());
		builder.Services.WithPython().WithHome(AppContext.BaseDirectory);
#elif IOS
		builder.Services.AddSingleton<PythonLocator>(new IosCPythonRuntimeLocator());
		builder.Services.WithPython().WithHome(AppContext.BaseDirectory);
#else
		builder.Services.AddHolisticWareCPythonRuntime();
#endif
		// MainPage was split into 4 flyout pages for debugging/troubleshooting navigation
		// (docs/prompts/p20261220-1838-build-runtime-errors/plan-02-fixes.md); only
		// InitializationPage needs IPythonEnvironment, the other 3 are plain stubs.
		builder.Services.AddTransient<InitializationPage>();
		builder.Services.AddTransient<SettingsPage>();
		builder.Services.AddTransient<SearchPage>();
		builder.Services.AddTransient<ModelsConversionPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Each Extract*IfNeeded() call below opens an embedded MauiAsset that the csproj's
		// own Exists() guard may have omitted entirely (the known lib-dynload-*.zip gap --
		// see the csproj's android/ios ItemGroup comments). Left unguarded here, a missing
		// asset threw straight out of CreateMauiApp(), before builder.Build() even runs and
		// well before the try/catch below -- crashing the app with no UI and no result log
		// at all. Each extraction gets its own try/catch so a missing asset is
		// just one more "FAILED" cause recorded in extractionFailure/the result log, not an
		// unhandled crash before anything else runs.
		Exception? extractionFailure = null;
#if MACCATALYST || ANDROID || IOS
		// None of these three platforms' app-bundling step embeds the zipped stdlib as a
		// plain file (see each platform's locator comment for why), so it ships as a
		// MauiAsset instead and has to be extracted to a real writable path, by hand,
		// before the locator goes looking for it there. One-time cost: skipped once the
		// extracted copy already exists from a previous run.
		try
		{
			ExtractStdlibZipIfNeeded();
		}
		catch (Exception ex)
		{
			extractionFailure = ex;
		}
#endif
#if MACCATALYST
		// Same mechanism, same reasoning, for Mac Catalyst's equivalent real compiled
		// extension modules -- see the csproj's maccatalyst ItemGroup comment. This was the
		// confirmed gap: python314.zip already got this treatment, lib-dynload/*.so never
		// did.
		try
		{
			ExtractMacCatalystLibDynloadIfNeeded();
		}
		catch (Exception ex)
		{
			extractionFailure ??= ex;
		}
#endif
#if IOS
		// Same reasoning, for the real compiled extension modules (_socket, math, select,
		// zlib, ...) this repo's own iOS build already produces but never stages -- see the
		// csproj's ios ItemGroup comment. Unlike the stdlib zip, zipimport can't load
		// extension modules from inside a zip at all, so this one gets extracted to a real
		// directory (not left zipped) for sys.path/PythonPath to point at directly.
		try
		{
			ExtractIosLibDynloadIfNeeded();
		}
		catch (Exception ex)
		{
			extractionFailure ??= ex;
		}
#endif
#if ANDROID
		// Same mechanism, same reasoning, for Android's equivalent real compiled extension
		// modules -- see the csproj's android ItemGroup comment, including the one
		// significant difference from iOS: this extracts to the app's own writable storage
		// and dlopen's from there, which Android 10+'s W^X enforcement may or may not
		// permit. Untested (see that comment for why) -- this is the straightforward port
		// of the iOS fix, not a confirmed-working one.
		try
		{
			ExtractAndroidLibDynloadIfNeeded();
		}
		catch (Exception ex)
		{
			extractionFailure ??= ex;
		}
#endif

		var app = builder.Build();

		// Phase 2/3 verification: resolve the singleton (which calls Py_Initialize) right
		// here, eagerly, instead of waiting for MainPage to be shown, and surface the result
		// on the console. Same cheap check Phase 0's console app does
		// (IPythonEnvironment.Version reads Py_GetVersion()) -- run here to prove the same
		// locator/native-asset resolution also works from inside a packaged app, not just a
		// plain console EXE's flat output folder.
		// Also written to a plain file: a packaged GUI app's stdout isn't reliably observable
		// from outside it on any of these platforms (confirmed by direct reproduction for Mac
		// Catalyst). Console.WriteLine alone isn't a reliable way to observe this smoke test's
		// result.
		string resultLogPath = Path.Combine(GetWritableDataDirectory(), "smoketest-result.log");
		try
		{
			if (extractionFailure is not null)
			{
				throw extractionFailure;
			}

			var env = app.Services.GetRequiredService<IPythonEnvironment>();
			// Call csnakes_demo.py here too, not just read env.Version: MainPage.xaml.cs
			// makes this exact same call again for the on-screen label, but this is the
			// result the log file records, and a prior version logged "OK" based on
			// Py_GetVersion() alone, before the real Python call ever ran -- a failure
			// there surfaced only as an unhandled exception in MainPage's constructor,
			// with the log still claiming success. The full exception now remains
			// available in the initialization result.
			string greeting = env.CsnakesDemo().HelloFromPython("MAUI");
			string message = $"OK: CPython runtime initialized inside MAUI app bundle. Py_GetVersion() = {env.Version}. {greeting}";
			Console.WriteLine(message);
			PythonSmokeTestResult = message;
			string? logFailure = TryWriteResultLog(resultLogPath, message);
			if (logFailure is not null)
			{
				PythonSmokeTestResult += Environment.NewLine + logFailure;
				Console.Error.WriteLine(logFailure);
			}
		}
		catch (Exception ex)
		{
			string message = $"FAILED: {ex}";
			PythonSmokeTestResult = message;
			Console.Error.WriteLine(message);
			string? logFailure = TryWriteResultLog(resultLogPath, message);
			if (logFailure is not null)
			{
				PythonSmokeTestResult += Environment.NewLine + logFailure;
				Console.Error.WriteLine(logFailure);
			}
		}

		return app;
	}

	private static string? TryWriteResultLog(string path, string message)
	{
		try
		{
			File.WriteAllText(path, message + Environment.NewLine);
			return null;
		}
		catch (Exception ex)
		{
			return $"Could not write the result log '{path}': {ex}";
		}
	}

	// Each sandboxed platform's locator resolves Environment.SpecialFolder.LocalApplicationData
	// to its own app-container path, invisible from outside the app (confirmed by direct
	// reproduction for Mac Catalyst: the real path turned out to be under
	// ~/Library/Containers/<bundle-id>/Data/Documents/, not the plain
	// ~/Library/Application Support/ a desktop build would use) -- this just delegates to
	// whichever locator's own directory helper matches the active platform, so there is one
	// path everyone (the extraction code here, the result log above, and the locator itself)
	// agrees on.
	private static string GetWritableDataDirectory()
	{
#if MACCATALYST
		return CPythonRuntimeLocator.MacCatalystWritableDataDirectory();
#elif ANDROID
		return AndroidCPythonRuntimeLocator.AndroidWritableDataDirectory();
#elif IOS
		return IosCPythonRuntimeLocator.IosWritableDataDirectory();
#else
		string dir = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"HolisticWare.Core.Data.Science.Python.Runtime.CPython");
		Directory.CreateDirectory(dir);
		return dir;
#endif
	}

#if MACCATALYST || ANDROID || IOS
	private static void ExtractStdlibZipIfNeeded()
	{
		string destPath = Path.Combine(GetWritableDataDirectory(), "python314.zip");
		if (File.Exists(destPath))
		{
			return;
		}

		using var assetStream = Microsoft.Maui.Storage.FileSystem.Current.OpenAppPackageFileAsync("python314.zip").GetAwaiter().GetResult();
		using var destStream = File.Create(destPath);
		assetStream.CopyTo(destStream);
	}
#endif

#if MACCATALYST
	private static void ExtractMacCatalystLibDynloadIfNeeded()
	{
		string destDir = Path.Combine(GetWritableDataDirectory(), "lib-dynload");
		if (Directory.Exists(destDir) && Directory.EnumerateFileSystemEntries(destDir).Any())
		{
			return;
		}

		Directory.CreateDirectory(destDir);
		using var assetStream = Microsoft.Maui.Storage.FileSystem.Current.OpenAppPackageFileAsync("lib-dynload-maccatalyst.zip").GetAwaiter().GetResult();
		using var archive = new ZipArchive(assetStream, ZipArchiveMode.Read);
		archive.ExtractToDirectory(destDir, overwriteFiles: true);
	}
#endif

#if IOS
	private static void ExtractIosLibDynloadIfNeeded()
	{
		string destDir = Path.Combine(GetWritableDataDirectory(), "lib-dynload");
		if (Directory.Exists(destDir) && Directory.EnumerateFileSystemEntries(destDir).Any())
		{
			return;
		}

		Directory.CreateDirectory(destDir);
		using var assetStream = Microsoft.Maui.Storage.FileSystem.Current.OpenAppPackageFileAsync("lib-dynload-ios.zip").GetAwaiter().GetResult();
		using var archive = new ZipArchive(assetStream, ZipArchiveMode.Read);
		archive.ExtractToDirectory(destDir, overwriteFiles: true);
	}
#endif

#if ANDROID
	private static void ExtractAndroidLibDynloadIfNeeded()
	{
		string destDir = Path.Combine(GetWritableDataDirectory(), "lib-dynload");
		if (Directory.Exists(destDir) && Directory.EnumerateFileSystemEntries(destDir).Any())
		{
			return;
		}

		// Four ABI-specific zips ship in the APK (see the csproj's android ItemGroup) since,
		// unlike Apple's lipo/xcframework slicing into one binary, Android has no equivalent
		// way to make a single asset self-select its own architecture -- this does that
		// selection in code instead, the same way AndroidCPythonRuntimeLocator's own
		// NativeLibraryDir already implicitly matches whatever ABI the OS actually installed.
		string abiSuffix = RuntimeInformation.ProcessArchitecture switch
		{
			Architecture.Arm64 => "arm64",
			Architecture.Arm => "arm",
			Architecture.X64 => "x64",
			Architecture.X86 => "x86",
			var other => throw new PlatformNotSupportedException($"Unsupported Android ABI: '{other}'."),
		};

		Directory.CreateDirectory(destDir);
		using var assetStream = Microsoft.Maui.Storage.FileSystem.Current.OpenAppPackageFileAsync($"lib-dynload-android-{abiSuffix}.zip").GetAwaiter().GetResult();
		using var archive = new ZipArchive(assetStream, ZipArchiveMode.Read);
		archive.ExtractToDirectory(destDir, overwriteFiles: true);
	}
#endif
}
