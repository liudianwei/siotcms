using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Interfaces;

public interface IToolRegistry
{
	void RegisterProvider(IToolProvider provider);

	void RegisterProvider<T>() where T : class, IToolProvider;

	IToolProvider? GetProvider(string providerName);

	ToolDefinition? GetToolDefinition(string toolName);

	IEnumerable<ToolDefinition> GetAllToolDefinitions();

	IEnumerable<ToolDefinition> GetEnabledToolDefinitions(List<string>? enabledTools = null);

	Task<object> ExecuteToolAsync(string toolName, Dictionary<string, object>? arguments, string? sessionId = null, CancellationToken cancellationToken = default(CancellationToken));
}
