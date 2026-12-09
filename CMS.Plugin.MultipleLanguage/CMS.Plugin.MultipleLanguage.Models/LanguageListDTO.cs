using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Plugin.MultipleLanguage.Models;

public class LanguageListDTO : LanguageList
{
	/// <summary>
	/// 是否存在翻译
	/// </summary>
	public bool HasContent { get; set; }
}
