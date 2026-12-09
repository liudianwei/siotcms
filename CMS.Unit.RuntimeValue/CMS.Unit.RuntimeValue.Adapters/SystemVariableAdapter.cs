using System.Collections.Generic;
using CMS.Framework.Variable;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.RuntimeValue.Adapters;

public class SystemVariableAdapter : InnerVariableAdapter
{
	public override string Name => "system";

	public SystemVariableAdapter(IReadOnlyList<VariableInfo> varables, IVariableDataCachePool dataCache, IServiceScopeFactory serviceScopeFactory, ILogger logger)
		: base(varables, dataCache, serviceScopeFactory, logger)
	{
	}
}
