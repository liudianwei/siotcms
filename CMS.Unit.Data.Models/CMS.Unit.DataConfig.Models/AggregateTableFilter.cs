using System;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public class AggregateTableFilter
{
	public long Id { get; set; }

	public Guid AggregateTableId { get; set; }

	public string? AggregateTableFieldId { get; set; }

	public AggregateTableConditionType ConditionType { get; set; }

	public string Content { get; set; }

	public int CustomValue { get; set; }

	public TimeUnit CustomUnit { get; set; }

	public FieldType FieldType { get; set; }
}
