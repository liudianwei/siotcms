namespace CMS.Unit.Variable.Models;

public abstract class VarBaseTreeItem
{
	public string Index { get; set; }

	public string Name { get; set; }

	public int Sort { get; set; }

	public abstract string TreeType { get; }
}
