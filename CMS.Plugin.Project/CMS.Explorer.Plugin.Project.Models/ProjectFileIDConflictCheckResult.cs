namespace CMS.Explorer.Plugin.Project.Models;

public class ProjectFileIDConflictCheckResult
{
	/// <summary>
	/// 检查结果
	/// true:有冲突
	/// false:无冲突
	/// </summary>
	public bool Result { get; set; }

	/// <summary>
	/// 冲突工程ID
	/// 有冲突:对应工程的Id
	/// 无冲突:-1
	/// </summary>
	public long ConflictProjectID { get; set; }
}
