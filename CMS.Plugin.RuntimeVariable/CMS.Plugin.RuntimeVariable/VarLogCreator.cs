using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.RuntimeVariable;

public class VarLogCreator
{
	private readonly IVariableTypeDeterminer typeDeterminer;

	private Dictionary<string, IVarLogBox> logBoxs;

	public VarLogCreator(IVariableTypeDeterminer typeDeterminer)
	{
		this.typeDeterminer = typeDeterminer ?? throw new ArgumentNullException("typeDeterminer");
		logBoxs = new Dictionary<string, IVarLogBox>();
	}

	public IVarLogBox? GetLogBox(string varName)
	{
		if (logBoxs.TryGetValue(varName, out IVarLogBox value))
		{
			return value;
		}
		return null;
	}

	public void Compile()
	{
		Dictionary<string, IVarLogBox> dictionary = new Dictionary<string, IVarLogBox>();
		foreach (IGrouping<int, VarTag> item in from x in typeDeterminer.LoadParams.Tags
			group x by x.TunnelId)
		{
			typeDeterminer.LoadParams.TunnelMap.TryGetValue(item.Key, out VarTunnel value);
			foreach (IGrouping<int?, VarTag> item2 in from x in item
				group x by x.GroupId)
			{
				typeDeterminer.LoadParams.GroupMap.TryGetValue(item2.Key.GetValueOrDefault(), out VarGroup value2);
				foreach (VarTag item3 in item2)
				{
					dictionary[item3.Name] = new VarLogBox(item3, value2, value);
				}
			}
		}
		logBoxs = dictionary;
	}
}
