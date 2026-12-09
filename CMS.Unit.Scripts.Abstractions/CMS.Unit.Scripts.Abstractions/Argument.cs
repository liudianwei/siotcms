namespace CMS.Unit.Scripts.Abstractions;

public struct Argument(string name, string type, string descript)
{
	public string Name { get; set; } = name;

	public string Type { get; set; } = type;

	public string Descript { get; set; } = descript;
}
