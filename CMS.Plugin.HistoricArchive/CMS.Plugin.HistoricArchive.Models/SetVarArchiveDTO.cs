using System;

namespace CMS.Plugin.HistoricArchive.Models;

public class SetVarArchiveDTO : ArchiveSettingDTO
{
	/// <summary>
	/// 变量id
	/// </summary>
	public long VarId { get; set; }

	/// <summary>
	/// 历史组关联id
	/// </summary>
	public Guid GroupId { get; set; }
}
