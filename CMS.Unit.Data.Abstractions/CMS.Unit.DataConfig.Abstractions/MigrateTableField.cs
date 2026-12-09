using System;
using System.Collections.Generic;
using System.Data;
using CMS.Unit.DataConfig.Models;
using CMS.Unit.DataConfig.Models.Enums;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;

namespace CMS.Unit.DataConfig.Abstractions;

public abstract class MigrateTableField
{
	public string? Id { get; }

	public string? Name { get; }

	public FieldType FieldType { get; }

	public bool IsIndex { get; set; }

	public FieldOrder Order { get; set; }

	public string? DefaultValue { get; set; }

	public int? Length { get; set; }

	public bool Nullable { get; set; } = true;

	public bool IndexUnique { get; set; } = true;

	public bool ExpandDateTime { get; set; } = true;

	public IEnumerable<IDataMigrationProvider> DataMigrationProviders { get; }

	public string TableId { get; }

	public DbType DbType => FieldType switch
	{
		FieldType.数值 => DbType.Decimal, 
		FieldType.日期 => DbType.DateTime, 
		_ => DbType.String, 
	};

	protected MigrateTableField(string? id, string? name, FieldType fieldType, IEnumerable<IDataMigrationProvider> dataMigrationProviders, string tableId)
	{
		Id = id;
		Name = name;
		FieldType = fieldType;
		DataMigrationProviders = dataMigrationProviders;
		TableId = tableId;
	}

	public void SetIndex(TableColumnDefine define)
	{
		if (IsIndex)
		{
			define.SetIndex(Id ?? Name, 0, Order == FieldOrder.Desc, IndexUnique);
		}
	}

	public void SetIndex(SourceTableColumnDefine define)
	{
		if (IsIndex)
		{
			define.SetIndex(Id ?? Name, 0, Order == FieldOrder.Desc, IndexUnique);
		}
	}

	public string? GetRawType(SourceTableColumnBuilder builder)
	{
		return FieldType switch
		{
			FieldType.数值 => builder.Type(DbType, builder.Precision, builder.Scale), 
			FieldType.日期 => builder.Type(DbType), 
			_ => builder.Type(DbType, Length ?? builder.StringLen), 
		};
	}

	public int GetTypeLength(SourceTableColumnBuilder builder)
	{
		return FieldType switch
		{
			FieldType.数值 => builder.GetDecimalByteLen(builder.Precision), 
			FieldType.日期 => builder.DateTimeLen, 
			_ => Length ?? builder.StringLen, 
		};
	}

	public TableColumnDefine ToDefine(SourceTableColumnBuilder builder, SqlType sqlType, bool destNullable = true)
	{
		TableColumnDefine tableColumnDefine = builder.Column(Name, GetRawType(builder), destNullable, GetTypeLength(builder));
		tableColumnDefine.ExpandDateTime = ExpandDateTime && FieldType == FieldType.日期;
		tableColumnDefine.Id = Id;
		if (FieldType != FieldType.数值 && !string.IsNullOrEmpty(DefaultValue))
		{
			if (sqlType == SqlType.MySql && FieldType == FieldType.文本)
			{
				DefaultValue = "_utf8mb4" + WrapString("'" + DefaultValue + "'");
			}
			else
			{
				DefaultValue = WrapString("'" + DefaultValue + "'");
			}
		}
		if (string.IsNullOrEmpty(DefaultValue) && sqlType == SqlType.PostgreSql)
		{
			DefaultValue = null;
		}
		tableColumnDefine.DefaultValue = DefaultValue;
		tableColumnDefine.Nullable = Nullable;
		SetIndex(tableColumnDefine);
		foreach (IDataMigrationProvider dataMigrationProvider in DataMigrationProviders)
		{
			dataMigrationProvider.Modify(TableId, tableColumnDefine);
		}
		if ((sqlType == SqlType.SqlServer || sqlType == SqlType.SqlServerCe) && string.Equals(tableColumnDefine.Type, "text", StringComparison.InvariantCultureIgnoreCase))
		{
			tableColumnDefine.Length = 8001;
		}
		return tableColumnDefine;
	}

	internal static string WrapString(string val)
	{
		val = val.Replace("\n", "\\n");
		if (val.Length > 2 && val.StartsWith('\'') && val.EndsWith('\''))
		{
			string text = val.Substring(1, val.Length - 2).Replace("\\", "\\\\");
			val = "'" + text.Replace("'", "''") + "'";
		}
		return val;
	}
}
