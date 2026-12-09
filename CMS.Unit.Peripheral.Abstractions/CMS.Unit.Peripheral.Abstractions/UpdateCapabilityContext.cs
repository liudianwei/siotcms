using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Peripheral.Models;

namespace CMS.Unit.Peripheral.Abstractions;

public class UpdateCapabilityContext
{
	public CMS.Unit.Peripheral.Models.Peripheral Peripheral { get; }

	public List<UpdateCapabilityOperator> Operators { get; }

	public IReadOnlyList<PeripheralCapability> CurrentCapabilities { get; }

	public UpdateCapabilityContext(CMS.Unit.Peripheral.Models.Peripheral peripheral, IReadOnlyList<PeripheralCapability> currentCapabilities)
	{
		CurrentCapabilities = currentCapabilities;
		Operators = new List<UpdateCapabilityOperator>();
		Peripheral = peripheral;
	}

	public UpdateCapabilityContext AddIfNotExists(string capabilityId, Func<PeripheralCapability> fun)
	{
		if (!CurrentCapabilities.Any((PeripheralCapability x) => x.CapabilityId == capabilityId) && !Operators.Any((UpdateCapabilityOperator x) => x.Capability.CapabilityId == capabilityId))
		{
			return Add(fun());
		}
		return this;
	}

	public UpdateCapabilityContext Clear()
	{
		foreach (PeripheralCapability currentCapability in CurrentCapabilities)
		{
			Operators.Add(new UpdateCapabilityOperator(UpdateCapabilityOperatorTypes.Delete, currentCapability));
		}
		return this;
	}

	public UpdateCapabilityContext Add(PeripheralCapability capability)
	{
		Operators.Add(new UpdateCapabilityOperator(UpdateCapabilityOperatorTypes.Add, capability));
		return this;
	}

	public UpdateCapabilityContext Delete(PeripheralCapability capability)
	{
		Operators.Add(new UpdateCapabilityOperator(UpdateCapabilityOperatorTypes.Delete, capability));
		return this;
	}

	public UpdateCapabilityContext Update(PeripheralCapability capability)
	{
		Operators.Add(new UpdateCapabilityOperator(UpdateCapabilityOperatorTypes.Update, capability));
		return this;
	}
}
