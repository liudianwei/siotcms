using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Abstractions;

public abstract class KnowsVariableAdapter : VariableAdapterBase
{
	private readonly ImmutableHashSet<string> supportVariables;

	public Dictionary<string, VariableInfo> DicVariables { get; }

	public IReadOnlyList<VariableInfo> Variables { get; }

	public override IReadOnlySet<string> SupportVariables => supportVariables;

	protected KnowsVariableAdapter(IReadOnlyList<VariableInfo> variables, IVariableDataCachePool dataCache)
		: base(dataCache)
	{
		Dictionary<string, VariableInfo> dictionary = new Dictionary<string, VariableInfo>(variables.Count, StringComparer.Ordinal);
		foreach (VariableInfo variable in variables)
		{
			dictionary[variable.Name] = variable;
		}
		DicVariables = dictionary;
		Variables = dictionary.Values.ToList();
		supportVariables = ImmutableHashSet.CreateRange(dictionary.Keys);
	}
}
