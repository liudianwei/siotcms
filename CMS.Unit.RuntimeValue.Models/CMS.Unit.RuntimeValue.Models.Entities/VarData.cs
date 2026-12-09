using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;

namespace CMS.Unit.RuntimeValue.Models.Entities;

/// <summary>
/// 变量信息
/// </summary>
public class VarData : TimeEntityBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public int Id { get; set; }

	/// <summary>
	/// 退出值
	/// </summary>
	public string? ExitValue { get; set; }

	/// <summary>
	/// 客户端退出值
	/// </summary>
	public Dictionary<string, string?>? ExitClientValue { get; set; }
}
