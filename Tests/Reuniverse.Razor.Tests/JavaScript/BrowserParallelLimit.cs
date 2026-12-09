using TUnit.Core.Interfaces;

namespace Reuniverse.Razor.Tests.JavaScript;

/// <summary>
/// How many browser tests run at once in one test process. Each of them holds a page with its own renderer process,
/// so without a limit TUnit would run four per CPU core and Chrome would take tens of gigabytes.
/// </summary>
public sealed class BrowserParallelLimit : IParallelLimit
{
    public int Limit => 4;
}
