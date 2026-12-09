using System.Collections.Generic;

namespace CMS.Unit.Connection.Models;

public class TableItemActionAssignment
{
	public ICollection<TableItemActionIOAssignment>? IoAssignments { get; set; }

	public ICollection<TableItemActionInnerAssignment>? InnerAssignments { get; set; }

	public ICollection<TableItemActionSystemAssignment>? SystemAssignments { get; set; }
}
