using System.Text.Json;

namespace CMS.Unit.ScheduledTask.Models.Consts;

/// <summary>
/// 插件相关常量定义
/// </summary>
public class PluginConsts
{
	/// <summary>
	/// 插件名称
	/// </summary>
	public const string PluginName = "计划任务";

	/// <summary>
	/// 插件ID
	/// </summary>
	public const string PluginKey = "Pedestal_ScheduledTask";

	/// <summary>
	/// 数据管道实例名称
	/// </summary>
	public const string PipelineType = "ScheduledTask";

	/// <summary>
	/// 处理单元中的日志ID
	/// </summary>
	public const string PipelineLogKey = "ScheduledTaskPipelineLogId";

	/// <summary>
	/// 计划任务执行状态
	/// </summary>
	public const string PipelineExecutionStatusKey = "ScheduledTaskPipelineExecutionStatus";

	/// <summary>
	/// 执行器运行信息标识.
	/// </summary>
	public const string Tracks = "Tracks";

	/// <summary>
	/// 动作DSL解析所使用的JSON序列化选项
	/// </summary>
	public static readonly JsonSerializerOptions CamelCaseJsonSerializerOptions = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};
}
