namespace CMS.Framework.Variable;

public class VariableRefTypeContent
{
	public int Type { get; set; }

	public string Name { get; set; }

	public string? Description { get; set; }

	public int? Extends { get; set; }

	public int[]? Lengths { get; set; }

	public VariableRefTypeContent? Element { get; set; }

	public VariableRefTypeContent[]? Children { get; set; }
}
