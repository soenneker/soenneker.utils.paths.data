using System;
using System.IO;
using Soenneker.Utils.Runtime;

namespace Soenneker.Utils.Paths.Data;

/// <summary>
/// Resolves application data locations without creating directories or probing write access.
/// </summary>
public static class DataPathResolver
{
    /// <summary>
    /// Returns the conventional Fly.io data path, or <see langword="null"/> outside Fly.io.
    /// This does not check the filesystem or apply the DATA_DIR override.
    /// </summary>
    public static string? GetFlyDataDirectory() => RuntimeUtil.IsFlyMachine() || RuntimeUtil.IsFlyIo() ? "/app/App_Data" : null;

    internal static string Resolve()
    {
        string? configured = Environment.GetEnvironmentVariable("DATA_DIR");
        if (!string.IsNullOrWhiteSpace(configured))
            return configured;

        if (GetFlyDataDirectory() is string flyData && Directory.Exists(flyData))
            return flyData;

        if (RuntimeUtil.IsAzureAppService)
        {
            if (!OperatingSystem.IsWindows())
                return "/home/data";

            string? home = Environment.GetEnvironmentVariable("HOME");
            return Path.Combine(string.IsNullOrWhiteSpace(home) ? @"D:\home" : home, "data");
        }

        return Path.Combine(AppContext.BaseDirectory, "App_Data");
    }
}
