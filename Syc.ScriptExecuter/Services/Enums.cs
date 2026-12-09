using Microsoft.Extensions.Logging;

namespace Syc.ScriptExecuter.Services;

public enum CollectorFileTypes
{
    Info = 0,
    Log = 1
}

public enum ExecuteState
{
    Ready = 0,
    Started = 1,
    Exception = 2,
    Complated = 3,
    Cancel = 4,
    CompileFail = 5
}

public interface IScriptUnit
{
    Task<object?> RunAsync(ExecuteInfo info, object? host);
}

public readonly struct LogBody
{
    public LogLevel Level { get; }
    public DateTime Time { get; }
    public string Message { get; }

    public LogBody(LogLevel level, DateTime time, string message)
    {
        Level = level;
        Time = time;
        Message = message;
    }

    public string ToCsv()
    {
        return $"{Level},\"{Time:yyyy-MM-dd HH:mm:ss.ffff}\",\"{Message}\"";
    }
}

public class ScriptLogItem
{
    public string? Sender { get; set; }
    public LogLevel LogLevel { get; set; }
    public string? Message { get; set; }
    public DateTime Time { get; set; }
}
