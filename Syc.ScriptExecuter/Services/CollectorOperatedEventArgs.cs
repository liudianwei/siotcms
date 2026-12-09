namespace Syc.ScriptExecuter.Services;

public class CollectorOperatedEventArgs : EventArgs
{
    public CollectorFileTypes Type { get; }
    public string Data { get; }
    public string? ProjectId { get; set; }
    public string? ScriptId { get; set; }
    public string? TraceId => Info?.Trace;
    public ExecuteExportInfo? Info { get; }
    public IReadOnlyList<LogBody> LogBodys { get; }
    public DateTime Time { get; }

    public CollectorOperatedEventArgs(
        CollectorFileTypes type,
        string data,
        DateTime time,
        IReadOnlyList<LogBody> logBodys,
        ExecuteExportInfo? info)
    {
        Type = type;
        Data = data;
        Time = time;
        LogBodys = logBodys;
        Info = info;
    }
}
