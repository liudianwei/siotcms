using System;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Plugin.DataConfig.Models;

public class CreateReplicasDTO
{
	public Guid CopyFromId { get; set; }

	/// <summary>
	/// Unknow = 0, 文件夹 = 1, 归档表 = 2, 聚合表 = 3
	/// </summary>
	public NodeType NodeType { get; set; }
}
