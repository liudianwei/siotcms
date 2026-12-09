using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class SourceTableColumnBuilder
{
	public const int DefaultStringLen = 191;

	public const int DefaultNumberLen = 13;

	public const int DefaultSqliteNumberLen = 16;

	public const int DefaultDateTimeLen = 8;

	public const int DefaultSqliteDateTimeLen = 23;

	public MergeHelper Helper { get; }

	public string? SourceAlias { get; }

	public string? SourceAliasQuto { get; }

	public string? DestAlias { get; }

	public string? DestAliasQuto { get; }

	public int StringLen { get; set; } = 191;

	public int DateTimeLen { get; set; } = 8;

	public int NumberLen { get; set; }

	public int Precision { get; set; } = 25;

	public int Scale { get; set; } = 5;

	public SourceTableColumnBuilder(MergeHelper helper, string? sourceAlias = null, string? destAlias = null)
	{
		Helper = helper;
		SourceAlias = sourceAlias;
		DestAlias = destAlias;
		NumberLen = ((helper.SqlType == SqlType.SQLite) ? 16 : 13);
		DateTimeLen = ((helper.SqlType == SqlType.SQLite) ? 23 : 8);
		if (!string.IsNullOrEmpty(sourceAlias))
		{
			SourceAliasQuto = helper.Wrap(sourceAlias);
		}
		if (!string.IsNullOrEmpty(destAlias))
		{
			DestAliasQuto = helper.Wrap(destAlias);
		}
	}

	public WhereItem WhereRaw(string field, ToRawMethod method, string rawValue)
	{
		string field2 = (string.IsNullOrEmpty(SourceAlias) ? string.Empty : (Helper.Wrap(SourceAlias) + "." + Helper.Wrap(field)));
		string raw = Helper.ToRaw(method, field2, quto: false);
		string value = Helper.ToRaw(method, rawValue, quto: false);
		return new WhereItem(field, raw, value);
	}

	public WhereItem Where(string field, ToRawMethod method, object value)
	{
		return WhereRaw(field, method, Helper.MethodWrapper.WrapValue(value));
	}

	public string? Type(DbType dbType, params object[] formatArgs)
	{
		string rt = DatabaseReader.FindDataTypesByDbType(Helper.SqlType, dbType).TypeName;
		if (string.IsNullOrEmpty(rt))
		{
			return null;
		}
		DataType dataType = DatabaseReader.GetDataTypes(Helper.SqlType).FirstOrDefault((DataType x) => string.Equals(x.TypeName, rt, StringComparison.OrdinalIgnoreCase));
		if (dataType == null)
		{
			return rt;
		}
		if (dbType == DbType.String && !dataType.CreateFormat.Contains("{0}"))
		{
			return dataType.TypeName;
		}
		return string.Format(dataType.CreateFormat, formatArgs);
	}

	public void FillColumns(IEnumerable<SourceTableColumnDefine> columns, DatabaseTable sourceTable, DatabaseTable destTable)
	{
		FillColumns(columns, sourceTable);
		FillColumns(columns.Select((SourceTableColumnDefine x) => x.DestColumn), destTable);
	}

	public void FillColumns(IEnumerable<TableColumnDefine> columns, DatabaseTable table)
	{
		foreach (TableColumnDefine column in columns)
		{
			DatabaseColumn databaseColumn = table.FindColumn(column.Field);
			if (databaseColumn != null)
			{
				column.Type = databaseColumn.DbDataType;
			}
		}
	}

	public IEnumerable<TableColumnDefine> CloneWith(IEnumerable<TableColumnDefine> sources, Func<TableColumnDefine, TableColumnDefine> define)
	{
		foreach (TableColumnDefine source in sources)
		{
			TableColumnDefine tableColumnDefine = new TableColumnDefine(source.Field, source.Raw, source.RawFormat, source.OnlySet)
			{
				Type = source.Type,
				Id = source.Id
			};
			if (define(tableColumnDefine) != null)
			{
				yield return tableColumnDefine;
			}
		}
	}

	public IEnumerable<SourceTableColumnDefine> CloneWith(IEnumerable<SourceTableColumnDefine> sources, Func<SourceTableColumnDefine, SourceTableColumnDefine> define)
	{
		foreach (SourceTableColumnDefine source in sources)
		{
			SourceTableColumnDefine sourceTableColumnDefine = new SourceTableColumnDefine(source.Field, source.Raw, source.IsGroup, source.DestColumn, source.Method, source.Raw, source.OnlySet)
			{
				Type = source.Type,
				Id = source.Id
			};
			if (define(sourceTableColumnDefine) != null)
			{
				yield return sourceTableColumnDefine;
			}
		}
	}

	public TableColumnDefine Column(string field, string? type = null, bool destNullable = true, int length = 0, string? id = null, string? indexGroup = null, int indexOrder = 0)
	{
		string text = (string.IsNullOrEmpty(DestAlias) ? Helper.Wrap(field) : (Helper.Wrap("{0}") + "." + Helper.Wrap(field)));
		string raw = string.Format(text, SourceAlias);
		return new TableColumnDefine(field, raw, text)
		{
			Type = type,
			Nullable = destNullable,
			Length = length,
			Id = id,
			IndexGroup = indexGroup,
			IndexOrder = indexOrder
		};
	}

	public SourceTableColumnDefine Method(string field, ToRawMethod method, TableColumnDefine destColumn, bool isGroup = false, bool onlySet = false, string? type = null, bool sourceNullable = true, int length = 0)
	{
		string arg = string.Format(string.IsNullOrEmpty(SourceAlias) ? string.Empty : (Helper.Wrap("{0}") + "." + Helper.Wrap(field)), SourceAlias);
		string text = Helper.ToRaw(method, "{0}", quto: false);
		string raw = string.Format(text, arg);
		return new SourceTableColumnDefine(field, raw, isGroup, destColumn, method, text, onlySet)
		{
			Type = type,
			Nullable = sourceNullable,
			Length = length
		};
	}

	public SourceTableColumnDefine MethodRaw(string destField, string rawFormat, string? field = null, bool isGroup = false, bool onlySet = false, string? type = null, string? destFieldType = null, bool sourceNullable = true, bool destNullable = true, int length = 0, int destLength = 0)
	{
		string arg = string.Format(string.IsNullOrEmpty(SourceAlias) ? string.Empty : (Helper.Wrap("{0}") + "." + Helper.Wrap(field)), SourceAlias);
		string raw = string.Format(rawFormat, arg);
		return new SourceTableColumnDefine(field, raw, isGroup, Column(destField, destFieldType, destNullable, destLength), ToRawMethod.Unknow, rawFormat, onlySet)
		{
			Type = type,
			Nullable = sourceNullable,
			Length = length
		};
	}

	public SourceTableColumnDefine Method(string field, string destField, ToRawMethod method, bool isGroup = false, bool onlySet = false, string? type = null, string? destFieldType = null, bool sourceNullable = true, bool destNullable = true, int length = 0, int destLength = 0)
	{
		string arg = string.Format(string.IsNullOrEmpty(SourceAlias) ? string.Empty : (Helper.Wrap("{0}") + "." + Helper.Wrap(field)), SourceAlias);
		string text = Helper.ToRaw(method, "{0}", quto: false);
		string raw = string.Format(text, arg);
		return new SourceTableColumnDefine(field, raw, isGroup, Column(destField, destFieldType, destNullable, destLength), method, text, onlySet)
		{
			Type = type,
			Nullable = sourceNullable,
			Length = length
		};
	}

	private static bool NeedString(ToRawMethod method)
	{
		if ((uint)(method - 13) <= 1u)
		{
			return true;
		}
		return false;
	}

	private static bool IsAggerMethod(ToRawMethod method)
	{
		if ((uint)(method - 7) <= 7u)
		{
			return true;
		}
		return false;
	}

	public int GetDecimalByteLen(int len)
	{
		if (Helper.SqlType == SqlType.SqlServer || Helper.SqlType == SqlType.SqlServerCe)
		{
			return (len + 1) / 2 + 1;
		}
		return (len / 9 + 1) * 4;
	}

	public SourceTableColumnDefine DateTime(string field, string destField, ToRawMethod method, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true)
	{
		return Method(field, destField, method, isGroup, onlySet, Type(DbType.DateTime), Type(DbType.DateTime), sourceNullable, destNullable, DateTimeLen, DateTimeLen);
	}

	public SourceTableColumnDefine Decimal(string field, string destField, ToRawMethod method, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true, int? precision = null, int? scale = null)
	{
		bool flag = IsAggerMethod(method);
		return Method(field, destField, method, isGroup, onlySet, Type(DbType.Decimal, precision ?? Precision, scale ?? Scale), flag ? Type(DbType.String, StringLen) : Type(DbType.Decimal, precision ?? Precision, scale ?? Scale), sourceNullable, destNullable, GetDecimalByteLen(precision ?? Precision), flag ? StringLen : NumberLen);
	}

	public SourceTableColumnDefine String(string field, string destField, ToRawMethod method, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true, int? len = null)
	{
		return Method(field, destField, method, isGroup, onlySet, Type(DbType.String, len ?? StringLen), IsAggerMethod(method) ? Type(DbType.String, len ?? StringLen) : Type(DbType.String, len ?? StringLen), sourceNullable, destNullable, len ?? StringLen, len ?? StringLen);
	}

	public SourceTableColumnDefine DateTimeRaw(string destField, string rawFormat, string? field = null, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true)
	{
		return MethodRaw(destField, rawFormat, field, isGroup, onlySet, Type(DbType.DateTime), Type(DbType.DateTime), sourceNullable, destNullable, DateTimeLen, DateTimeLen);
	}

	public SourceTableColumnDefine DecimalRaw(string destField, string rawFormat, string? field = null, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true, int? precision = null, int? scale = null, bool needString = true)
	{
		return MethodRaw(destField, rawFormat, field, isGroup, onlySet, Type(DbType.Decimal, precision ?? Precision, scale ?? Scale), needString ? Type(DbType.String, StringLen) : Type(DbType.Decimal, precision ?? Precision, scale ?? Scale), sourceNullable, destNullable, GetDecimalByteLen(precision ?? Precision), needString ? StringLen : NumberLen);
	}

	public SourceTableColumnDefine StringRaw(string destField, string rawFormat, string? field = null, bool isGroup = false, bool onlySet = false, bool sourceNullable = true, bool destNullable = true, int? len = null)
	{
		return MethodRaw(destField, rawFormat, field, isGroup, onlySet, Type(DbType.String, len ?? StringLen), Type(DbType.String, len ?? StringLen), sourceNullable, destNullable, len ?? StringLen, len ?? StringLen);
	}
}
