using LiteDB;

namespace CMS.Supervisor;

public class AppSettingItem<ValueType>
{
	[BsonId]
	public string Key { get; set; }

	public ValueType? Value { get; set; }
}
