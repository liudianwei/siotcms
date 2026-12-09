namespace CMS.Unit.Data;

public class ExpressionReplementItem
{
	public readonly string Field;

	public readonly string Raw;

	public string Replaced { get; set; }

	public ExpressionReplementItem(string field, string raw)
	{
		Field = field;
		Raw = raw;
		Replaced = raw;
	}
}
