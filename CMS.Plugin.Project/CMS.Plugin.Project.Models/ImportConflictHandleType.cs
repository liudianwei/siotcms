namespace CMS.Plugin.Project.Models;

public enum ImportConflictHandleType
{
	/// <summary>
	/// 作为新工程记录添加
	/// 改变工程ID、自动重命名
	/// </summary>
	AddAsNewRecord = 1,
	/// <summary>
	/// 替换（保留原工程运行数据）
	/// </summary>
	Replace_KeepData,
	/// <summary>
	/// 替换（清楚原工程运行数据）
	/// </summary>
	Replace_ClearData
}
