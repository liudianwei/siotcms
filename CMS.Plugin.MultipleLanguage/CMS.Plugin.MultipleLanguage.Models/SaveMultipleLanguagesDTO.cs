using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS.Plugin.MultipleLanguage.Models;

public class SaveMultipleLanguagesDTO
{
	/// <summary>
	/// 0或者不传代表新增
	/// </summary>
	public long? OriginalId { get; set; }

	/// <summary>
	/// 原始文本
	/// </summary>
	public string? OriginalText { get; set; }

	/// <summary>
	/// 翻译文本
	/// </summary>
	public string? TranslationText { get; set; }

	public static (bool, string) Check(IEnumerable<SaveMultipleLanguagesDTO> saveMultipleLanguagesDTOs)
	{
		if (saveMultipleLanguagesDTOs == null || !saveMultipleLanguagesDTOs.Any())
		{
			return (false, "当前没有需要保存的内容");
		}
		if (saveMultipleLanguagesDTOs.Any((SaveMultipleLanguagesDTO o) => string.IsNullOrWhiteSpace(o.OriginalText)))
		{
			return (false, "原始文本不能为空");
		}
		IEnumerable<string> source = from o in saveMultipleLanguagesDTOs.GroupBy((SaveMultipleLanguagesDTO o) => o.OriginalText, StringComparer.Ordinal)
			where o.Count() > 1
			select o.Key;
		if (source.Any())
		{
			return (false, "原始文本不能重复：" + string.Join(',', source.Distinct()));
		}
		return (true, string.Empty);
	}
}
