using System;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 语言列表
/// </summary>
public class LanguageList
{
	/// <summary>
	/// 主键
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 语言类型
	/// 'zh-CN', 'en-US'
	/// </summary>
	public string LanguageType { get; set; }

	/// <summary>
	/// 名称
	/// '中文（中国）', 'English (United States)'
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 是否启用
	/// </summary>
	public bool Enable { get; set; }

	/// <summary>
	/// 创建时间
	/// </summary>
	public DateTime CreateDateTime { get; set; }
}
