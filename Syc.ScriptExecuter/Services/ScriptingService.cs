using System.Threading.Channels;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Syc.ScriptExecuter.Service;

namespace Syc.ScriptExecuter.Services;

public class ScriptingService : ScriptingExecuter.ScriptingExecuterBase
{
    private readonly ScriptInfoManager scriptInfoManager;

    public ScriptingService(ScriptInfoManager scriptInfoManager)
    {
        this.scriptInfoManager = scriptInfoManager;
    }

    private static MsgReponse Convert(CollectorOperatedEventArgs args)
    {
        var response = new MsgReponse
        {
            Data = args.Data ?? string.Empty,
            Mode = args.Type == CollectorFileTypes.Log ? GCollectorOperatorMode.Append : GCollectorOperatorMode.Set,
            Time = Timestamp.FromDateTime(args.Time.ToUniversalTime()),
            Type = (GCollectorFileTypes)(int)args.Type,
            TraceId = args.TraceId ?? string.Empty,
            ScriptId = args.ScriptId ?? string.Empty,
            ProjectId = args.ProjectId ?? string.Empty
        };

        foreach (var log in args.LogBodys)
        {
            response.LogBodys.Add(new GLogBody
            {
                Level = (MsgLevel)(int)log.Level,
                Time = Timestamp.FromDateTime(log.Time.ToUniversalTime()),
                Message = log.Message ?? string.Empty
            });
        }

        if (args.Info is not null)
        {
            var export = new Service.ExecuteExportInfo
            {
                Trace = args.Info.Trace ?? string.Empty,
                Script = args.Info.Script ?? string.Empty,
                StartTime = Timestamp.FromDateTime(args.Info.StartTime.ToUniversalTime()),
                State = (GExecuteState)Math.Min((int)args.Info.State, (int)GExecuteState.Cancel),
                Exception = args.Info.Exception ?? string.Empty,
                Result = args.Info.Result?.ToString() ?? string.Empty
            };
            export.Arguments.AddRange(args.Info.Arguments);
            export.PackageSources.AddRange(args.Info.PackageSources);
            if (args.Info.EndTime.HasValue)
            {
                export.EndTime = Timestamp.FromDateTime(args.Info.EndTime.Value.ToUniversalTime());
            }
            if (args.Info.RunningTime.HasValue)
            {
                export.RunningTime = Duration.FromTimeSpan(args.Info.RunningTime.Value);
            }
            response.Info = export;
        }

        return response;
    }

    public override async Task DataStream(
        MsgRequest request,
        IServerStreamWriter<MsgReponse> responseStream,
        ServerCallContext context)
    {
        var channel = Channel.CreateUnbounded<CollectorOperatedEventArgs>();
        scriptInfoManager.AddWriter(channel.Writer);
        try
        {
            await foreach (var item in channel.Reader.ReadAllAsync(context.CancellationToken))
            {
                if (item.TraceId == request.TraceId)
                {
                    await responseStream.WriteAsync(Convert(item), context.CancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            scriptInfoManager.RemoveWriter(channel.Writer);
        }
    }

    public override async Task AllDataStream(
        EmptyMsgRequest request,
        IServerStreamWriter<MsgReponse> responseStream,
        ServerCallContext context)
    {
        var channel = Channel.CreateUnbounded<CollectorOperatedEventArgs>();
        scriptInfoManager.AddWriter(channel.Writer);
        try
        {
            await foreach (var item in channel.Reader.ReadAllAsync(context.CancellationToken))
            {
                await responseStream.WriteAsync(Convert(item), context.CancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            scriptInfoManager.RemoveWriter(channel.Writer);
        }
    }
}
