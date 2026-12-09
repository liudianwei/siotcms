using System;

namespace CMS.Unit.Base.Core.Dto;

public class ShiftTemplateConfig : ShiftConfig
{
	public Guid? Id { get; set; }

	public string Name { get; set; }

	public string Description { get; set; } = string.Empty;
}
