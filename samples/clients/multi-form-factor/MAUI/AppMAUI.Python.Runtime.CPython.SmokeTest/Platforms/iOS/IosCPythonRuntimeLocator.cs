using CSnakes.Runtime;
using CSnakes.Runtime.Locators;
using Foundation;

namespace AppMAUI.Python.Runtime.CPython.SmokeTest;

// Lives here, not in the shared HolisticWare.Core.Data.Science.Python.Runtime.CPython project,
// because Foundation.NSBundle is only available once a project targets net*-ios -- see this
// csproj's TargetFrameworks comment for why the shared desktop project isn't multi-targeted
// to pull this in instead.
public sealed class IosCPythonRuntimeLocator : PythonLocator
{
    protected override Version Version { get; } = ServiceCollectionExtensions.ParsePythonVersion("3.14");

    public override PythonLocationMetadata LocatePython()
    {
        // Embedded frameworks (the csproj's NativeReference Kind="Framework" item) land
        // under <AppBundle>/Frameworks/<Name>.framework/ at build time.
        string frameworkDir = Path.Combine(NSBundle.MainBundle.BundlePath, "Frameworks", "Python.framework");
        string libPath = Path.Combine(frameworkDir, "Python");

        if (!File.Exists(libPath))
        {
            throw new FileNotFoundException(
                $"CPython native runtime not staged for iOS. Expected '{libPath}'. " +
                "See this project's csproj (ios ItemGroup).", libPath);
        }

        // No stdlib ships inside Python.xcframework itself (see the csproj comment) --
        // PythonPath points at the borrowed pure-Python stdlib zip plus the extracted
        // lib-dynload directory (the actual compiled .so's this repo's own iOS build
        // already produced, just never staged -- see MauiProgram.cs's
        // ExtractIosLibDynloadIfNeeded and the csproj's ios ItemGroup).
        string stdlibZip = Path.Combine(IosWritableDataDirectory(), "python314.zip");
        string libDynload = Path.Combine(IosWritableDataDirectory(), "lib-dynload");

        if (!File.Exists(stdlibZip))
        {
            throw new FileNotFoundException(
                $"CPython standard-library ZIP not staged for iOS. Expected '{stdlibZip}'. " +
                "MauiProgram.ExtractStdlibZipIfNeeded() should have copied it here before this " +
                "locator runs.", stdlibZip);
        }

        string pythonPath = stdlibZip + Path.PathSeparator + libDynload;

        return new PythonLocationMetadata(
            Folder: frameworkDir,
            Version: Version,
            LibPythonPath: libPath,
            PythonPath: pythonPath,
            PythonBinaryPath: string.Empty,
            Debug: false);
    }

    // Public: MauiProgram.cs's extraction code needs this exact path to write the stdlib
    // zip to before LocatePython() looks for it there.
    public static string IosWritableDataDirectory()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HolisticWare.Core.Data.Science.Python.Runtime.CPython");
        Directory.CreateDirectory(dir);
        return dir;
    }
}
