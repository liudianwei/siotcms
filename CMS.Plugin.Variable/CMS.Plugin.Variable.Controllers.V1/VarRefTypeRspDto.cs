using CMS.Unit.Variable.Models.Entities;

namespace CMS.Plugin.Variable.Controllers.V1;

public class VarRefTypeRspDto
{
	public long Id { get; set; }

	public long? ParentId { get; set; }

	public string Name { get; set; }

	public NodeType Type { get; set; }

	public int Sort { get; set; }
}
