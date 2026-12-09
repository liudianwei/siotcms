using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Controllers.V1;

public class VarRefTypeDto
{
	public string Name { get; set; }

	public NodeType Type { get; set; }

	public long? ParentId { get; set; }
}
