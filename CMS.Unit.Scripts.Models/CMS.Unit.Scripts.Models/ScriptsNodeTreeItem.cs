using CMS.Unit.Scripts.Models.Entities;

namespace CMS.Unit.Scripts.Models;

public class ScriptsNodeTreeItem : ScriptsNode
{
	public ScriptsNodeTreeItem[]? Children { get; set; }

	public bool? HasEvent { get; set; }
}
