using System;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Unit.RuntimeValue.Models;

public interface IVariableValue
{
	bool CollectStatus { get; set; }

	object? Value { get; set; }

	VariableInfo? Tag { get; set; }

	DataQuality? DataQuality { get; set; }

	DateTime? UpdateTime { get; set; }

	ReadWriteMode Mode { get; set; }
}
