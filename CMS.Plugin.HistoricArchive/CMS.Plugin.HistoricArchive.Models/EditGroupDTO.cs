using System.ComponentModel.DataAnnotations;

namespace CMS.Plugin.HistoricArchive.Models;

public class EditGroupDTO
{
	/// <summary>
	/// 名称
	/// </summary>
	[Required(ErrorMessage = "请输入历史组名称")]
	public string? Name { get; set; }
}
