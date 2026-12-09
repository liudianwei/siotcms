using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Plugin.MultipleLanguage.Models;

/// <summary>
/// 设置翻译引擎DTO
/// </summary>
public class EditEngineDto
{
	/// <summary>
	/// 翻译引擎类型
	/// </summary>
	public TranslationEngineType Type { get; set; }

	/// <summary>
	/// App Id
	/// </summary>
	public string AppId { get; set; }

	/// <summary>
	/// App Secret
	/// </summary>
	public string AppSecret { get; set; }
}
