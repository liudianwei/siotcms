using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Plugin.HistoricArchive.Models;

public class AddGroupDTO
{
	/// <summary>
	/// 文件夹id
	/// </summary>
	public Guid? FolderId { get; set; } = Guid.Empty;

	/// <summary>
	/// 名称
	/// </summary>
	[Required(ErrorMessage = "请输入历史组名称")]
	public string? Name { get; set; }
}
