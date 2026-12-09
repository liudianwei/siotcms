namespace CMS.Unit.Authority.Models.Enums;

/// <summary>
/// 密码字符类型，1=数字，2=小写字母，3=大写字母，4=特殊字符
/// </summary>
public enum PasswordCharacterType
{
	/// <summary>
	/// 数字
	/// </summary>
	Digit = 1,
	/// <summary>
	/// 小写字母
	/// </summary>
	Lowercase,
	/// <summary>
	/// 大写字母
	/// </summary>
	Uppercase,
	/// <summary>
	/// 特殊字符
	/// </summary>
	Special
}
