using System;
using CMS.Plugin.Variable.Models.Tag;

namespace CMS.Plugin.Variable.Models;

public class VarTagUpdateWithHistoricDTO : VarTagUpdateDto
{
	public Guid? HistoricGroupId { get; set; }

	public string? HistoricGroupName { get; set; }

	public object? ArchiveSetting { get; set; }

	public string? HistoricBriefMsg { get; set; }
}
