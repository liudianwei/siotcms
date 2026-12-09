namespace CMS.Plugin.Interaction.Models;

public record AgentVariableSuggestion(AgentVariableSuggestionStatus Status, string ComponentId, string ComponentName, string ComponentMeaning, string SuggestedVariable, string SuggestedInformation);
