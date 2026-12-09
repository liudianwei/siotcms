using System;
using CMS.Framework.Models.Interfaces;
using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 翻译引擎配置
/// </summary>
public class TranslationEngine : IPrimaryKey<Guid>, ICreationTime, IUpdateTime
{
	/// <inheritdoc />
	public Guid Id { get; set; }

	/// <summary>
	/// 翻译引擎类型
	/// </summary>
	public TranslationEngineType Type { get; set; }

	/// <summary>
	/// App Id
	/// </summary>
	public string? AppId { get; set; }

	/// <summary>
	/// App Secret
	/// </summary>
	public string? AppSecret { get; set; }

	/// <inheritdoc />
	public DateTime CreationTime { get; set; }

	/// <inheritdoc />
	public DateTime UpdateTime { get; set; }
}
