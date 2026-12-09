using System.Collections.Generic;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Abstractions;

public sealed class NoSupportVariableLookup : IVariableLookup
{
	public static readonly NoSupportVariableLookup Instance = new NoSupportVariableLookup();

	public bool Support => false;

	private NoSupportVariableLookup()
	{
	}

	public IEnumerable<VariableInfo> Lookup()
	{
		yield break;
	}
}
