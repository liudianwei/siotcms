using System.Collections.Concurrent;

namespace CMS.Plugin.RuntimeVariable;

public class SetVariableLogStorage : ConcurrentQueue<SetVariableLogPair>
{
}
