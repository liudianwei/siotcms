using CMS.Unit.MultipleLanguage.Models.Enums;

namespace CMS.Unit.MultipleLanguage.Models;

/// <summary>
/// 映射
/// </summary>
public class Mapping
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
	/// 映射类型
	/// </summary>
	public MappingType MappingType { get; set; }

	/// <summary>
	/// 关联id
	/// </summary>
	public string AttachmentId { get; set; }
}
