namespace CMS.Framework.Models.ObjectExtending;

public class CMSExtraPropertyDataSource
{
	public string Key { get; set; }

	public string Value { get; set; }

	public CMSExtraPropertyDataSource(string key, string value)
	{
		Key = key;
		Value = value;
	}
}
