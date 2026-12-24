using CSnakes.Runtime;
using Core.Data.Science.Python.Runtime.CPython;
using Microsoft.Extensions.DependencyInjection;

// Minimal end-to-end check for the packaging plan's Phase 0: resolve a real
// IPythonEnvironment against the binaries staged under runtimes/<rid>/native/ and make
// the cheapest possible real call into libpython (IPythonEnvironment.Version reads
// CPythonAPI.Py_GetVersion()). Resolving the singleton itself calls Py_Initialize, so a
// missing/broken native runtime or stdlib fails right here.
ServiceCollection services = new ServiceCollection();
services.AddHolisticWareCPythonRuntime();

using ServiceProvider provider = services.BuildServiceProvider();

try
{
    IPythonEnvironment env = provider.GetRequiredService<IPythonEnvironment>();
    Console.WriteLine
                (
                    $$$"""
                    OK: CPython runtime initialized. Py_GetVersion() = {env.Version}
                    """
                );

    /*
        csnakes_demo.py (picked up automatically by CSnakes' default-Python-item handling, no AdditionalFiles item
        needed) proves real Python bytecode executes, not just the C API version string above.
    */
    string greeting = env
                        // Filename
                        //  csnakes_demo.py
                        .CsnakesDemo()
                        // function
                        //  def hello_from_python(name: str) -> str:
                        .HelloFromPython("moljac");
    Console.WriteLine(greeting);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"FAILED: {ex.GetType().Name}: {ex.Message}");
    Console.Error.WriteLine(ex.ToString());
    Environment.Exit(1);
}
