using System;
using Autofac;
using Structing;
using Structing.Core;

namespace SYC.Plugin;

public abstract class PluginEntry : AutoModuleEntry, IPluginEntry, IModuleEntry, IModuleReady, IModuleRegister
{
	public virtual void ConfigureContainer(ContainerBuilder builder)
	{
	}

	public virtual IPluginInfo GetPluginInfo(IServiceProvider provider)
	{
		return PluginInfo.FromInfoFile();
	}
}
