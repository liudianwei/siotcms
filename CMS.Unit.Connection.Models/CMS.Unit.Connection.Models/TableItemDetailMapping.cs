using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS.Unit.Connection.Models;

public class TableItemDetailMapping
{
	[NotMapped]
	public ICollection<(string, string)>? PendingDisplayNameRelativeVariable { get; set; }

	public ICollection<TableItemDetailIOMapping>? IoMappings { get; set; }

	public ICollection<TableItemDetailInnerMapping>? InnerMappings { get; set; }

	public ICollection<TableItemDetailSystemMapping>? SystemMappings { get; set; }
}
