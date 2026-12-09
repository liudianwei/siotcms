using System.Collections.Generic;
using CMS.Framework.Variable;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IVariableLookup
{
	bool Support { get; }

	IEnumerable<VariableInfo> Lookup();
}
