using System;

namespace CMS.Plugin.DataConfig.Models;

public class AddFolderDTO
{
	/// <summary>
	/// 父级文件夹id,没有则填00000000-0000-0000-0000-000000000000
	/// </summary>
	public Guid ParentId { get; set; }

	/// <summary>
	/// 命名
	/// </summary>
	public string? Name { get; set; }

	/// <summary>
	/// 排序
	/// </summary>
	public int Sort { get; set; }
}
