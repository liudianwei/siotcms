using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS.Unit.RuntimeValue.Abstractions;

public interface IExpressionExecutor
{
	Task<object?> ExecuteAsync(string expression);

	Task<(object? result, Dictionary<string, object?>? parameters)> ExecuteAndReturnInfoAsync(string expression);

	string[] DetectVariables(string expression);
}
