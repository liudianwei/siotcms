namespace CMS.Plugin.HistoricArchive.Models;

public class GroupVarsDTO
{
	/// <summary>
	/// 变量id
	/// </summary>
	public long Id { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 变量描述
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// 数据类型
	/// </summary>
	public string? Type { get; set; }
}
