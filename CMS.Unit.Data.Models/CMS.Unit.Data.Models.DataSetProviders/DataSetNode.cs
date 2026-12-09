using System.Collections.Generic;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.Data.Models.DataSetProviders;

public class DataSetNode
{
	public string Id { get; set; }

	public string Name { get; set; }

	public bool IsFolder { get; set; }

	public IList<TableOperationType> Operations { get; set; } = new List<TableOperationType>();

	public IList<DataSetNode> Children { get; set; } = new List<DataSetNode>();
}
