using System;

namespace CMS.Plugin.DataConfig.Models;

public class FolderNode : FolderNodeBase
{
	public Guid Id { get; set; }

	public Guid ParentId { get; set; }

	public FolderNode[]? Children { get; set; }

	public StringIdFolderNode CastToStringId()
	{
		StringIdFolderNode stringIdFolderNode = new StringIdFolderNode
		{
			Enable = Enable,
			Functions = Functions,
			Name = Name,
			Id = Id.ToString(),
			NodeType = NodeType,
			Operations = Operations,
			ParentId = ParentId.ToString(),
			Sort = Sort,
			TableTypes = TableTypes
		};
		if (Children != null)
		{
			if (Children.Length == 0)
			{
				stringIdFolderNode.Children = Array.Empty<StringIdFolderNode>();
			}
			else
			{
				stringIdFolderNode.Children = new StringIdFolderNode[Children.Length];
				for (int i = 0; i < Children.Length; i++)
				{
					stringIdFolderNode.Children[i] = Children[i].CastToStringId();
				}
			}
		}
		return stringIdFolderNode;
	}
}
