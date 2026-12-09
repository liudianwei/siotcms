using System;

namespace CMS.Plugin.HistoricArchive.Models;

public class GroupDTO
{
	/// <summary>
	/// 主键id
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// 名称
	/// </summary>
	public string? Name { get; set; }
}
