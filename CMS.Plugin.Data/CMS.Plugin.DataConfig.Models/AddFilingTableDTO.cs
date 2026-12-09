using System;
using CMS.Unit.DataConfig.Models;

namespace CMS.Plugin.DataConfig.Models;

public class AddFilingTableDTO
{
	/// <summary>
	/// 文件夹id,没有则填00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid FolderId { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }

	/// <summary>
	/// 数据表类型
	/// </summary>
	public FilingTableTypes? TableTypes { get; set; }
}
