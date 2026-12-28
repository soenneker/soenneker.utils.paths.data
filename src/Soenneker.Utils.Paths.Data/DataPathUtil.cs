using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Utils.Paths.Data.Abstract;

namespace Soenneker.Utils.Paths.Data;

public sealed class DataPathUtil : IDataPathUtil
{
    private string? _root;

    public ValueTask<string> Get(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(GetRoot());
    }

    public ValueTask<string> GetDataFilePath(string fileName, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        if (Path.IsPathRooted(fileName) || Path.GetFileName(fileName) is "" or "." or "..")
            throw new ArgumentException("Expected a relative file name.", nameof(fileName));

        string root = GetRoot();
        string path = Path.GetFullPath(fileName, root);
        StringComparison comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (path.Length <= root.Length || !path.StartsWith(root, comparison) ||
            (!Path.EndsInDirectorySeparator(root) && path[root.Length] != Path.DirectorySeparatorChar))
            throw new ArgumentException("The file must be inside the data directory.", nameof(fileName));

        return ValueTask.FromResult(path);
    }

    private string GetRoot() => Volatile.Read(ref _root) ?? Initialize();

    private string Initialize()
    {
        string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(DataPathResolver.Resolve()));
        Directory.CreateDirectory(root);

        // An existing directory can still be read-only. Check once before caching it.
        string probe = Path.Combine(root, Path.GetRandomFileName());
        File.OpenHandle(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, FileOptions.DeleteOnClose).Dispose();

        return Interlocked.CompareExchange(ref _root, root, null) ?? root;
    }
}
