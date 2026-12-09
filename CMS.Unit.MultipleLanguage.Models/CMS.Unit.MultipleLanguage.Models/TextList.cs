namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 文本
/// </summary>
public class TextList
{
	/// <summary>
	/// 主键
	/// </summary>
	public long No { get; set; }

	/// <summary>
	/// 原始文本id
	/// </summary>
	public long OriginalId { get; set; }

	/// <summary>
	/// 原始文本
	/// </summary>
	public string OriginalText { get; set; }

	/// <summary>
	/// 翻译文本
	/// </summary>
	public string? TranslationText { get; set; }

	/// <summary>
	/// 是否自动创建
	/// </summary>
	public bool Automatic { get; set; }
}
