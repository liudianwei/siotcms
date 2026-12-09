using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Syc.ScriptExecuter.Service;

namespace Syc.ScriptExecuter.Services;

public class ExecuteHost
{
    private readonly SemaphoreSlim executeLock = new(1, 1);
    private readonly ScriptInfoManager scriptInfoManager;

    public ExecuteInfo ExecuteInfo { get; }
    public DiscoverService DiscoverService { get; }

    public ExecuteHost(ExecuteInfo executeInfo, ScriptInfoManager scriptInfoManager)
    {
        ExecuteInfo = executeInfo;
        DiscoverService = executeInfo.DiscoverService;
        this.scriptInfoManager = scriptInfoManager;
    }

    public string[] Execute(string @namespace, string method, params string[] args)
    {
        executeLock.Wait();
        try
        {
            var client = DiscoverService.Executing
                ?? throw new InvalidOperationException("CMS gRPC Executing client is not connected.");

            var request = new ExecutingRequest
            {
                Id = Guid.NewGuid().ToString("N"),
                Namespace = @namespace,
                Method = method,
                Args = JsonConvert.SerializeObject(args)
            };

            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(1));
            var headers = new Grpc.Core.Metadata();
            var projectId = ExecuteInfo.AsExport().ProjectId;
            if (!string.IsNullOrEmpty(projectId))
            {
                headers.Add("X-Project", projectId);
            }

            try
            {
                var response = client.Execute(request, headers, cancellationToken: cts.Token);
                if (response.Result is null)
                {
                    return Array.Empty<string>();
                }
                return JsonConvert.DeserializeObject<string[]>(response.Result) ?? new[] { response.Result };
            }
            catch (OperationCanceledException)
            {
                throw new TimeoutException("调用超时，已取消执行");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"调用{@namespace}.{method}失败：{ex.Message}", ex);
            }
        }
        finally
        {
            executeLock.Release();
        }
    }

    public string? GetProjectId() => ExecuteInfo.AsExport().ProjectId;

    public void Log(LogLevel level, string message)
    {
        var now = DateTime.Now;
        var body = new LogBody(level, now, message);
        var export = ExecuteInfo.AsExport();
        scriptInfoManager.RaiseCollectorOperated(
            this,
            new CollectorOperatedEventArgs(
                CollectorFileTypes.Log,
                body.ToCsv(),
                now,
                new[] { body },
                export)
            {
                ProjectId = export.ProjectId,
                ScriptId = export.ScriptId
            });
    }

    public void Info(object? data) => Log(LogLevel.Information, JsonConvert.SerializeObject(data));
    public void Warn(object? data) => Log(LogLevel.Warning, JsonConvert.SerializeObject(data));
    public void Error(object? data) => Log(LogLevel.Error, JsonConvert.SerializeObject(data));
    public void Debug(object? data) => Log(LogLevel.Debug, JsonConvert.SerializeObject(data));
    public void Critical(object? data) => Log(LogLevel.Critical, JsonConvert.SerializeObject(data));
    public void Trace(object? data) => Log(LogLevel.Trace, JsonConvert.SerializeObject(data));
}
