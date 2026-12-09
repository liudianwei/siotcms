namespace Syc.ScriptExecuter.Services;

public class ExecuteInfo : IDisposable
{
    private readonly ExecuteHost host;
    private readonly ScriptInfoManager scriptInfoManager;
    private Task<object?>? task;
    private readonly ExecuteExportInfo exportInfo;

    public string Id => exportInfo.Trace;
    public object Locker { get; } = new();
    public Task<object?>? Task => task;
    public ScriptEngine ScriptEngine { get; }
    public DiscoverService DiscoverService { get; }

    public ExecuteInfo(
        string script,
        DateTime startTime,
        ScriptEngine scriptEngine,
        DiscoverService discoverService,
        string? projectId,
        ScriptInfoManager scriptInfoManager,
        string[]? arguments = null,
        string[]? packageSources = null,
        string? scriptId = null)
    {
        ScriptEngine = scriptEngine;
        DiscoverService = discoverService;
        this.scriptInfoManager = scriptInfoManager;
        exportInfo = new ExecuteExportInfo(script, arguments ?? Array.Empty<string>(), startTime, projectId)
        {
            PackageSources = packageSources ?? Array.Empty<string>(),
            ScriptId = scriptId
        };
        host = new ExecuteHost(this, scriptInfoManager);
    }

    public bool Run()
    {
        lock (Locker)
        {
            if (exportInfo.State == ExecuteState.Started)
            {
                return false;
            }

            exportInfo.State = ExecuteState.Started;
            task = System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    var result = await ScriptEngine.ExecuteScript(exportInfo.Script, exportInfo, host);
                    exportInfo.Result = result;
                    exportInfo.State = ExecuteState.Complated;
                    return result;
                }
                catch (Exception ex)
                {
                    exportInfo.Exception = ex.ToString();
                    exportInfo.State = ex.GetType().Name.Contains("CompilationError")
                        ? ExecuteState.CompileFail
                        : ExecuteState.Exception;
                    return null;
                }
                finally
                {
                    scriptInfoManager.RaiseCollectorOperated(
                        this,
                        new CollectorOperatedEventArgs(
                            CollectorFileTypes.Info,
                            string.Empty,
                            DateTime.Now,
                            Array.Empty<LogBody>(),
                            exportInfo)
                        {
                            ProjectId = exportInfo.ProjectId,
                            ScriptId = exportInfo.ScriptId
                        });
                }
            });

            return true;
        }
    }

    public ExecuteExportInfo AsExport() => exportInfo;

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}
