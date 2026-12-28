using System;
using System.IO;

namespace Soenneker.Utils.Paths.Data.Tests;

internal sealed class TemporaryDataDirectory : IDisposable
{
    private readonly string? _previous = Environment.GetEnvironmentVariable("DATA_DIR");
    public string Parent { get; } = Directory.CreateTempSubdirectory().FullName;
    public string Root => Path.Combine(Parent, "data");

    public TemporaryDataDirectory()
    {
        Environment.SetEnvironmentVariable("DATA_DIR", Root);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("DATA_DIR", _previous);
        Directory.Delete(Parent, true);
    }
}
