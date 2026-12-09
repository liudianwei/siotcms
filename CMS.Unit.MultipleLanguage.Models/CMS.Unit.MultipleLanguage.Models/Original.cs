using System;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 原始文本
/// </summary>
public class Original
{
	/// <summary>
	/// 主键
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 文本
	/// </summary>
	public string Text { get; set; }

	/// <summary>
	/// 是否自动创建
	/// </summary>
	public bool Automatic { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }
}
