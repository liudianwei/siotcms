namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class DataFieldInfo
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string AliasName { get; set; }

	public string FieldName { get; set; }

	public string TimeFormatter { get; set; }

	public int? Method { get; set; }

	public string ReplaceName { get; set; }

	public string FieldOrAlias()
	{
		if (!string.IsNullOrEmpty(AliasName))
		{
			return AliasName;
		}
		return FieldName;
	}
}
