using CMS.Unit.MultipleLanguage.Models;

namespace CMS.Plugin.MultipleLanguage.Models;

public class GetMultipleLanguagesResponse
{
	/// <summary>
	/// 数量
	/// </summary>
	public long Total { get; set; }

	/// <summary>
	/// 已翻译数量
	/// </summary>
	public long Translated { get; set; }

	public TextList[] Payload { get; set; }
}
