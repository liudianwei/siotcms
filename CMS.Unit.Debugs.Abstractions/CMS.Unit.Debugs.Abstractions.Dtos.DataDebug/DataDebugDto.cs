using System;

namespace CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

/// <summary>
///
/// </summary>
public class DataDebugDto
{
	/// <summary>
	/// 唯一标识.
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 数据表Id.
	/// </summary>
	public Guid TableId { get; set; }

	/// <summary>
	/// 数据表名.
	/// </summary>
	public string TableName { get; set; } = string.Empty;

	/// <summary>
	/// 调试信息.
	/// </summary>
	public string Info { get; set; } = string.Empty;

	/// <summary>
	/// 记录时间.
	/// </summary>
	public DateTime RecordTime { get; set; }

	/// <summary>
	/// 格式化记录时间.
	/// </summary>
	public string RecordTimeDisplayTxt => RecordTime.ToString("yyyy-MM-dd HH:mm:ss fff");
}
