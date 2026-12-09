using System.Reflection;

namespace SYC.Plugin;

public interface IPluginShared
{
	Assembly[]? GetSharedAssemblies();
}
