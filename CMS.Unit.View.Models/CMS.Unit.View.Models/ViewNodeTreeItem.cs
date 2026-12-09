using CMS.Unit.View.Models.Entities;

namespace CMS.Unit.View.Models;

public class ViewNodeTreeItem : ViewNode
{
	public ViewNodeTreeItem[]? Child { get; set; }

	public bool? HasEvent { get; set; }
}
