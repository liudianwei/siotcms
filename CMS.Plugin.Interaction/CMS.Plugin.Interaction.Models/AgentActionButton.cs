using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public record AgentActionButton(string Id, string Label, string Type, string Event, Dictionary<string, object> Parameters)
{
	public static AgentActionButton GetSuggestionsActionButton(AgentVariableSuggestion[] suggestions)
	{
		return new AgentActionButton("smartBindingSuggestions", "查看智能绑定建议", "default", "checkSmartBindingSuggestion", new Dictionary<string, object> { { "suggestions", suggestions } });
	}
}
