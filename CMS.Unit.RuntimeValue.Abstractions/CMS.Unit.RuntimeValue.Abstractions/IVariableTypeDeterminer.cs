using System;
using System.Collections;
using System.Collections.Generic;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableTypeDeterminer : IVariableLoader, IVariableAdapter, IDisposable, IVariableLookup, IEnumerable<IVariableAdapter>, IEnumerable
{
	IVariableDataCache Cache { get; }

	IVariableDataCachePool CachePool { get; }

	VariableTypeDeterminerLoadParams? LoadParams { get; }

	event EventHandler<IVariableTypeDeterminer> OnLoaded;

	event EventHandler<IVariableTypeDeterminer> OnUnloaded;

	object? ToValue(string name, string? input);
}
