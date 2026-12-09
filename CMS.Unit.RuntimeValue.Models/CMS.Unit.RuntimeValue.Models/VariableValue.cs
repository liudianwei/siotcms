using System;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Unit.RuntimeValue.Models;

public record VariableValue : IVariableValue
{
	public bool CollectStatus { get; set; } = true;

	public object? Value { get; set; }

	public VariableInfo? Tag { get; set; }

	public DataQuality? DataQuality { get; set; }

	public DateTime? UpdateTime { get; set; }

	public ReadWriteMode Mode { get; set; }

	public void SetClrValue(VariableInfo tag)
	{
		Tag = tag;
		Value = tag.ToValue(Value?.ToString());
	}
}
