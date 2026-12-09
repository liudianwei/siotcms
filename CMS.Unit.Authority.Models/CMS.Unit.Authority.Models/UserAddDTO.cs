namespace CMS.Unit.Authority.Models;

/// <summary>
/// 用户（添加）
/// </summary>
public class UserAddDTO : UserUpdateDTO
{
	/// <summary>
	/// 密码的identity
	/// </summary>
	public string? Identity { get; set; }

	/// <summary>
	/// 加密后的密码
	/// </summary>
	public string? Password { get; set; }
}
