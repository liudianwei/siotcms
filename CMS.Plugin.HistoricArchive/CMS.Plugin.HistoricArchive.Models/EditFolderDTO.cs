using System.ComponentModel.DataAnnotations;

namespace CMS.Plugin.HistoricArchive.Models;

public class EditFolderDTO
{
	/// <summary>
	/// 名称
	/// </summary>
	[Required(ErrorMessage = "请输入文件夹名称")]
	public string? Name { get; set; }
}
