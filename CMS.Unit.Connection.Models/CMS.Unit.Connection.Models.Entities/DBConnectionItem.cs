using System;
using System.Collections.Generic;
using System.Text.Json;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Models.Entities;

/// <summary>
/// 数据库连接项目
/// </summary>
public class DBConnectionItem
{
	/// <summary>
	/// id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 项目类型
	/// </summary>
	public DBConnectionItemType ItemType { get; set; } = DBConnectionItemType.DataTable;

	/// <summary>
	/// 名称
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 互联项id
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 映射表名
	/// </summary>
	public string MappingTableName { get; set; } = string.Empty;

	/// <summary>
	/// 查询sql
	/// </summary>
	public string QuerySql { get; set; } = string.Empty;

	/// <summary>
	/// 表字段
	/// </summary>
	public string TableFields { get; set; } = JsonSerializer.Serialize(new List<DBTableField>());

	/// <summary>
	/// 状态
	/// </summary>
	public StatusType Status { get; set; } = StatusType.Active;

	/// <summary>
	/// 更新人id
	/// </summary>
	public string UpdaterId { get; set; } = string.Empty;

	/// <summary>
	/// 更新时间
	/// </summary>
	public DateTime UpdateTime { get; set; } = DateTime.Now;

	/// <summary>
	/// 备注
	/// </summary>
	public string Remark { get; set; } = string.Empty;

	/// <summary>
	/// 数据库操作方式
	/// </summary>
	public DBOperatMode DBOperatMode { get; set; }

	/// <summary>
	/// 数据库视图名称
	/// </summary>
	public string DBViewName { get; set; } = string.Empty;
}
