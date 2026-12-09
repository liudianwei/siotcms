using System;

namespace CMS.Unit.RuntimeValue.Models;

public class VariableSessionStatus
{
	public bool IsActive { get; set; }

	public DateTime LastHeartbeat { get; set; }
}
