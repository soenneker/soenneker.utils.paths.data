[![](https://img.shields.io/nuget/v/soenneker.utils.paths.data.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.utils.paths.data/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.utils.paths.data/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.utils.paths.data/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.utils.paths.data.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.utils.paths.data/)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Utils.Paths.Data
### Resolves writable application data paths for local, Azure App Service, and Fly.io deployments.

## Installation

```
dotnet add package Soenneker.Utils.Paths.Data
```

## Usage

Register with `services.AddDataPathUtilAsSingleton()` or `services.AddDataPathUtilAsScoped()`
from `Soenneker.Utils.Paths.Data.Registrars`. Inject `IDataPathUtil` from `Soenneker.Utils.Paths.Data.Abstract`.

```csharp
string root = await dataPathUtil.Get(cancellationToken);
string path = await dataPathUtil.GetDataFilePath("flywheel.json", cancellationToken);
```

## Resolution order

1. A nonblank `DATA_DIR`. Relative overrides resolve against the current working directory.
2. An existing `/app/App_Data` on Fly.io.
3. Azure App Service uses `/home/data` on Linux and `%HOME%\data` on Windows, with `D:\home` as the Windows home fallback.
4. `App_Data` under `AppContext.BaseDirectory`.

The first successful lookup creates the root if needed, checks write access with a temporary file,
and caches the absolute path per instance. Failures propagate so callers can fix the selected
location and retry. File lookup accepts relative paths, leaves nested directories and files
uncreated, and checks normalized paths lexically. It does not resolve symbolic links.

For persistence, mount a Fly Volume at `/app/App_Data` or point `DATA_DIR` to a mounted location.
A directory alone does not establish persistence. For example, an app running from `/app` can
create the same directory on ephemeral storage through the local fallback. On Azure Linux custom
containers, enable App Service storage or configure a mounted path.
