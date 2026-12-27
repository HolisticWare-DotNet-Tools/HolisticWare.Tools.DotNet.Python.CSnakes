# HolisticWare.Tools.DotNet.Python.CSnakes

*   status

    *   currently samples only

        *   Console

        *   MAUI

    *   nugets ust be downloaded with script

        scripts/download-nuget-packages-from-google-drive.cs

*   purpose/mission

    *   C/C++ native PInvoke bindings of CPython for .NET including MAUI

        *   platforms/idioms/form-factors

            *   desktop

                *   MacOSX

                *   Linux

                *   Windows

            *   mobile

                *   Andorid

                *   iOS

    *   integration with CSnakes

        *   no Python installation necessary

    *   rapid prototyping and ecosystem widening with Python (AI, ML, Data Science)

        *   repo author's use cases

            *   ETL

            *   model conversions

            *   ...

    *   experimentation

        *   native builds in 4 profiles/flavors

            *   balanced

                ```
                -O2 -g
                ```

            *   debug

                ```
                -O0 -g` | `-debug`
                ```

            *   space optimized (size)

                ```
                -Os -ffunction-sections -fdata-sections
                ```

                *   for downloads/installation

            *   time optimized (speed)

                ```
                -O3 --with-lto=thin --enable-optimizations
                ```

                *   performance + minimal energy

        *   tradeoffs investigation

*   limitations

    *   nuget sizes

        https://github.com/NuGet/NuGetGallery/issues/9473#issuecomment-7847795965

        https://github.com/NuGet/NuGetGallery/issues/9473

*   todos

    *   AI slur cleanup

    *   infrastructure

        *   HolisticWare web

            *   neglected last 10 years

            *   from scratch - Blazor

        *   nuget server/feed installation

            *   https://github.com/HolisticWare-Infrastrucutre/BaGetter

                *   https://github.com/loic-sharma/BaGet

            *   https://www.nuget.org/packages/NuGet.Server/

            *   https://github.com/nuget/nugetgallery

    *   tests
    



*   https://github.com/HolisticWare-DotNet-Tools/HolisticWare.Tools.DotNet.Python.CSnakes.git


## Metrics

### Nuget Sizes

```
223M 27 Dec 10:07 HolisticWare.Core.Data.Science.Python.Runtime.CPython.0.0.1-alpha-20261227.nupkg
370M 27 Dec 10:08 HolisticWare.Core.Data.Science.Python.Runtime.CPython.Debug.0.0.1-alpha-20261227.nupkg
208M 27 Dec 10:07 HolisticWare.Core.Data.Science.Python.Runtime.CPython.Space.0.0.1-alpha-20261227.nupkg
303M 27 Dec 10:07 HolisticWare.Core.Data.Science.Python.Runtime.CPython.Time.0.0.1-alpha-20261227.nupkg
```

### Performance

WIP

## Building and running the samples

### 1. Download the CPython runtime packages (run once, from the repo root)

```bash
./scripts/download-nuget-packages-from-google-drive.cs \
            --output ./output
```

Useful flags: `--dry-run` (list files without downloading), `--force` (re-download even if
files exist), `-h` for help.

### 2. Console sample -- build and run

```bash
dotnet build \
    samples/clients/console/AppConsole.Python.Runtime.CPython.SmokeTest \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

dotnet run \
    --project \
        samples/clients/console/AppConsole.Python.Runtime.CPython.SmokeTest \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true --framework net11.0
```

This actually initializes CPython and calls real Python (`csnakes_demo.py`), printing a
greeting generated from Python running inside .NET.

### 3. MAUI sample -- build per platform

```bash
dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        \-f net11.0-android \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        -f net11.0-ios \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        -f net11.0-maccatalyst \
        -c Release -p:UsePackageReferenceModeForSamplesAndTests=true
```

`-p:UsePackageReferenceModeForSamplesAndTests=true` is required for every sample except MAUI
(which always uses a `PackageReference` by design); without it these projects try to
`ProjectReference` the private repo's `source/` tree, which this repo does not have.

To run instead of just build, each needs an attached target and uses the MAUI CLI `-t:Run`
target (confirmed to build and succeed; launching a visible window/app was not verifiable in
a headless CI-style shell, so test this on your own machine before relying on it):

```bash
# Mac Catalyst -- launches as a native app on this Mac
dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        -t:Run \
        -f net11.0-maccatalyst \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

# Android -- needs a running emulator or an attached device
dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        -t:Run \
        -f net11.0-android \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

# iOS -- needs a running simulator or an attached device
dotnet build \
    samples/clients/multi-form-factor/MAUI/AppMAUI.Python.Runtime.CPython.SmokeTest \
        -t:Run \
        -f net11.0-ios \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true
```

### 4. AvaloniaUI desktop samples -- build and run

```bash
dotnet build \
    samples/clients/multi-form-factor/AvaloniaUI/AppAvaloniaUI.Python.Runtime.CPython.SmokeTest \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

dotnet build \
        samples/clients/multi-form-factor/AvaloniaUI/AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true
```

```bash
dotnet run \
        --project samples/clients/multi-form-factor/AvaloniaUI/AppAvaloniaUI.Python.Runtime.CPython.SmokeTest \
        -c Release \
        -p:UsePackageReferenceModeForSamplesAndTests=true

dotnet run \
    --project samples/clients/multi-form-factor/AvaloniaUI/AppAvaloniaUI.MVVM.Python.Runtime.CPython.SmokeTest \
    -c Release \
    -p:UsePackageReferenceModeForSamplesAndTests=true
```

Confirmed: both launch and keep a real window process running (verified directly on this Mac).

