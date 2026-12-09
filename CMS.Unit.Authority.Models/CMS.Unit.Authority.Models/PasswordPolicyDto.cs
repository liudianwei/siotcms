using System.Collections.Generic;
using CMS.Unit.Authority.Models.Enums;

namespace CMS.Unit.Authority.Models;

/// <summary>
/// 密码策略
/// </summary>
public class PasswordPolicyDto
{
	/// <summary>
	/// 最小长度
	/// </summary>
	public int MinLength = 8;

	/// <summary>
	/// 最大长度
	/// </summary>
	public int MaxLength = 20;

	/// <summary>
	/// 要求的字符类型
	/// </summary>
	public List<PasswordCharacterType> CharacterTypes = new List<PasswordCharacterType>();

	/// <summary>
	/// 禁止连续或重复字符
	/// </summary>
	public bool DisableSequentialOrSame;

	/// <summary>
	/// 禁止与历史密码相同
	/// </summary>
	public bool DisableSameAsHistory;

	/// <summary>
	/// 历史密码数量
	/// </summary>
	public int HistoryCount = 3;

	/// <summary>
	/// 定期修改
	/// </summary>
	public bool RegularlyChange;

	/// <summary>
	/// 有效期，单位天
	/// </summary>
	public int ValidityPeriod = 30;

	/// <summary>
	/// 首次登录修改密码
	/// </summary>
	public bool FirstLoginChange;

	/// <summary>
	/// 登录失败锁定
	/// </summary>
	public bool LoginFailLock;

	/// <summary>
	/// 登录失败次数
	/// </summary>
	public int LoginFailCount = 3;

	/// <summary>
	/// 锁定时间，单位分钟
	/// </summary>
	public int LockPeriod = 30;
}
