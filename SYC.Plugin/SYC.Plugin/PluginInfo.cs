using System.Collections;
using System.Collections.Generic;
using Structing.Core;

namespace SYC.Plugin;

public class PluginInfo : ModuleInfo, IPluginInfo, IModuleInfo, IReadOnlyDictionary<string, object>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, IReadOnlyCollection<KeyValuePair<string, object>>
{
	public static IPluginInfo FromInfoFile()
	{
		return new PluginInfo { { "Name", null } };
	}
}
