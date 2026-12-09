using System;
using Autofac;
using Structing.Core;

namespace SYC.Plugin;

public interface IPluginEntry : IModuleEntry, IModuleReady, IModuleRegister
{
	IPluginInfo GetPluginInfo(IServiceProvider provider);

	void ConfigureContainer(ContainerBuilder builder);
}
