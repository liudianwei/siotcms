using System;

namespace CMS.Unit.Debugs.Abstractions.Dtos.DataDebug;

/// <summary>
/// 数据调试创建请求对象.
/// </summary>
public class DataDebugCreateDto
{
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
}
