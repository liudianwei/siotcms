using System.Collections;
using System.Collections.Generic;
using Structing.Core;

namespace SYC.Plugin;

public interface IPluginInfo : IModuleInfo, IReadOnlyDictionary<string, object>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
{
}
