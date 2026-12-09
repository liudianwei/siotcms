using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Extensions.Variable;

public class VariableService
{
	private readonly IVariableTypeDeterminer _determiner;

	public VariableService(IVariableTypeDeterminer determiner)
	{
		_determiner = determiner;
	}

	public Task<ReadWriteResult<IVariableValue?>?> ReadValueAsync(string varName)
	{
		return _determiner.ReadVariableAsync(varName);
	}

	public Task<ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>?> ReadValueAsync(IReadOnlyList<string> varNames)
	{
		return _determiner.ReadVariableAsync(varNames);
	}

	public Task<ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>>?> WriteValueAsync(Dictionary<string, object?> valueMap)
	{
		return _determiner.WriteVariableAsync(valueMap);
	}
}
