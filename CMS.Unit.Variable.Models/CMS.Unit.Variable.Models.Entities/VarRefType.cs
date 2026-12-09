using System.ComponentModel.DataAnnotations;
using CMS.Framework.Repository.Entities;
using CMS.Framework.Variable;

namespace CMS.Unit.Variable.Models.Entities;

public class VarRefType : TimeEntityBase
{
	[Key]
	public int Id { get; set; }

	public long? ParentId { get; set; }

	public string Name { get; set; }

	public int Sort { get; set; }

	public NodeType Type { get; set; }

	public VariableRefTypeContent? Conent { get; set; }
}
