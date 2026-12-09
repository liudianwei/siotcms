using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;
using CMS.Plugin.Interaction.Services;

namespace CMS.Plugin.Interaction.Providers;

public abstract class BaseToolProvider : IToolProvider
{
	public abstract string Name { get; }

	public abstract string Description { get; }

	public virtual IEnumerable<ToolDefinition> GetToolDefinitions()
	{
		return ToolReflectionHelper.GetToolDefinitions(GetType(), Name);
	}

	public virtual async Task<object> ExecuteToolAsync(string toolName, Dictionary<string, object>? arguments, string? sessionId = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await ToolReflectionHelper.InvokeToolMethod(this, toolName, arguments, cancellationToken);
	}
}
