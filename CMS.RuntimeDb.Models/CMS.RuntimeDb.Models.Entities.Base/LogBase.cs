using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.RuntimeDb.Models.Enums;

namespace CMS.RuntimeDb.Models.Entities.Base;

public class LogBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public long Id { get; set; }

	/// <summary>
	/// 记录时间，设为0是因为精度只需要到秒即可
	/// </summary>
	[Column(TypeName = "datetime(0)")]
	public DateTime RecordTime { get; set; }

	/// <summary>
	/// 操作者
	/// </summary>
	[StringLength(255)]
	public string Operator { get; set; }

	/// <summary>
	/// 操作类型
	/// </summary>
	public LogType Type { get; set; }
}
