namespace CMS.Framework.Expression;

public class FunctionDescription
{
	public string? Type { get; set; }

	public string? Name { get; set; }

	public string? Usage { get; set; }

	public FunctionParameterDescription[]? Parameters { get; set; }

	public string? Comment { get; set; }

	public string? Example { get; set; }

	public bool Hidden { get; set; }
}
