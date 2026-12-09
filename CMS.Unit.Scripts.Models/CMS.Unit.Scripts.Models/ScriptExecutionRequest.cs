using System;
using MediatR;

namespace CMS.Unit.Scripts.Models;

/// <summary>
/// 脚本执行请求
/// </summary>
public class ScriptExecutionRequest : IRequest<ScriptExecutionResponse>, IBaseRequest
{
	/// <summary>
	/// 脚本执行器ID（可选）
	/// </summary>
	public Guid? ExecuterId { get; set; }

	/// <summary>
	/// 脚本内容
	/// </summary>
	public string Script { get; set; } = string.Empty;

	/// <summary>
	/// 脚本标识符（可选）
	/// </summary>
	public string? ScriptId { get; set; }

	/// <summary>
	/// 是否等待执行完成
	/// </summary>
	public bool Wait { get; set; } = true;

	/// <summary>
	/// 是否立即运行
	/// </summary>
	public bool Run { get; set; } = true;

	/// <summary>
	/// 包源列表
	/// </summary>
	public string[]? PackageSources { get; set; }

	/// <summary>
	/// 参数列表
	/// </summary>
	public string[]? Arguments { get; set; }
}
