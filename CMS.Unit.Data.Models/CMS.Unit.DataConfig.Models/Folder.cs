using System;
using System.Collections.Generic;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public class Folder
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public Guid ParentId { get; set; }

	public int Level { get; set; }

	public int Sort { get; set; }

	public DateTime CreateDateTime { get; set; }

	public SelectMode OperationMode { get; set; }

	public ICollection<FolderOperationType>? OperationTypes { get; set; }
}
