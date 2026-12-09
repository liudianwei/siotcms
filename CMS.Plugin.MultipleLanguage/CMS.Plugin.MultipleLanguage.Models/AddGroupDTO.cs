namespace CMS.Plugin.MultipleLanguage.Models;

public class AddGroupDTO
{
	/// <summary>
	/// 父级文件夹id, 没有可不填或填0
	/// </summary>
	public long ParentId { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
