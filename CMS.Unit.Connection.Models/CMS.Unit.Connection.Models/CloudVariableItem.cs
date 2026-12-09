using System;

namespace CMS.Unit.Connection.Models;

public class CloudVariableItem
{
	/// <summary>
	/// 上云表中上云变量的唯一标识id
	/// </summary>
	public Guid? Id { get; set; }

	/// <summary>
	/// 互联项主键id
	/// </summary>
	public long ConnectionItemId { get; set; }

	/// <summary>
	/// 上云变量的变量名
	/// </summary>
	public string CouldName { get; set; }

	/// <summary>
	/// io或内部变量的变量名
	/// </summary>
	public string VariableName { get; set; }

	/// <summary>
	/// 添加时间
	/// </summary>
	public long? AddTime { get; set; }
}
