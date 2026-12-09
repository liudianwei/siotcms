using System;
using System.Collections.Generic;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;

namespace CMS.Unit.DataConfig.Abstractions;

public class MigrateAggregationField : MigrateTableField
{
	public bool IsGroup { get; set; }

	public bool OnlySet { get; set; }

	public bool SourceNullable { get; set; } = true;

	public HandleType HandleType { get; set; }

	public string? Function { get; set; }

	public MigrateFillingField? FillingField { get; }

	public MigrateAggregationField(string? id, string? name, FieldType fieldType, MigrateFillingField? fillingField, IEnumerable<IDataMigrationProvider> dataMigrationProviders, string tableId)
		: base(id, name, fieldType, dataMigrationProviders, tableId)
	{
		FillingField = fillingField;
	}

	public static ToRawMethod ToRaw(HandleType handleType)
	{
		switch (handleType)
		{
		case HandleType.按年:
			return ToRawMethod.Year;
		case HandleType.按季:
			return ToRawMethod.Quarter;
		case HandleType.按月:
			return ToRawMethod.Month;
		case HandleType.按周:
			return ToRawMethod.Week;
		case HandleType.按日:
			return ToRawMethod.Day;
		case HandleType.按时:
			return ToRawMethod.Hour;
		case HandleType.按分:
			return ToRawMethod.Minute;
		case HandleType.按秒:
			return ToRawMethod.Second;
		case HandleType.相同值为一组:
			return ToRawMethod.None;
		case HandleType.去重计数:
			return ToRawMethod.DistinctCount;
		case HandleType.记录个数:
			return ToRawMethod.Count;
		case HandleType.最早时间:
		case HandleType.最小值:
		case HandleType.第一个值:
			return ToRawMethod.Min;
		case HandleType.最晚时间:
		case HandleType.最大值:
		case HandleType.最后一个值:
			return ToRawMethod.Max;
		case HandleType.求和:
			return ToRawMethod.Sum;
		case HandleType.求平均:
			return ToRawMethod.Avg;
		default:
			throw new NotSupportedException(handleType.ToString());
		}
	}

	public ToRawMethod ToRaw()
	{
		return ToRaw(HandleType);
	}

	public SourceTableColumnDefine ToSourceDefine(SourceTableColumnBuilder builder, SqlType sqlType)
	{
		if (FillingField == null || HandleType == HandleType.Unknow)
		{
			SourceTableColumnDefine sourceTableColumnDefine = null;
			sourceTableColumnDefine = FieldType switch
			{
				FieldType.数值 => builder.DecimalRaw(Name, Function, null, IsGroup, OnlySet, SourceNullable, Nullable), 
				FieldType.文本 => builder.StringRaw(Name, Function, null, IsGroup, OnlySet, len: Length, sourceNullable: SourceNullable, destNullable: Nullable), 
				FieldType.日期 => builder.DateTimeRaw(Name, Function, null, IsGroup, OnlySet, SourceNullable, Nullable), 
				_ => throw new NotSupportedException($"{FieldType}"), 
			};
			foreach (IDataMigrationProvider dataMigrationProvider in DataMigrationProviders)
			{
				dataMigrationProvider.Modify(TableId, sourceTableColumnDefine);
			}
			if (FieldType == FieldType.数值 && string.IsNullOrEmpty(DefaultValue))
			{
				DefaultValue = null;
			}
			if (FieldType != FieldType.数值 && !string.IsNullOrEmpty(DefaultValue) && sqlType != SqlType.PostgreSql)
			{
				if (sqlType == SqlType.MySql && FieldType == FieldType.文本)
				{
					DefaultValue = MigrateTableField.WrapString("_utf8mb4'" + DefaultValue + "'");
				}
				else
				{
					DefaultValue = MigrateTableField.WrapString("'" + DefaultValue + "'");
				}
			}
			sourceTableColumnDefine.DefaultValue = DefaultValue;
			SetIndex(sourceTableColumnDefine);
			return sourceTableColumnDefine;
		}
		SourceTableColumnDefine sourceTableColumnDefine2 = builder.Method(FillingField.Name, ToRaw(), builder.Column(Name, GetRawType(builder), SourceNullable, GetTypeLength(builder)), IsGroup, OnlySet, FillingField.GetRawType(builder), SourceNullable, FillingField.GetTypeLength(builder));
		sourceTableColumnDefine2.Id = Id;
		sourceTableColumnDefine2.Nullable = Nullable;
		bool flag = ExpandDateTime && FieldType == FieldType.日期;
		sourceTableColumnDefine2.SetExpandDateTime(flag, flag);
		if (FieldType == FieldType.数值 && string.IsNullOrEmpty(DefaultValue))
		{
			DefaultValue = null;
		}
		if (FieldType == FieldType.文本 && !string.IsNullOrEmpty(DefaultValue))
		{
			if (sqlType == SqlType.MySql && FieldType == FieldType.文本)
			{
				DefaultValue = MigrateTableField.WrapString("_utf8mb4'" + DefaultValue + "'");
			}
			else
			{
				DefaultValue = MigrateTableField.WrapString("'" + DefaultValue + "'");
			}
		}
		sourceTableColumnDefine2.DefaultValue = DefaultValue;
		SetIndex(sourceTableColumnDefine2);
		foreach (IDataMigrationProvider dataMigrationProvider2 in DataMigrationProviders)
		{
			dataMigrationProvider2.Modify(TableId, sourceTableColumnDefine2);
		}
		return sourceTableColumnDefine2;
	}

	public static MigrateAggregationField From(AggregateTableField field, MigrateFillingField? fillingField, IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return DataMigratorHelper.ConvertToMig(field, fillingField, providers, tableId);
	}

	public static MigrateAggregationField From(AggregateTableField field, FilingTableField fillingField, IEnumerable<IDataMigrationProvider> providers, string tableId)
	{
		return DataMigratorHelper.ConvertToMig(field, MigrateFillingField.From(fillingField, providers, tableId), providers, tableId);
	}
}
