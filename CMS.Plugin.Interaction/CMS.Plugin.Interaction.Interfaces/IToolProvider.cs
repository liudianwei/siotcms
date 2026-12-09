using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Interfaces;

public interface IToolProvider
{
	string Name { get; }

	string Description { get; }

	IEnumerable<ToolDefinition> GetToolDefinitions();

	Task<object> ExecuteToolAsync(string toolName, Dictionary<string, object>? arguments, string? sessionId = null, CancellationToken cancellationToken = default(CancellationToken));
}
