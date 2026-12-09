using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.RuntimeDb.Models.Entities;

/// <summary>
/// 密码历史记录
/// </summary>
public class PasswordHistory : RuntimeEntityBase
{
	/// <summary>
	/// 主键
	/// </summary>
	[Key]
	public Guid Id { get; set; }

	/// <summary>
	/// 用户ID
	/// </summary>
	public Guid UserId { get; set; }

	/// <summary>
	/// 密码哈希
	/// </summary>
	public string PasswordHash { get; set; }
}
