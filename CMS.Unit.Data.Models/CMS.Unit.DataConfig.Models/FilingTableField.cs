using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CMS.Unit.DataConfig.Models.Enums;

namespace CMS.Unit.DataConfig.Models;

public class FilingTableField
{
	[NotMapped]
	public static readonly string IdPrefix = "FTF";

	public string? Id { get; set; }

	public Guid FilingTableId { get; set; }

	public string FieldName { get; set; }

	public FieldType FieldType { get; set; }

	public string AssociatedVariable { get; set; }

	public string Formula { get; set; }

	public int Sort { get; set; }

	public int? Length { get; set; }

	[Required]
	[DefaultValue(false)]
	public bool IsIndex { get; set; }

	[Required]
	[DefaultValue(FieldOrder.Asc)]
	public FieldOrder Order { get; set; }

	[Required]
	[DefaultValue(true)]
	public bool Nullable { get; set; } = true;

	public string? DefaultValue { get; set; }

	public string? Remark { get; set; }

	public bool IsMultipleLanguage { get; set; }

	[NotMapped]
	public bool IsSystemField { get; set; }

	public static string GeneId()
	{
		return IdPrefix + Guid.NewGuid().ToString("N");
	}

	public FilingTableField Clone()
	{
		return new FilingTableField
		{
			Id = Id,
			FieldName = FieldName,
			AssociatedVariable = AssociatedVariable,
			FieldType = FieldType,
			FilingTableId = FilingTableId,
			Formula = Formula,
			Sort = Sort,
			DefaultValue = DefaultValue,
			Nullable = Nullable,
			IsIndex = IsIndex,
			Length = Length,
			Order = Order,
			Remark = Remark
		};
	}
}
