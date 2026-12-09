using System;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 翻译
/// </summary>
public class Translation
{
	/// <summary>
	/// 主键
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 原始文本id
	/// </summary>
	public long OriginalId { get; set; }

	/// <summary>
	/// 语言列表id
	/// </summary>
	public long LanguageListId { get; set; }

	/// <summary>
	/// 文本
	/// </summary>
	public string? Text { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }
}
