using System;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;

namespace CMS.Unit.RuntimeValue.Models;

public record IoMapping
{
	public VariableInfo MappedTag { get; }

	public VariableInfo Tag { get; }

	public ReadWriteMode Mode { get; }

	public IoMapping(VariableInfo mappedTag, VariableInfo tag, ReadWriteMode mode)
	{
		MappedTag = mappedTag ?? throw new ArgumentNullException("mappedTag");
		Tag = tag ?? throw new ArgumentNullException("tag");
		Mode = mode;
	}
}
