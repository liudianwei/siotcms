namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public readonly struct GetDataItem(string name, string value)
{
	public string Name { get; } = name;

	public string Value { get; } = value;
}
