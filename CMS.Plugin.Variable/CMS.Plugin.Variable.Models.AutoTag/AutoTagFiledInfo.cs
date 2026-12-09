namespace CMS.Plugin.Variable.Models.AutoTag;

public class AutoTagFiledInfo
{
	public static readonly AutoTagFiledInfo[] DefaultFields = new AutoTagFiledInfo[3]
	{
		new AutoTagFiledInfo("name", "标签名", "display"),
		new AutoTagFiledInfo("node", "节点名", "display"),
		new AutoTagFiledInfo("type", "数据类型", "display")
	};

	public static readonly AutoTagFiledInfo[] NotTreeFields = new AutoTagFiledInfo[2]
	{
		new AutoTagFiledInfo("name", "标签名", "display"),
		new AutoTagFiledInfo("type", "数据类型", "display")
	};

	public string Key { get; set; }

	public string Name { get; set; }

	public string Type { get; set; }

	public AutoTagFiledInfo(string key, string name, string type)
	{
		Key = key;
		Name = name;
		Type = type;
	}
}
