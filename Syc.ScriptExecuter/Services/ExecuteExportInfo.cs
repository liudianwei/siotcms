using System.Diagnostics;

namespace Syc.ScriptExecuter.Services;

public class ExecuteExportInfo
{
    private string? exception;
    private ExecuteState state;
    private DateTime? endTime;
    private object? result;
    private TimeSpan? compileUse;
    private readonly Stopwatch stopwatch = new();
    private string? compileMsg;

    public string[] Arguments { get; }
    public string Trace { get; set; }
    public string Script { get; }
    public string? CompileMsg
    {
        get => compileMsg;
        internal set => compileMsg = value;
    }
    public DateTime StartTime { get; }
    public DateTime? EndTime
    {
        get => endTime;
        internal set => endTime = value;
    }
    public TimeSpan? CompileUse
    {
        get => compileUse;
        internal set => compileUse = value;
    }
    public TimeSpan? RunningTime => stopwatch.IsRunning ? stopwatch.Elapsed : (endTime.HasValue ? endTime.Value - StartTime : null);

    public ExecuteState State
    {
        get => state;
        set
        {
            if (state != value)
            {
                state = value;
                if (value == ExecuteState.Started)
                {
                    stopwatch.Restart();
                }
                else if (value is ExecuteState.Complated or ExecuteState.Exception or ExecuteState.Cancel or ExecuteState.CompileFail)
                {
                    stopwatch.Stop();
                    endTime ??= DateTime.Now;
                }
                StateChanged?.Invoke(value);
            }
        }
    }

    public string? Exception
    {
        get => exception;
        internal set => exception = value;
    }

    public IReadOnlyList<string> PackageSources { get; internal set; } = Array.Empty<string>();
    public string? ProjectId { get; internal set; }
    public string? ScriptId { get; set; }
    public object? Result
    {
        get => result;
        internal set => result = value;
    }

    public event Action<ExecuteState>? StateChanged;

    public ExecuteExportInfo(string script, string[] arguments, DateTime startTime, string? projectId)
    {
        Script = script;
        Arguments = arguments;
        StartTime = startTime;
        ProjectId = projectId;
        Trace = Guid.NewGuid().ToString("N");
    }
}
