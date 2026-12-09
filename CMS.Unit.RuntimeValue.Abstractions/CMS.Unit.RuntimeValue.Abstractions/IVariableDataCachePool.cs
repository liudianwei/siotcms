using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableDataCachePool
{
	IVariableDataCache Default { get; }

	IServiceScope ServiceScope { get; }

	IVariableDataCache GetDataCache(string key);

	void ClearValue();
}
