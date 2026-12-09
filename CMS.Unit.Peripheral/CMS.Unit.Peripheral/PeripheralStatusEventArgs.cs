using System;
using System.Collections.Generic;
using CMS.Unit.Peripheral.Abstractions;

namespace CMS.Unit.Peripheral;

public class PeripheralStatusEventArgs : EventArgs
{
	public Dictionary<int, PeripheralStats?> Status { get; }

	public bool IsRunning { get; }

	public PeripheralStatusEventArgs(Dictionary<int, PeripheralStats?> status, bool isRunning)
	{
		Status = status;
		IsRunning = isRunning;
	}
}
