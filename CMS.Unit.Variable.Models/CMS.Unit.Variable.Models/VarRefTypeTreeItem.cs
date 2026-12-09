using System;
using CMS.Framework.Variable;
using CMS.Unit.Variable.Models.Entities;

namespace CMS.Unit.Variable.Models;

public class VarRefTypeTreeItem
{
	public long Id { get; set; }

	public long? ParentId { get; set; }

	public string Name { get; set; }

	public NodeType Type { get; set; }

	public int Sort { get; set; }

	public VarRefTypeTreeItem[] Children { get; set; } = Array.Empty<VarRefTypeTreeItem>();

	public VariableRefTypeContent? Content { get; set; }
}
