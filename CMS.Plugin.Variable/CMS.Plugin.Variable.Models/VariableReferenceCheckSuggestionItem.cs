namespace CMS.Plugin.Variable.Models;

public class VariableReferenceCheckSuggestionItem<T>
{
	public T Current { get; set; }

	public T Suggested { get; set; }
}
