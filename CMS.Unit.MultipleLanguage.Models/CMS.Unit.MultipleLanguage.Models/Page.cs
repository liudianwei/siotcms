namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 页面
/// </summary>
public class Page
{
	/// <summary>
	/// 主键
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 组id
	/// </summary>
	public long GroupId { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
