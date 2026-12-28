using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;
using Soenneker.Utils.Paths.Data.Abstract;

namespace Soenneker.Utils.Paths.Data.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
[NotInParallel]
public sealed class DataPathUtilTests(Host host) : HostedUnitTest(host)
{
    [Test]
    public async Task CreatesAndCachesRootWithoutCreatingTheRequestedFile()
    {
        using var temp = new TemporaryDataDirectory();
        IDataPathUtil util = Resolve<IDataPathUtil>(true);
        string path = await util.GetDataFilePath(Path.Combine("jobs", "queue.json"));
        Environment.SetEnvironmentVariable("DATA_DIR", temp.Parent);

        if (path != Path.Combine(temp.Root, "jobs", "queue.json") || await util.Get() != temp.Root ||
            !Directory.Exists(temp.Root) || Directory.GetFileSystemEntries(temp.Root).Length != 0)
            throw new InvalidOperationException("Unexpected path, cached directory or file creation.");
    }

    [Test]
    public async Task RejectsRootedPathsAndSiblingTraversal()
    {
        using var temp = new TemporaryDataDirectory();
        var util = new DataPathUtil();
        foreach (string name in new[] { "", ".", "..", temp.Root, "../data-other/file", "nested/../../file", "folder/" })
        {
            try
            {
                await util.GetDataFilePath(name);
                throw new InvalidOperationException($"Accepted invalid path '{name}'.");
            }
            catch (ArgumentException)
            {
            }
        }
    }

    [Test]
    public async Task FailedOverrideDoesNotRedirectOrPoisonCache()
    {
        using var temp = new TemporaryDataDirectory();
        var util = new DataPathUtil();
        File.WriteAllText(temp.Root, "occupied");
        try
        {
            await util.Get();
            throw new InvalidOperationException("Expected a directory creation failure.");
        }
        catch (IOException)
        {
        }

        File.Delete(temp.Root);
        if (await util.Get() != temp.Root)
            throw new InvalidOperationException("The corrected path should be retried.");
    }

    [Test]
    public async Task CancellationPreventsDirectoryCreation()
    {
        using var temp = new TemporaryDataDirectory();
        try
        {
            await new DataPathUtil().Get(new CancellationToken(true));
            throw new InvalidOperationException("Expected cancellation.");
        }
        catch (OperationCanceledException) when (!Directory.Exists(temp.Root))
        {
        }
    }
}
