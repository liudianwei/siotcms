using System;
using System.Collections.Concurrent;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Abstractions;

public class VariableDataCachePool : ConcurrentDictionary<string, IVariableDataCache>, IVariableDataCachePool, IDisposable
{
	public const string DefaultKey = "default";

	public IVariableDataCache Default { get; }

	public IServiceScope ServiceScope { get; }

	public VariableDataCachePool(IServiceScopeFactory serviceScopeFactory)
	{
		ServiceScope = serviceScopeFactory.CreateScope();
		Default = GetDataCacheDefault();
	}

	public void Dispose()
	{
		ServiceScope.Dispose();
	}

	public IVariableDataCache GetDataCache(string key)
	{
		return GetOrAdd(key, (string key2) => new VariableDataCache(key2, ServiceScope.ServiceProvider.GetRequiredService<ILoggerFactory>()));
	}

	protected virtual IVariableDataCache GetDataCacheDefault()
	{
		return GetDataCache("default");
	}

	public void ClearValue()
	{
		foreach (IVariableDataCache item in Values.ToList())
		{
			item.Clear();
		}
	}
}
