using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Plugin.MultipleLanguage.Models;

/// <summary>
/// 翻译DTO
/// </summary>
public class TranslateDto
{
	/// <summary>
	/// 翻译引擎类型
	/// </summary>
	public TranslationEngineType Type { get; set; }

	/// <summary>
	/// 原始文本，多个用换行符分隔
	/// </summary>
	public string OriginalText { get; set; }

	/// <summary>
	/// 目标语言
	/// </summary>
	public string ToLanguage { get; set; }
}
