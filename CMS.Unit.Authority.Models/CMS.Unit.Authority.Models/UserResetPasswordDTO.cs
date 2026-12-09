namespace CMS.Unit.Authority.Models;

/// <summary>
/// 用户（重置密码）
/// </summary>
public class UserResetPasswordDTO : UserPasswordDTO
{
	/// <summary>
	/// 密码的token
	/// </summary>
	public string? Token { get; set; }
}
