using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Structing.Core;

namespace SYC.Plugin;

public class PluginCollection : List<IPluginEntry>, IPluginEntry, IModuleEntry, IModuleReady, IModuleRegister
{
	public int Order
	{
		get
		{
			if (Count != 0)
			{
				return (int)this.Average((IPluginEntry x) => x.Order);
			}
			return 0;
		}
	}

	public PluginCollection()
	{
	}

	public PluginCollection(IEnumerable<IPluginEntry> collection)
		: base(collection)
	{
	}

	public PluginCollection(int capacity)
		: base(capacity)
	{
	}

	public IModuleInfo GetModuleInfo(IServiceProvider provider)
	{
		throw new NotSupportedException();
	}

	public IPluginInfo GetPluginInfo(IServiceProvider provider)
	{
		throw new NotSupportedException();
	}

	public Task AfterReadyAsync(IReadyContext context)
	{
		return ForEachAsync((IPluginEntry entry) => entry.AfterReadyAsync(context));
	}

	public Task BeforeReadyAsync(IReadyContext context)
	{
		return ForEachAsync((IPluginEntry entry) => entry.BeforeReadyAsync(context));
	}

	public Task ReadyAsync(IReadyContext context)
	{
		return ForEachAsync((IPluginEntry entry) => entry.ReadyAsync(context));
	}

	public void ReadyRegister(IRegisteContext context)
	{
		ForEach((IPluginEntry entry) =>
		{
			entry.ReadyRegister(context);
		});
	}

	public void Register(IRegisteContext context)
	{
		ForEach((IPluginEntry entry) =>
		{
			entry.Register(context);
		});
	}

	public void ConfigureContainer(ContainerBuilder builder)
	{
		ForEach((IPluginEntry entry) =>
		{
			entry.ConfigureContainer(builder);
		});
	}

	public Task StartAsync(IServiceProvider serviceProvider)
	{
		return ForEachAsync((IPluginEntry entry) => entry.StartAsync(serviceProvider));
	}

	public Task StopAsync(IServiceProvider serviceProvider)
	{
		return ForEachAsync((IPluginEntry entry) => entry.StopAsync(serviceProvider));
	}

	private async Task ForEachAsync(Func<IPluginEntry, Task> action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			IPluginEntry current = enumerator.Current;
			await action(current);
		}
	}
}
