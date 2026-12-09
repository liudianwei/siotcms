namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 校验结果
/// </summary>
public class CheckResult
{
	/// <summary>
	/// 校验结果
	/// </summary>
	public bool Result { get; private set; }

	/// <summary>
	/// 提示信息
	/// </summary>
	public string Message { get; private set; } = string.Empty;

	public static CheckResult Success()
	{
		return new CheckResult
		{
			Result = true
		};
	}

	public static CheckResult Fail(string msg)
	{
		return new CheckResult
		{
			Result = false,
			Message = msg
		};
	}
}
