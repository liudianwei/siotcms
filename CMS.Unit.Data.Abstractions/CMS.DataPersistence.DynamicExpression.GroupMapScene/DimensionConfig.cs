using System;
using System.ComponentModel;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class DimensionConfig
{
	public string? Id { get; set; }

	[DefaultValue(Sorts.Default)]
	public Sorts Sort { get; set; }

	public string? AliasName { get; set; }

	public string FieldName { get; set; }

	public string? TimeFormat { get; set; }

	public string? ReplaceId { get; set; }

	public int Order { get; set; }

	public Type? Type { get; set; }

	public bool IgnoreReturn { get; set; }

	public bool NoAggregation { get; set; }

	public string GetActualName()
	{
		if (!string.IsNullOrEmpty(AliasName))
		{
			return AliasName;
		}
		return FieldName;
	}
}
