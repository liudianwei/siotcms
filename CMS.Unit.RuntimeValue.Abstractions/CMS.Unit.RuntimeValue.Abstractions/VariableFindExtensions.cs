using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Abstractions;

public static class VariableFindExtensions
{
	public static IReadOnlyDictionary<string, VariableInfo> GetTagMap(this IEnumerable<IVariableAdapter> adapters)
	{
		Dictionary<string, VariableInfo> dictionary = new Dictionary<string, VariableInfo>();
		foreach (IVariableAdapter adapter in adapters)
		{
			foreach (string supportVariable in adapter.SupportVariables)
			{
				VariableInfo tag = adapter.GetTag(supportVariable);
				if (tag != null)
				{
					dictionary[supportVariable] = tag;
				}
			}
		}
		return dictionary;
	}

	public static IEnumerable<string> GetTagNames(this IEnumerable<IVariableAdapter> adapters)
	{
		return adapters.SelectMany((IVariableAdapter x) => x.SupportVariables).Distinct();
	}

	public static VariableInfo? FindTag(this IEnumerable<IVariableAdapter> adapters, string name, StringComparison comparison = StringComparison.CurrentCulture)
	{
		return adapters.FindTag((VariableInfo x) => x.Name.Equals(name, comparison));
	}

	public static VariableInfo? FindTag(this IEnumerable<IVariableAdapter> adapters)
	{
		return adapters.FindTag((VariableInfo _) => true);
	}

	public static VariableInfo? FindTag(this IEnumerable<IVariableAdapter> adapters, Func<VariableInfo, bool> predicate)
	{
		return adapters.FindTags(predicate).FirstOrDefault();
	}

	public static IEnumerable<VariableInfo> FindTags(this IEnumerable<IVariableAdapter> adapters, Func<VariableInfo, bool> predicate)
	{
		foreach (IVariableAdapter adapter in adapters)
		{
			if (!adapter.VariableLookup.Support)
			{
				continue;
			}
			foreach (VariableInfo item in adapter.VariableLookup.Lookup().Where(predicate))
			{
				yield return item;
			}
		}
	}

	public static IVariableAdapter? GetAdapterByName(this IEnumerable<IVariableAdapter> adapters, string name)
	{
		foreach (IVariableAdapter adapter in adapters)
		{
			if (adapter.Name == name)
			{
				return adapter;
			}
		}
		return null;
	}

	public static IVariableAdapter? GetAdapterByVariable(this IEnumerable<IVariableAdapter> adapters, string variableName)
	{
		foreach (IVariableAdapter adapter in adapters)
		{
			if (adapter.SupportVariables.Contains(variableName))
			{
				return adapter;
			}
		}
		return null;
	}

	public static bool IsSupports(this IEnumerable<IVariableAdapter> adapters, string name)
	{
		return adapters.GetAdapterByVariable(name) != null;
	}
}
