using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Extensions.Logging;
using NuGet.Common;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;
using Syc.ScriptExecuter;
using Syc.ScriptExecuter.Services;
using INuGetLogger = NuGet.Common.ILogger;

public class ScriptEngine
{
    public static readonly string PackagesFolder;
    private readonly LruCache<string, Script<object>> compileCache;
    private readonly object locker = new();
    private static readonly NuGetFramework NetCurrent;

    public ILogger<ScriptEngine> Logger { get; }
    public ScriptInfoManager ScriptInfoManager { get; }

    static ScriptEngine()
    {
        PackagesFolder = Path.Combine(AppContext.BaseDirectory, "packages");
        var tfm = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName ?? ".NETCoreApp,Version=v6.0";
        NetCurrent = NuGetFramework.ParseFrameworkName(tfm, DefaultFrameworkNameProvider.Instance);
    }

    public ScriptEngine(int cacheSize, ILogger<ScriptEngine> logger, ScriptInfoManager scriptInfoManager)
    {
        compileCache = new LruCache<string, Script<object>>(cacheSize);
        Logger = logger;
        ScriptInfoManager = scriptInfoManager;
    }

    public async Task<Script<object>> CompileScriptAsync(
        string script,
        ExecuteExportInfo info,
        ExecuteHost host,
        Func<string, string>? preprocess = null,
        bool useCache = true)
    {
        if (useCache && compileCache.TryGetValue(script, out var cached))
        {
            return cached;
        }

        var imports = ExtractNuGetReferences(script);
        var refs = await RestoreAndLoadNuGetPackages(imports, info);
        var cleanScript = RemoveNuGetReferences(script);
        if (preprocess is not null)
        {
            cleanScript = preprocess(cleanScript);
        }

        var options = ScriptOptions.Default
            .AddImports(
                "System",
                "System.IO",
                "System.Collections.Generic",
                "System.Linq",
                "System.Text",
                "System.Threading.Tasks",
                "System.Text.Json")
            .AddReferences(refs)
            .AddReferences(typeof(ExecuteHost).Assembly);

        var compiled = CSharpScript.Create<object>(cleanScript, options, typeof(ExecuteHost));
        var diagnostics = compiled.Compile();
        if (diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
        {
            throw new CompilationErrorException("Compilation failed", diagnostics);
        }

        if (useCache)
        {
            compileCache.AddOrUpdate(script, compiled);
        }

        return compiled;
    }

    public async Task<object?> ExecuteScript(string script, ExecuteExportInfo info, object? globals)
    {
        var host = globals as ExecuteHost ?? throw new ArgumentNullException(nameof(globals));
        var compiled = await CompileScriptAsync(script, info, host);
        var state = await compiled.RunAsync(host);
        return state.ReturnValue;
    }

    public static List<NugetImport> ExtractNuGetReferences(string script)
    {
        var result = new List<NugetImport>();
        foreach (var rawLine in script.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
        {
            var span = rawLine.AsSpan().Trim();
            if (!span.StartsWith("#r"))
            {
                continue;
            }

            var start = span.IndexOf("\"nuget:");
            if (start < 0)
            {
                continue;
            }

            var end = span.LastIndexOf('"');
            if (end <= start)
            {
                continue;
            }

            var spec = span.Slice(start + 7, end - (start + 7)).Trim();
            var comma = spec.IndexOf(',');
            if (comma > 0)
            {
                var name = spec.Slice(0, comma).Trim().ToString();
                var version = spec.Slice(comma + 1).Trim().ToString();
                result.Add(new NugetImport(name, version));
            }
            else
            {
                result.Add(new NugetImport(spec.ToString(), "latest"));
            }
        }
        return result;
    }

    public static string RemoveNuGetReferences(string script)
    {
        var lines = script.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
            .Where(l => !l.TrimStart().StartsWith("#r \"nuget:"));
        return string.Join(Environment.NewLine, lines);
    }

    public async Task<Assembly[]> RestoreAndLoadNuGetPackages(List<NugetImport> imports, ExecuteExportInfo info)
    {
        if (imports.Count == 0)
        {
            return Array.Empty<Assembly>();
        }

        Directory.CreateDirectory(PackagesFolder);
        var assemblies = new List<Assembly>();
        var cache = new SourceCacheContext();
        var sources = info.PackageSources.Count > 0
            ? info.PackageSources
            : new[] { "https://api.nuget.org/v3/index.json" };

        foreach (var import in imports)
        {
            var loaded = await RestoreSinglePackageAsync(import, sources, cache);
            assemblies.AddRange(loaded);
        }

        return assemblies.ToArray();
    }

    private async Task<List<Assembly>> RestoreSinglePackageAsync(
        NugetImport import,
        IReadOnlyList<string> sources,
        SourceCacheContext cache)
    {
        var logger = NullLogger.Instance;
        NuGetVersion? targetVersion = null;
        if (!string.Equals(import.Version, "latest", StringComparison.OrdinalIgnoreCase))
        {
            NuGetVersion.TryParse(import.Version, out targetVersion);
        }

        foreach (var sourceUrl in sources)
        {
            try
            {
                var repo = Repository.Factory.GetCoreV3(sourceUrl);
                var resource = await repo.GetResourceAsync<FindPackageByIdResource>();
                if (targetVersion is null)
                {
                    var versions = await resource.GetAllVersionsAsync(import.Name, cache, logger, CancellationToken.None);
                    targetVersion = versions.OrderByDescending(v => v).FirstOrDefault();
                }

                if (targetVersion is null)
                {
                    continue;
                }

                var pkgDir = Path.Combine(PackagesFolder, import.Name, targetVersion.ToNormalizedString());
                if (!Directory.Exists(pkgDir))
                {
                    Directory.CreateDirectory(pkgDir);
                    var nupkgPath = Path.Combine(pkgDir, $"{import.Name}.{targetVersion}.nupkg");
                    await using (var fs = File.Create(nupkgPath))
                    {
                        var ok = await resource.CopyNupkgToStreamAsync(import.Name, targetVersion, fs, cache, logger, CancellationToken.None);
                        if (!ok)
                        {
                            Logger.LogWarning("Download {Name} ({Version}) failed: not found at {Source}", import.Name, targetVersion, sourceUrl);
                            continue;
                        }
                    }

                    using var archive = new PackageArchiveReader(nupkgPath);
                    var reducer = new FrameworkReducer();
                    return ExtractPackageReferences(pkgDir, archive, reducer, NetCurrent);
                }

                return Directory.GetFiles(pkgDir, "*.dll", SearchOption.AllDirectories)
                    .Select(Assembly.LoadFrom)
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Download {Name} ({Version}) failed: {Message}", import.Name, import.Version, ex.Message);
            }
        }

        return new List<Assembly>();
    }

    private List<Assembly> ExtractPackageReferences(
        string pkgDir,
        PackageArchiveReader reader,
        FrameworkReducer reducer,
        NuGetFramework targetFramework)
    {
        var assemblies = new List<Assembly>();
        var libItems = reader.GetLibItems().ToList();
        var nearest = reducer.GetNearest(targetFramework, libItems.Select(x => x.TargetFramework));
        if (nearest is not null)
        {
            var group = libItems.FirstOrDefault(x => x.TargetFramework == nearest);
            if (group is not null)
            {
                foreach (var item in group.Items.Where(i => i.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)))
                {
                    var dest = Path.Combine(pkgDir, Path.GetFileName(item));
                    reader.ExtractFile(item, dest, NullLogger.Instance);
                    Logger.LogDebug("Load: {Path}", dest);
                    assemblies.Add(Assembly.LoadFrom(dest));
                }
            }
        }

        return assemblies;
    }

    private static string GetOsType()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return "win";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return "linux";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) return "osx";
        return "unix";
    }

    private static string GetOsIdentifier()
    {
        var arch = RuntimeInformation.OSArchitecture.ToString().ToLowerInvariant();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return $"win-{arch}";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) return $"linux-{arch}";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) return $"osx-{arch}";
        return arch;
    }
}
