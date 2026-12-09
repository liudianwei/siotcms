using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Framework.Models.Interfaces;

namespace CMS.Unit.Debugs.Models.Entities;

/// <summary>
/// 数据调试.
/// </summary>
[Table("debug_data")]
public class DataDebug : IPrimaryKey<int>
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public int Id { get; set; }

	/// <summary>
	/// 数据表Id.
	/// </summary>
	[Required]
	public Guid TableId { get; set; }

	/// <summary>
	/// 数据表名.
	/// </summary>
	[Required]
	public string TableName { get; set; } = string.Empty;

	/// <summary>
	/// 调试信息.
	/// </summary>
	[Required]
	public string Info { get; set; } = string.Empty;

	/// <summary>
	/// 记录时间.
	/// </summary>
	[Required]
	public DateTime RecordTime { get; set; }
}
