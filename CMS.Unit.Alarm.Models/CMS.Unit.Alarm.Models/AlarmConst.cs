namespace CMS.Unit.Alarm.Models;

/// <summary>
/// 报警模块常量定义
/// </summary>
public class AlarmConst
{
	/// <summary>
	/// 多个报警类别之间的分隔符
	/// </summary>
	public const char AlarmTypeSplitChar = '；';

	/// <summary>
	/// 报警类别组与报警类别项之间的分隔符
	/// </summary>
	public const char AlarmTypeGroupSplitChar = '：';

	/// <summary>
	/// Active状态对应的字符串
	/// </summary>
	public const string ActiveString = "未恢复";

	/// <summary>
	/// Inactive状态对应的字符串
	/// </summary>
	public const string InactiveString = "已恢复";

	/// <summary>
	/// 多语言中的附件id
	/// </summary>
	public const string MultipleLanguageAttachmentId = "86a984e9-508d-4b7c-a3a9-212a4330d75a";

	/// <summary>
	/// 过程值数量上限
	/// </summary>
	public const int MaxProcessValues = 50;
}
