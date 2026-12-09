using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public record MigratorFieldInfo
{
	public string Name { get; set; }

	public string Id { get; set; }

	public FieldType Type { get; set; }

	public HandleType HandleType { get; set; }

	public MigratorFieldInfo()
	{
	}

	public MigratorFieldInfo(string id, string name, FieldType type, HandleType handleType)
	{
		Name = name;
		Id = id;
		Type = type;
		HandleType = handleType;
	}
}
