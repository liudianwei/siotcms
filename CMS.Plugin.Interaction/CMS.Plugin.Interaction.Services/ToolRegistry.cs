using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Interfaces;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Services;

public class ToolRegistry : IToolRegistry
{
	private readonly Dictionary<string, IToolProvider> _providers = new Dictionary<string, IToolProvider>();

	private readonly Dictionary<string, ToolDefinition> _tools = new Dictionary<string, ToolDefinition>();

	public void RegisterProvider(IToolProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		_providers[provider.Name] = provider;
		foreach (ToolDefinition toolDefinition in provider.GetToolDefinitions())
		{
			_tools[toolDefinition.Name] = toolDefinition;
		}
	}

	public void RegisterProvider<T>() where T : class, IToolProvider
	{
		T provider = Activator.CreateInstance<T>();
		RegisterProvider(provider);
	}

	public IToolProvider? GetProvider(string providerName)
	{
		if (!_providers.TryGetValue(providerName, out IToolProvider value))
		{
			return null;
		}
		return value;
	}

	public ToolDefinition? GetToolDefinition(string toolName)
	{
		if (!_tools.TryGetValue(toolName, out ToolDefinition value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<ToolDefinition> GetAllToolDefinitions()
	{
		return _tools.Values;
	}

	public IEnumerable<ToolDefinition> GetEnabledToolDefinitions(List<string>? enabledTools = null)
	{
		if (enabledTools == null || enabledTools.Count == 0)
		{
			return GetAllToolDefinitions();
		}
		HashSet<string> enabledSet = enabledTools.ToHashSet();
		return _tools.Values.Where((ToolDefinition t) => enabledSet.Contains(t.Name));
	}

	public async Task<object> ExecuteToolAsync(string toolName, Dictionary<string, object>? arguments, string? sessionId = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		ToolDefinition toolDefinition = GetToolDefinition(toolName);
		if (toolDefinition == null)
		{
			throw new InvalidOperationException("Tool '" + toolName + "' not found");
		}
		return await (GetProvider(toolDefinition.ProviderName) ?? throw new InvalidOperationException("Provider '" + toolDefinition.ProviderName + "' not found")).ExecuteToolAsync(toolName, arguments, sessionId, cancellationToken);
	}
}
