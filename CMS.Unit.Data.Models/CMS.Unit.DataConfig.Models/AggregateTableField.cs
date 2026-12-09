using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public class AggregateTableField
{
	[NotMapped]
	public static readonly string IdPrefix = "ATF";

	public string? Id { get; set; }

	public Guid AggregateTableId { get; set; }

	public string FieldName { get; set; }

	public string? RelativeFieldId { get; set; }

	public string Formula { get; set; }

	public GroupType GroupType { get; set; }

	public HandleType HandleType { get; set; }

	public FieldType FieldType { get; set; }

	public int? Length { get; set; }

	[Required]
	[DefaultValue(false)]
	public bool IsIndex { get; set; }

	[Required]
	[DefaultValue(true)]
	public bool Nullable { get; set; }

	[Required]
	[DefaultValue(FieldOrder.Asc)]
	public FieldOrder Order { get; set; }

	public string? DefaultValue { get; set; }

	public string? Remark { get; set; }

	public int Sort { get; set; }

	public bool IsMultipleLanguage { get; set; }

	public static string GeneId()
	{
		return IdPrefix + Guid.NewGuid().ToString("N");
	}

	public AggregateTableField Clone()
	{
		return new AggregateTableField
		{
			Sort = Sort,
			Formula = Formula,
			AggregateTableId = AggregateTableId,
			FieldName = FieldName,
			FieldType = FieldType,
			GroupType = GroupType,
			HandleType = HandleType,
			Id = Id,
			RelativeFieldId = RelativeFieldId,
			Remark = Remark,
			Order = Order,
			Length = Length,
			IsIndex = IsIndex,
			Nullable = Nullable,
			DefaultValue = DefaultValue
		};
	}

	public bool Equal(AggregateTableField aggregateTableField)
	{
		if (aggregateTableField == null)
		{
			return false;
		}
		if (Id == aggregateTableField.Id && FieldName == aggregateTableField.FieldName && FieldType == aggregateTableField.FieldType && GroupType == aggregateTableField.GroupType && HandleType == aggregateTableField.HandleType && Formula == aggregateTableField.Formula && AggregateTableId == aggregateTableField.AggregateTableId && RelativeFieldId == aggregateTableField.RelativeFieldId && Remark == aggregateTableField.Remark && Order == aggregateTableField.Order && Length == aggregateTableField.Length && IsIndex == aggregateTableField.IsIndex && Nullable == aggregateTableField.Nullable)
		{
			return DefaultValue == aggregateTableField.DefaultValue;
		}
		return false;
	}
}
