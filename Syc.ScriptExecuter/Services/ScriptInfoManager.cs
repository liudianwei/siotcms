using System.Threading.Channels;

namespace Syc.ScriptExecuter.Services;

public class ScriptInfoManager
{
    private readonly List<ChannelWriter<CollectorOperatedEventArgs>> writers = new();

    public void RaiseCollectorOperated(object? sender, CollectorOperatedEventArgs args)
    {
        lock (writers)
        {
            foreach (var writer in writers)
            {
                writer.TryWrite(args);
            }
        }
    }

    public void AddWriter(ChannelWriter<CollectorOperatedEventArgs> writer)
    {
        lock (writers)
        {
            writers.Add(writer);
        }
    }

    public void RemoveWriter(ChannelWriter<CollectorOperatedEventArgs> writer)
    {
        lock (writers)
        {
            writers.Remove(writer);
        }
    }
}
