using System;

namespace CMS.Unit.Scripts.Models;

/// <summary>
/// 脚本执行响应
/// </summary>
public class ScriptExecutionResponse
{
	/// <summary>
	/// 执行器ID
	/// </summary>
	public Guid ExecuterId { get; set; }

	/// <summary>
	/// 执行结果（当Wait=true时返回）
	/// </summary>
	public object? Result { get; set; }

	/// <summary>
	/// 是否成功
	/// </summary>
	public bool Success { get; set; }

	/// <summary>
	/// 错误信息
	/// </summary>
	public string? ErrorMessage { get; set; }
}
