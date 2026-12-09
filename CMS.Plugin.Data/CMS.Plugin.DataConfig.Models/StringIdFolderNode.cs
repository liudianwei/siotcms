namespace CMS.Plugin.DataConfig.Models;

public class StringIdFolderNode : FolderNodeBase
{
	public string Id { get; set; }

	public string ParentId { get; set; }

	public StringIdFolderNode[]? Children { get; set; }
}
