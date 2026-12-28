using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Utils.Paths.Data.Abstract;

/// <summary>
/// Resolves writable application data paths. Each instance caches its first successful resolution.
/// </summary>
public interface IDataPathUtil
{
    /// <summary>
    /// Creates and checks the data directory, then returns its absolute path.
    /// A nonblank DATA_DIR takes precedence over Fly.io, Azure App Service and local defaults.
    /// </summary>
    ValueTask<string> Get(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an absolute path for a relative file name under the data directory.
    /// Neither the file nor its intermediate directories are created.
    /// </summary>
    /// <exception cref="System.ArgumentException">The name is blank, rooted, or resolves outside the directory or to the directory itself.</exception>
    ValueTask<string> GetDataFilePath(string fileName, CancellationToken cancellationToken = default);
}
