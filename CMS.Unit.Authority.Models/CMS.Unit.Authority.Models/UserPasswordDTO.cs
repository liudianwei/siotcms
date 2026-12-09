namespace CMS.Unit.Authority.Models;

public class UserPasswordDTO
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
