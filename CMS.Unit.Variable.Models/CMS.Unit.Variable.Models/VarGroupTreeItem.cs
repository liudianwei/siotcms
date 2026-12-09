namespace CMS.Unit.Variable.Models;

public class VarGroupTreeItem : VarBaseTreeItem
{
	public int GroupId { get; set; }

	public override string TreeType => "group";
}
