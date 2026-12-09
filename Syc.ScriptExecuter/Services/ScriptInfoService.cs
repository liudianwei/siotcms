using System.Collections.Concurrent;
using System.Text.Json;
using Grpc.Core;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Extensions.Logging;
using Syc.ScriptExecuter.Service;

namespace Syc.ScriptExecuter.Services;

public class ScriptInfoService : ScriptInfo.ScriptInfoBase
{
    private static readonly JsonSerializerOptions options = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        IgnoreReadOnlyProperties = false
    };

    private readonly DiscoverService discoverService;
    private readonly ScriptInfoManager scriptInfoManager;
    private readonly ILogger<ScriptInfoService> logger;
    private readonly ScriptEngine scriptEngine;
    private readonly ConcurrentDictionary<string, ExecuteInfo> scripts = new();

    public ScriptInfoService(
        DiscoverService discoverService,
        ScriptInfoManager scriptInfoManager,
        ILogger<ScriptInfoService> logger,
        ScriptEngine scriptEngine)
    {
        this.discoverService = discoverService;
        this.scriptInfoManager = scriptInfoManager;
        this.logger = logger;
        this.scriptEngine = scriptEngine;
    }

    private static JsonResponse CreateResponse<T>(T data, bool succeed = true)
    {
        return new JsonResponse
        {
            Json = JsonSerializer.Serialize(data, options),
            Succeed = succeed
        };
    }

    public override Task<JsonResponse> GetList(EmptyRequest request, ServerCallContext context)
    {
        var list = scripts.Values.Select(x => x.AsExport()).ToList();
        return Task.FromResult(CreateResponse(list));
    }

    public override Task<JsonResponse> GetHistory(EmptyRequest request, ServerCallContext context)
    {
        var history = scripts.Values.Select(x => x.AsExport()).ToList();
        return Task.FromResult(CreateResponse(history));
    }

    public override Task<JsonResponse> GetInfo(GetInfoRequest request, ServerCallContext context)
    {
        if (scripts.TryGetValue(request.TraceId, out var info))
        {
            return Task.FromResult(CreateResponse(info.AsExport()));
        }
        return Task.FromResult(CreateResponse<object?>(null, false));
    }

    public override async Task<JsonResponse> Start(StartRequest request, ServerCallContext context)
    {
        if (!scripts.TryGetValue(request.TraceId, out var info))
        {
            return CreateResponse<object?>(null, false);
        }

        info.Run();
        if (request.Wait && info.Task is not null)
        {
            await info.Task;
        }
        return CreateResponse(info.AsExport());
    }

    public override async Task<JsonResponse> Create(CreateRequest request, ServerCallContext context)
    {
        var projectId = context.RequestHeaders.GetValue("X-Project");
        var info = new ExecuteInfo(
            request.Script,
            DateTime.Now,
            scriptEngine,
            discoverService,
            projectId,
            scriptInfoManager,
            request.Arguments.ToArray(),
            request.PackageSource.ToArray(),
            request.ScriptId);

        scripts[info.Id] = info;

        if (request.Run)
        {
            info.Run();
            if (request.Wait && info.Task is not null)
            {
                await info.Task;
            }
        }

        return CreateResponse(info.AsExport());
    }

    public override Task<JsonResponse> Log(LogRequest request, ServerCallContext context)
    {
        return Task.FromResult(CreateResponse(Array.Empty<ScriptLogItem>()));
    }

    private void HandleCompileException(CompilationErrorException ex)
    {
        var msg = string.Join(Environment.NewLine, ex.Diagnostics.Select(d => d.ToString()));
        logger.LogError(ex, "{Message}", msg);
    }
}
