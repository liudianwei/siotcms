using System.Collections.Generic;

namespace CMS.Plugin.RuntimeVariable.Controllers.V1;

public struct WriteVariableResult(bool allSuccess, Dictionary<string, WriteVariableResultItem> results, string? activityTraceId = null)
{
	public bool AllSuccess = allSuccess;

	public Dictionary<string, WriteVariableResultItem> Items = results;

	public readonly string? ActivityTraceId = activityTraceId;
}
