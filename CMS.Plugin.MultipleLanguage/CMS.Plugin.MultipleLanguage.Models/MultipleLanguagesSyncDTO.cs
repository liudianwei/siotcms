using System;
using System.Linq;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Plugin.MultipleLanguage.Models;

public class MultipleLanguagesSyncDTO
{
	/// <summary>
	/// 映射类型
	/// None = 0, 视图 = 1
	/// </summary>
	public int MappingType { get; set; }

	public string PageId { get; set; }

	public string[]? OriginalTexts { get; set; }

	public (bool, string) Check()
	{
		if (!Enum.TryParse<MappingType>(MappingType.ToString(), out var _))
		{
			return (false, "The mapping type is not defined!");
		}
		if (string.IsNullOrWhiteSpace(PageId))
		{
			return (false, "Page id is empty.");
		}
		return (true, string.Empty);
	}

	public void Pretreatment()
	{
		if (OriginalTexts == null || !OriginalTexts.Any())
		{
			return;
		}
		foreach (int item in Enumerable.Range(0, OriginalTexts.Length))
		{
			if (!string.IsNullOrWhiteSpace(OriginalTexts[item]))
			{
				OriginalTexts[item] = OriginalTexts[item].Trim();
			}
		}
	}
}
