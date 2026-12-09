namespace CMS.Plugin.Variable.Models.AutoTag;

public class AutoTagInfo
{
	public AutoTagFiledInfo[] Fields { get; set; }

	public AutoTagItem[]? Tags { get; set; }

	public AutoTagGroupItem[]? Groups { get; set; }
}
