using System;
using System.Collections.Generic;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models;

/// <summary>
/// 互联数据表
/// </summary>
public class TableItem
{
	public long Id { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 互联项主键id
	/// </summary>
	public long ConnectionItemId { get; set; }

	public ICollection<TableItemField>? Fields { get; set; }

	public bool IsBasic { get; set; }

	public string? BasicDatabaseTableName { get; set; }

	public string? QuerySql { get; set; }

	public TableItemDetail? Detail { get; set; }

	public TableItemAction? Action { get; set; }

	/// <summary>
	/// 状态
	/// </summary>
	public StatusType Status { get; set; }

	/// <summary>
	/// 上一状态
	/// </summary>
	public StatusType PrevStatus { get; set; }

	/// <summary>
	/// 最后错误信息
	/// </summary>
	public string? LastErrorMsg { get; set; }

	/// <summary>
	/// 最后错误时间
	/// </summary>
	public DateTime? LastErrorDateTime { get; set; }
}
