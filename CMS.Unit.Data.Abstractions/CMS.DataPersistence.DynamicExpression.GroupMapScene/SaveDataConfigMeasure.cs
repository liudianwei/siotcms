using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class SaveDataConfigMeasure
{
	private string replyName;

	public string? Id { get; set; }

	public string FieldName { get; set; }

	public string? AliasName { get; set; }

	[DefaultValue(AggregationMode.Sum)]
	public AggregationMode Mode { get; set; }

	[DefaultValue(DataFormats.Auto)]
	public DataFormats DataFormat { get; set; }

	[DefaultValue(Sorts.Default)]
	public Sorts Sort { get; set; }

	public string? TimeFormat { get; set; }

	public bool NoAggregation { get; set; }

	public AggregationMode RawMode { get; set; }

	public string? ReplaceId { get; set; }

	public int Order { get; set; }

	public Type? Type { get; set; }

	public MultipleMergeTypes MergeType { get; set; }

	public bool IgnoreReturn { get; set; }

	public string? Interval { get; set; }

	public WindowUnits? WindowUnit { get; set; }

	public AggregationMode WindowMethod { get; set; }

	public int WindowValue { get; set; } = 1;

	public string ReplyName
	{
		get
		{
			if (replyName == null)
			{
				if (!string.IsNullOrEmpty(AliasName))
				{
					replyName = AliasName;
				}
				else
				{
					if (NoAggregation)
					{
						return FieldName;
					}
					replyName = $"{FieldName}({(int)RawMode})";
				}
			}
			return $"{FieldName}({(int)Mode})";
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetActualName()
	{
		if (!string.IsNullOrEmpty(AliasName))
		{
			return AliasName;
		}
		return FieldName;
	}
}
