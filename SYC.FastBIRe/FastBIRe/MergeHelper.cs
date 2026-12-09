using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Stock.Querying;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class MergeHelper
{
	public SqlType SqlType { get; }

	public IMethodWrapper MethodWrapper { get; }

	public bool UseDerivedExists { get; set; }

	public IEnumerable<WhereItem>? WhereItems { get; set; }

	public static string Wrap(SqlType sqlType, string field)
	{
		return GetMethodWrapper(sqlType).Quto(field);
	}

	public static string? WrapValue<T>(SqlType sqlType, T value)
	{
		return GetMethodWrapper(sqlType).WrapValue(value);
	}

	public static IMethodWrapper GetMethodWrapper(SqlType sqlType)
	{
		return sqlType switch
		{
			SqlType.MySql => (IMethodWrapper)DefaultMethodWrapper.MySql, 
			SqlType.SQLite => DefaultMethodWrapper.Sqlite, 
			SqlType.SqlServer => DefaultMethodWrapper.SqlServer, 
			SqlType.PostgreSql => DefaultMethodWrapper.PostgreSql, 
			_ => throw new NotSupportedException(sqlType.ToString()), 
		};
	}

	public MergeHelper(SqlType sqlType, IMethodWrapper methodWrapper)
	{
		SqlType = sqlType;
		MethodWrapper = methodWrapper;
	}

	public MergeHelper(SqlType sqlType)
		: this(sqlType, GetMethodWrapper(sqlType))
	{
	}

	private string GetFormatter(SourceTableColumnDefine x)
	{
		string field = DefaultDateTimePartNames.GetField(x.Method, x.Field, out var ok);
		if (ok)
		{
			return $"{Wrap("a")}.{Wrap(field)} = {Wrap("b")}.{Wrap(field)}";
		}
		string formatter = GetFormatter(Wrap("b") + "." + Wrap(x.Field), x.Method);
		string formatter2 = GetFormatter(Wrap("a") + "." + Wrap(x.Field), x.Method);
		return formatter + " = " + formatter2;
	}

	private string GetFormatterSelect(SourceTableColumnDefine x)
	{
		if (x.ExpandDateTime)
		{
			string field = DefaultDateTimePartNames.GetField(x.Method, x.Field, out var ok);
			if (ok)
			{
				return Wrap("a") + "." + Wrap(field);
			}
		}
		return x.Raw;
	}

	private string GetTableRef(SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		if (options != null && options.IncludeEffectJoin && options.EffectTable != null)
		{
			if (SqlType != SqlType.SqlServer && SqlType != SqlType.PostgreSql && SqlType != SqlType.SQLite)
			{
				return $"{Wrap(options.EffectTable)} AS {Wrap("b")} INNER JOIN {Wrap(sourceTableDefine.Table)} AS {Wrap("a")} ON {string.Join(" AND ", from x in sourceTableDefine.Columns
					where x.IsGroup
					select GetFormatter(x))}";
			}
			return $"{Wrap(sourceTableDefine.Table)} AS {Wrap("a")} WHERE EXISTS( SELECT 1 FROM {Wrap(options.EffectTable)} AS {Wrap("b")} WHERE {string.Join(" AND ", from x in sourceTableDefine.Columns
				where x.IsGroup
				select GetFormatter(x))})";
		}
		return Wrap(sourceTableDefine.Table) + " AS " + Wrap("a");
	}

	public string CompileUpdateSelect(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		string text = "SELECT " + Wrap("a") + ".* ";
		if (SqlType == SqlType.MySql)
		{
			text += $"FROM {Wrap(destTable)} AS {Wrap("a")} ";
		}
		return text + CompileUpdateSelectCore(destTable, sourceTableDefine, options);
	}

	public string CompileUpdateInnerSelect(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		if (options != null && options.UseView)
		{
			return "\nSELECT * FROM " + Wrap(options.GetUpdateViewName(destTable, sourceTableDefine.Table)) + "\n";
		}
		string tableRef = GetTableRef(sourceTableDefine, options);
		if (SqlType != SqlType.SqlServer)
		{
			if (SqlType != SqlType.PostgreSql)
			{
				if (SqlType != SqlType.SQLite)
				{
					return $"\nSELECT\n    {string.Join(",\n", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => GetFormatterSelect(x) + " AS " + Wrap(x.DestColumn.Field)))}\nFROM {tableRef}\n{((WhereItems == null || !WhereItems.Any()) ? string.Empty : ("WHERE " + string.Join(" AND ", WhereItems.Select((WhereItem x) => x.Raw + " = " + x.Value))))}\nGROUP BY\n    {string.Join(",\n", from x in sourceTableDefine.Columns
						where x.IsGroup
						select GetFormatterSelect(x))}\n";
				}
				return $"\nSELECT\n    {string.Join(",\n", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => GetFormatterSelect(x) + " AS \"" + x.DestColumn.Field + "\""))}\nFROM {tableRef}\n{((WhereItems == null || !WhereItems.Any()) ? string.Empty : ("WHERE " + string.Join(" AND ", WhereItems.Select((WhereItem x) => x.Raw + " = " + x.Value))))}\nGROUP BY\n    {string.Join(",\n", from x in sourceTableDefine.Columns
					where x.IsGroup
					select GetFormatterSelect(x))}\n";
			}
			return $"\nSELECT\n    {string.Join(",\n", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => GetFormatterSelect(x) + " AS \"" + x.DestColumn.Field + "\""))}\nFROM {tableRef}\n{((WhereItems == null || !WhereItems.Any()) ? string.Empty : ("WHERE " + string.Join(" AND ", WhereItems.Select((WhereItem x) => x.Raw + " = " + x.Value))))}\nGROUP BY {string.Join(",\n", from x in sourceTableDefine.Columns
				where x.IsGroup
				select GetFormatterSelect(x))}\n";
		}
		return $"\n\t\tSELECT\n            {string.Join(",\n", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => GetFormatterSelect(x) + " AS " + Wrap(x.DestColumn.Field)))} \n\t\tFROM {tableRef}\n        {((WhereItems == null || !WhereItems.Any()) ? string.Empty : ("WHERE " + string.Join(" AND ", WhereItems.Select((WhereItem x) => x.Raw + " = " + x.Value))))}\n\t\tGROUP BY\n            {string.Join(",\n", from x in sourceTableDefine.Columns
			where x.IsGroup
			select GetFormatterSelect(x))}\n";
	}

	public string CompileUpdateSelectCore(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		GetTableRef(sourceTableDefine, options);
		if (SqlType != SqlType.SqlServer)
		{
			if (SqlType != SqlType.PostgreSql)
			{
				if (SqlType != SqlType.SQLite)
				{
					return $"\n\tINNER JOIN (\n\t\t{CompileUpdateInnerSelect(destTable, sourceTableDefine, options)}\n\t) AS {Wrap("tmp")} ON {string.Join(" AND ", from x in sourceTableDefine.Columns
						where x.IsGroup && !x.OnlySet
						select $"{Wrap("a")}.{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\nAND(\n    {string.Join(" OR ", from x in sourceTableDefine.Columns
						where !x.IsGroup && !x.OnlySet
						select $"{Wrap("a")}.{Wrap(x.DestColumn.Field)} != {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NOT NULL) OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NOT NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NULL)")}\n)\n";
				}
				return $"\nFROM (\n\t\t{CompileUpdateInnerSelect(destTable, sourceTableDefine, options)}\n    ) AS {Wrap("tmp")}\n    WHERE {string.Join(" AND ", from x in sourceTableDefine.Columns
					where x.IsGroup
					select $"\"{destTable}\".{Wrap(x.DestColumn.Field)} ={Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\nAND(\n    {string.Join(" OR ", from x in sourceTableDefine.Columns
					where !x.IsGroup && !x.OnlySet
					select $"{Wrap(destTable)}.{Wrap(x.DestColumn.Field)} != {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NOT NULL) OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NOT NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NULL)")}\n)\n";
			}
			return $"\n\tFROM (\n\t\t{CompileUpdateInnerSelect(destTable, sourceTableDefine, options)}\n\n) AS {Wrap("tmp")}\n    WHERE {string.Join(" AND ", from x in sourceTableDefine.Columns
				where x.IsGroup
				select $"{Wrap("a")}.{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\nAND(\n    {string.Join(" OR ", from x in sourceTableDefine.Columns
				where !x.IsGroup && !x.OnlySet
				select $" {Wrap("a")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} != {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} IS NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} IS NOT NULL) OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} IS NOT NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}{GetConvertMethod(x.Method)} IS NULL)")}\n)\n";
		}
		return $"\nFROM\n\t{Wrap(destTable)} AS {Wrap("a")}\n\tINNER JOIN (\n\t\t{CompileUpdateInnerSelect(destTable, sourceTableDefine, options)}\n\t) AS  {Wrap("tmp")} ON {string.Join(" AND ", from x in sourceTableDefine.Columns
			where x.IsGroup
			select $" {Wrap("a")}.{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\nAND(\n    {string.Join(" OR ", from x in sourceTableDefine.Columns
			where !x.IsGroup && !x.OnlySet
			select $" {Wrap("a")}.{Wrap(x.DestColumn.Field)} != {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NOT NULL) OR ({Wrap("a")}.{Wrap(x.DestColumn.Field)} IS NOT NULL AND {Wrap("tmp")}.{Wrap(x.DestColumn.Field)} IS NULL)")}\n)\n";
		static string GetConvertMethod(ToRawMethod method)
		{
			return "::VARCHAR";
		}
	}

	public virtual string CompileUpdate(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		string value = (((object)options != null && options.NoLock) ? GetNoLockSql() : string.Empty);
		string value2 = (((object)options != null && options.NoLock) ? GetNoLockRestoreSql() : string.Empty);
		GetTableRef(sourceTableDefine, options);
		if (SqlType != SqlType.SqlServer)
		{
			if (SqlType != SqlType.PostgreSql)
			{
				if (SqlType != SqlType.SQLite)
				{
					return $"\n{value}\nUPDATE {Wrap(destTable)} AS {Wrap("a")}\n{CompileUpdateSelectCore(destTable, sourceTableDefine, options)}\nSET\n    {string.Join(",\n", from x in sourceTableDefine.Columns
						where !x.IsGroup
						select $"{Wrap("a")}.{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")};\n{value2}\n";
				}
				return $"\n{value}\nUPDATE\n    {Wrap(destTable)}\nSET\n    {string.Join(",\n", from x in sourceTableDefine.Columns
					where !x.IsGroup
					select $"{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.\"{x.DestColumn.Field}\"")}\n{CompileUpdateSelectCore(destTable, sourceTableDefine, options)};\n{value2}\n";
			}
			return $"\n{value}\nUPDATE\n\t{Wrap(destTable)} AS {Wrap("a")}\nSET\n    {string.Join(",\n", from x in sourceTableDefine.Columns
				where !x.IsGroup && !x.OnlySet
				select $"{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\n{CompileUpdateSelectCore(destTable, sourceTableDefine, options)};\n{value2}\n";
		}
		return $"\n{value}\nUPDATE\n\t{Wrap(destTable)}\nSET\n    {string.Join(",\n", from x in sourceTableDefine.Columns
			where !x.IsGroup
			select $"{Wrap(x.DestColumn.Field)} = {Wrap("tmp")}.{Wrap(x.DestColumn.Field)}")}\n{CompileUpdateSelectCore(destTable, sourceTableDefine, options)};\n{value2}\n";
	}

	public string GetNoLockRestoreSql()
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "SET TRANSACTION ISOLATION LEVEL READ COMMITTED;\n";
		case SqlType.MySql:
			return "SET SESSION TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;\n";
		case SqlType.SQLite:
			return "PRAGMA read_uncommitted = 0;\n";
		case SqlType.PostgreSql:
			return "SET SESSION CHARACTERISTICS AS TRANSACTION ISOLATION LEVEL READ COMMITTED;\n";
		default:
			return string.Empty;
		}
	}

	public string GetNoLockSql()
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;\n";
		case SqlType.MySql:
			return "SET SESSION TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;\n";
		case SqlType.SQLite:
			return "PRAGMA read_uncommitted = 1;\n";
		case SqlType.PostgreSql:
			return "SET SESSION CHARACTERISTICS AS TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;\n";
		default:
			return string.Empty;
		}
	}

	public string CompileInsertSelect(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		string text = "SELECT " + string.Join(",", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => GetFormatterSelect(x) + " AS " + Wrap(x.DestColumn.Field))) + "\n";
		int num;
		if (SqlType == SqlType.SQLite)
		{
			num = (sourceTableDefine.Columns.Any((SourceTableColumnDefine x) => x.IsGroup && x.Method == ToRawMethod.None) ? 1 : 0);
			if (num != 0)
			{
				text += "FROM (SELECT * ";
			}
		}
		else
		{
			num = 0;
		}
		text = text + "FROM " + GetTableRef(sourceTableDefine, options) + "\n";
		if (num != 0)
		{
			text += $") AS {Wrap("a")} LEFT JOIN {Wrap(destTable)} AS {Wrap("c")} ON {string.Join(" AND ", from x in sourceTableDefine.Columns
				where x.IsGroup
				select $"{x.Raw} = {Wrap("c")}.{Wrap(x.DestColumn.Field)}")}\n                          WHERE {string.Join(" AND ", from x in sourceTableDefine.Columns
				where x.IsGroup && x.Method == ToRawMethod.None
				select Wrap("c") + "." + Wrap(x.DestColumn.Field) + " IS NULL")}\n";
		}
		else
		{
			text += $"{(((SqlType == SqlType.SqlServer || SqlType == SqlType.PostgreSql || SqlType == SqlType.SQLite) && (object)options != null && options.IncludeEffectJoin) ? "AND" : "WHERE")} {((WhereItems == null || !WhereItems.Any()) ? string.Empty : ("(" + string.Join(" AND ", WhereItems.Select((WhereItem x) => x.Raw + " = " + x.Value)) + ")"))} {((WhereItems == null || !WhereItems.Any()) ? string.Empty : "AND")}";
			text += $"\n                NOT EXISTS(\n                    SELECT 1 AS {Wrap("tmp")} \n                    FROM {Wrap(destTable)} AS {Wrap("c")}\n                    WHERE {string.Join(" AND ", from x in sourceTableDefine.Columns
				where x.IsGroup
				select $"{GetFormatterSelect(x)} = {Wrap("c")}.{Wrap(x.DestColumn.Field)}")}\n                )";
		}
		return text + "GROUP BY " + string.Join(",", from x in sourceTableDefine.Columns
			where x.IsGroup
			select GetFormatterSelect(x)) + ";\n";
	}

	public virtual string CompileInsert(string destTable, SourceTableDefine sourceTableDefine, CompileOptions? options = null)
	{
		string text = $"INSERT INTO {Wrap(destTable)}({string.Join(", ", sourceTableDefine.Columns.Select((SourceTableColumnDefine x) => Wrap(x.DestColumn.Field)))})\n";
		text = ((!(options != null) || !options.UseView) ? (text + CompileInsertSelect(destTable, sourceTableDefine, options)) : (text + "SELECT * FROM " + Wrap(options.GetInsertViewName(destTable, sourceTableDefine.Table)) + "\n"));
		return text + (((object)options != null && options.NoLock) ? GetNoLockRestoreSql() : string.Empty);
	}

	public string JoinString(string left, string right)
	{
		if (SqlType == SqlType.SQLite || SqlType == SqlType.PostgreSql)
		{
			return left + " || " + right;
		}
		if (SqlType == SqlType.SqlServer)
		{
			return left + " + " + right;
		}
		return $"CONCAT({left},{right})";
	}

	public string GetFormatter(string @ref, ToRawMethod method)
	{
		return method switch
		{
			ToRawMethod.Year => GetYearFormatter(@ref), 
			ToRawMethod.Month => GetMonthFormatter(@ref), 
			ToRawMethod.Day => GetDayFormatter(@ref), 
			ToRawMethod.Hour => GetHourFormatter(@ref), 
			ToRawMethod.Minute => GetMinuteFormatter(@ref), 
			ToRawMethod.Week => GetWeekFormatter(@ref), 
			ToRawMethod.Quarter => GetQuarterFormatter(@ref), 
			_ => @ref, 
		};
	}

	public string GetQuarterFormatter(string @ref)
	{
		if (SqlType == SqlType.SQLite)
		{
			return $"\n    STRFTIME('%Y', {@ref})||'-'||(CASE \n        WHEN COALESCE(NULLIF((SUBSTR({@ref}, 4, 2) - 1) / 3, 0), 4) < 10 \n        THEN '0' || COALESCE(NULLIF((SUBSTR({@ref}, 4, 2) - 1) / 3, 0), 4)\n        ELSE COALESCE(NULLIF((SUBSTR({@ref}, 4, 2) - 1) / 3, 0), 4)\n    END)||'-01 00:00:00'\n";
		}
		if (SqlType == SqlType.SqlServer)
		{
			return "DATEADD(qq, DATEDIFF(qq, 0, " + @ref + "), 0)";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('quarter', " + @ref + "::TIMESTAMP)";
		}
		return $"CONCAT(DATE_FORMAT(LAST_DAY(MAKEDATE(EXTRACT(YEAR FROM {@ref}),1) + interval QUARTER({@ref})*3-3 month),'%Y-%m-'),'01')";
	}

	public string GetWeekFormatter(string @ref)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "date(" + @ref + ", 'weekday 0', '-6 day')||' 00:00:00'";
		}
		if (SqlType == SqlType.SqlServer)
		{
			return "DATEADD(WEEK, DATEDIFF(WEEK, 0, CONVERT(DATETIME, " + @ref + ", 120) - 1), 0)";
		}
		if (SqlType != SqlType.PostgreSql)
		{
			return $"DATE_FORMAT(DATE_SUB({@ref}, INTERVAL WEEKDAY({@ref}) DAY),'%Y-%m-%d')";
		}
		return $"date_trunc('day',{@ref}::timestamp) - ((EXTRACT(DOW FROM {@ref}::TIMESTAMP)::INTEGER+6)%7 || ' days')::INTERVAL";
	}

	public string GetYearFormatter(string @ref)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR(4)," + @ref + " ,120)";
		}
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y-01-01 00:00:00', " + @ref + ")";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('year'," + @ref + ")";
		}
		return "LEFT(" + @ref + ",4)";
	}

	public string GetMonthFormatter(string @ref)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR(7)," + @ref + " ,120)";
		}
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y-%m-01 00:00:00', " + @ref + ")";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('month'," + @ref + ")";
		}
		return "LEFT(" + @ref + ",7)";
	}

	public string GetDayFormatter(string @ref)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR(10)," + @ref + " ,120)";
		}
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y-%m-%d 00:00:00', " + @ref + ")";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('day'," + @ref + ")";
		}
		return "LEFT(" + @ref + ",10)";
	}

	public string GetHourFormatter(string @ref)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR(13)," + @ref + " ,120)";
		}
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y-%m-%d %H:00:00', " + @ref + ")";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('hour'," + @ref + ")";
		}
		return "LEFT(" + @ref + ",13)";
	}

	public string GetMinuteFormatter(string @ref)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR(16)," + @ref + " ,120)";
		}
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y-%m-%d %H:%M:00', " + @ref + ")";
		}
		if (SqlType == SqlType.PostgreSql)
		{
			return "date_trunc('minute'," + @ref + ")";
		}
		return "LEFT(" + @ref + ",16)";
	}

	protected string GetFormatString(ToRawMethod method, string fieldName, bool quto)
	{
		string text = GetRef(fieldName, quto);
		switch (method)
		{
		case ToRawMethod.Year:
		{
			string yearFormatter = GetYearFormatter(text);
			if (SqlType == SqlType.PostgreSql || SqlType == SqlType.SQLite)
			{
				return yearFormatter;
			}
			return JoinString(yearFormatter, "'-01-01 00:00:00'");
		}
		case ToRawMethod.Day:
		{
			string dayFormatter = GetDayFormatter(text);
			if (SqlType == SqlType.SQLite || SqlType == SqlType.PostgreSql)
			{
				return dayFormatter;
			}
			return JoinString(dayFormatter, "' 00:00:00'");
		}
		case ToRawMethod.Hour:
		{
			string hourFormatter = GetHourFormatter(text);
			if (SqlType == SqlType.PostgreSql || SqlType == SqlType.SQLite)
			{
				return hourFormatter;
			}
			return JoinString(hourFormatter, "':00:00'");
		}
		case ToRawMethod.Minute:
		{
			string minuteFormatter = GetMinuteFormatter(text);
			if (SqlType == SqlType.PostgreSql || SqlType == SqlType.SQLite)
			{
				return minuteFormatter;
			}
			return JoinString(minuteFormatter, "':00'");
		}
		case ToRawMethod.Second:
			return text;
		case ToRawMethod.Month:
		{
			string monthFormatter = GetMonthFormatter(text);
			if (SqlType == SqlType.PostgreSql || SqlType == SqlType.SQLite)
			{
				return monthFormatter;
			}
			return JoinString(monthFormatter, "'-01 00:00:00'");
		}
		default:
			throw new NotSupportedException(method.ToString());
		}
	}

	public string GetRef(string field, bool quto)
	{
		if (!quto)
		{
			return field;
		}
		return MethodWrapper.Quto(field);
	}

	public virtual string ToRaw(ToRawMethod method, string field, bool quto)
	{
		switch (method)
		{
		case ToRawMethod.Now:
			return new FunctionMapper(SqlType).Now();
		case ToRawMethod.Min:
			return "MIN(" + GetRef(field, quto) + ")";
		case ToRawMethod.Max:
			return "MAX(" + GetRef(field, quto) + ")";
		case ToRawMethod.Count:
			return "COUNT(" + GetRef(field, quto) + ")";
		case ToRawMethod.DistinctCount:
			return "COUNT(DISTINCT " + GetRef(field, quto) + ")";
		case ToRawMethod.Sum:
			return "SUM(" + GetRef(field, quto) + ")";
		case ToRawMethod.Avg:
			return "AVG(" + GetRef(field, quto) + ")";
		case ToRawMethod.Year:
		case ToRawMethod.Month:
		case ToRawMethod.Day:
		case ToRawMethod.Hour:
		case ToRawMethod.Minute:
		case ToRawMethod.Second:
			return GetFormatString(method, field, quto);
		case ToRawMethod.Quarter:
			return GetQuarterFormatter(GetRef(field, quto));
		case ToRawMethod.Week:
			return GetWeekFormatter(GetRef(field, quto));
		default:
			if (!quto)
			{
				return field;
			}
			return MethodWrapper.WrapValue(field);
		}
	}

	public virtual string Wrap(string obj)
	{
		return MethodWrapper.Quto(obj);
	}
}
