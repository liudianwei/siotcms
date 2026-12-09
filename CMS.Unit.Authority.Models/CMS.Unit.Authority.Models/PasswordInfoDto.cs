using System;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 密码信息DTO
/// </summary>
public class PasswordInfoDto
{
	/// <summary>
	/// 用户ID
	/// </summary>
	public Guid Id;

	/// <summary>
	/// 是否首次登录
	/// </summary>
	public bool IsFirstLogin;

	/// <summary>
	/// 密码有效期，单位分钟，可能为负数
	/// </summary>
	public int ValidityPeriod;
}
