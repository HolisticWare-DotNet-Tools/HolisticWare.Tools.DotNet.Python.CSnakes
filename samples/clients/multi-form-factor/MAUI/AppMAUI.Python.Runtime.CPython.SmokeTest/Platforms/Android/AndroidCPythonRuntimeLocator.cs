using CSnakes.Runtime;
using CSnakes.Runtime.Locators;

namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

// Lives here, not in the shared HolisticWare.Core.Data.Science.Python.Runtime.CPython project,
// because Android.App.Application is only available once a project targets net*-android --
// see this csproj's TargetFrameworks comment for why the shared desktop project isn't
// multi-targeted to pull this in instead.
public sealed class AndroidCPythonRuntimeLocator : PythonLocator
{
    protected override Version Version { get; } = ServiceCollectionExtensions.ParsePythonVersion("3.14");

    public override PythonLocationMetadata LocatePython()
    {
        // The directory .NET for Android's package manager extracted this app's
        // AndroidNativeLibrary items into at install time (see the csproj's android
        // ItemGroup) -- not a path this code controls or predicts itself.
        string nativeLibDir = global::Android.App.Application.Context.ApplicationInfo!.NativeLibraryDir!;
        string libPath = Path.Combine(nativeLibDir, "libpython3.14.so");

        if (!File.Exists(libPath))
        {
            throw new FileNotFoundException(
                $"CPython native runtime not staged for Android. Expected '{libPath}'. " +
                "See this project's csproj (android ItemGroup).", libPath);
        }

        // PythonPath: the borrowed pure-Python stdlib zip plus the extracted lib-dynload
        // directory (the real compiled .so's this repo's own Android build already
        // produces per ABI, just never staged -- see MauiProgram.cs's
        // ExtractAndroidLibDynloadIfNeeded and the csproj's android ItemGroup).
        string stdlibZip = Path.Combine(AndroidWritableDataDirectory(), "python314.zip");
        string libDynload = Path.Combine(AndroidWritableDataDirectory(), "lib-dynload");

        if (!File.Exists(stdlibZip))
        {
            throw new FileNotFoundException(
                $"CPython standard-library ZIP not staged for Android. Expected '{stdlibZip}'. " +
                "MauiProgram.ExtractStdlibZipIfNeeded() should have copied it here before this " +
                "locator runs.", stdlibZip);
        }

        string pythonPath = stdlibZip + Path.PathSeparator + libDynload;

        return new PythonLocationMetadata(
            Folder: nativeLibDir,
            Version: Version,
            LibPythonPath: libPath,
            PythonPath: pythonPath,
            PythonBinaryPath: string.Empty,
            Debug: false);
    }

    // Public: MauiProgram.cs's extraction code needs this exact path to write the stdlib
    // zip to before LocatePython() looks for it there.
    public static string AndroidWritableDataDirectory()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HolisticWare.Core.Data.Science.Python.Runtime.CPython");
        Directory.CreateDirectory(dir);
        return dir;
    }
}
