using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Ao.Stock.Querying;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class FunctionMapper
{
	private static readonly Regex qutoRegex = new Regex("(?<!\\\\)\"", RegexOptions.Compiled);

	private static readonly Regex methodNameRegex = new Regex("(?<![\\\"'])\\b[A-Za-z]+\\b(?=\\()", RegexOptions.Compiled);

	public IMethodWrapper MethodWrapper { get; }

	public SqlType SqlType { get; }

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Regex GetQutoRegex()
	{
		return qutoRegex;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Regex GetMethodNameRegex()
	{
		return methodNameRegex;
	}

	public FunctionMapper(SqlType sqlType)
	{
		SqlType = sqlType;
		MethodWrapper = MergeHelper.GetMethodWrapper(sqlType);
	}

	private string CastMySql(string input, DbType dbType)
	{
		switch (dbType)
		{
		case DbType.AnsiString:
		case DbType.Guid:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return "CAST(" + input + " AS CHAR)";
		case DbType.Date:
			return "CAST(" + input + " AS DATE)";
		case DbType.DateTime:
		case DbType.DateTime2:
		case DbType.DateTimeOffset:
			return "CAST(" + input + " AS DATETIME)";
		case DbType.Decimal:
			return "CAST(" + input + " AS DECIMAL)";
		case DbType.Double:
			return "CAST(" + input + " AS DOUBLE)";
		case DbType.Byte:
		case DbType.Boolean:
		case DbType.Int16:
		case DbType.Int32:
		case DbType.Int64:
		case DbType.SByte:
			return "CAST(" + input + " AS SIGNED)";
		case DbType.Single:
			return "CAST(" + input + " AS FLOAT)";
		case DbType.Time:
			return "CAST(" + input + " AS TIME)";
		case DbType.UInt16:
		case DbType.UInt32:
		case DbType.UInt64:
			return "CAST(" + input + " AS UNSIGNED)";
		default:
			return input;
		}
	}

	private string CastPostgresql(string input, DbType dbType)
	{
		switch (dbType)
		{
		case DbType.Guid:
			return input + "::UUID";
		case DbType.AnsiString:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return input + "::VARCHAR";
		case DbType.Date:
			return input + "::DATE";
		case DbType.DateTime:
		case DbType.DateTime2:
		case DbType.DateTimeOffset:
			return input + "::TIMESTAMP";
		case DbType.Decimal:
		case DbType.Double:
			return input + "::DECIMAL";
		case DbType.Byte:
		case DbType.Boolean:
		case DbType.Int16:
		case DbType.SByte:
			return input + "::SMALLINT";
		case DbType.Int32:
			return input + "::INT";
		case DbType.Int64:
		case DbType.UInt16:
		case DbType.UInt32:
		case DbType.UInt64:
			return input + "::BIGINT";
		case DbType.Single:
			return input + "::FLOAT";
		case DbType.Time:
			return input + "::TIME";
		default:
			return input;
		}
	}

	private string CastSqlServer(string input, DbType dbType)
	{
		switch (dbType)
		{
		case DbType.AnsiString:
		case DbType.Guid:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return "CONVERT(VARCHAR," + input + ",120)";
		case DbType.Date:
			return "CONVERT(DATE," + input + ",120)";
		case DbType.DateTime2:
			return "CONVERT(DATETIME2," + input + ",120)";
		case DbType.DateTime:
		case DbType.DateTimeOffset:
			return "CONVERT(DATETIME," + input + ",120)";
		case DbType.Decimal:
		case DbType.Double:
			return "CONVERT(DECIMAL," + input + ",120)";
		case DbType.Byte:
		case DbType.Boolean:
		case DbType.Int16:
		case DbType.Int32:
		case DbType.SByte:
			return "CONVERT(INT," + input + ",120)";
		case DbType.Int64:
		case DbType.UInt16:
		case DbType.UInt32:
		case DbType.UInt64:
			return "CONVERT(BIGINT," + input + ",120)";
		case DbType.Single:
			return "CONVERT(FLOAT," + input + ",120)";
		case DbType.Time:
			return "CONVERT(TIME," + input + ",120)";
		default:
			return input;
		}
	}

	private string CastSqlite(string input, DbType dbType)
	{
		switch (dbType)
		{
		case DbType.AnsiString:
		case DbType.Guid:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return "CAST(" + input + " AS TEXT)";
		case DbType.Date:
		case DbType.DateTime:
		case DbType.Time:
		case DbType.DateTime2:
		case DbType.DateTimeOffset:
			return "CAST(" + input + " AS DATETIME)";
		case DbType.Decimal:
		case DbType.Double:
		case DbType.Single:
			return "CAST(" + input + " AS REAL)";
		case DbType.Byte:
		case DbType.Boolean:
		case DbType.Int16:
		case DbType.Int32:
		case DbType.Int64:
		case DbType.SByte:
		case DbType.UInt16:
		case DbType.UInt32:
		case DbType.UInt64:
			return "CAST(" + input + " AS INTEGER)";
		default:
			return input;
		}
	}

	public string? Cast(string input, DbType dbType)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return CastSqlServer(input, dbType);
		case SqlType.MySql:
			return CastMySql(input, dbType);
		case SqlType.SQLite:
			return CastSqlite(input, dbType);
		case SqlType.PostgreSql:
			return CastPostgresql(input, dbType);
		default:
			return null;
		}
	}

	public string? Value<T>(T value)
	{
		string text = MethodWrapper.WrapValue(value);
		if ((value is string && text != null && SqlType == SqlType.SqlServer) || SqlType == SqlType.SqlServerCe)
		{
			text = "N" + text;
		}
		return text;
	}

	public string PartitionBy(params string[] areas)
	{
		return "PARTITION BY " + string.Join(",", areas);
	}

	public string Over(string inner)
	{
		return "OVER(" + inner + ")";
	}

	public string Quto(string name)
	{
		return MethodWrapper.Quto(name);
	}

	public string Bracket(string input)
	{
		return "(" + input + ")";
	}

	public string IsNull(string input)
	{
		return "ISNULL(" + input + ")";
	}

	public string RowNumber(string? orderby = null)
	{
		if (string.IsNullOrEmpty(orderby))
		{
			orderby = "(SELECT NULL)";
		}
		return "ROW_NUMBER() OVER (ORDER BY " + orderby + ")";
	}

	public string Rank(string? orderby = null)
	{
		if (string.IsNullOrEmpty(orderby))
		{
			orderby = "(SELECT NULL)";
		}
		return "RANK() OVER (ORDER BY " + orderby + ")";
	}

	public string? Version()
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "@@VERSION";
		case SqlType.MySql:
		case SqlType.PostgreSql:
			return "VERSION()";
		case SqlType.SQLite:
			return "sqlite_version()";
		default:
			return null;
		}
	}

	public string Coalesce(string input, string nullIf)
	{
		if (SqlType != SqlType.SQLite)
		{
			return $"COALESCE({input}, {nullIf})";
		}
		return $"IFNULL({input}, {nullIf})";
	}

	public string? Map(SQLFunctions func, params string[] args)
	{
		return func switch
		{
			SQLFunctions.Date => Date(args[0], args[1], args[2]), 
			SQLFunctions.DateDif => DateDif(args[0], args[1], args[2]), 
			SQLFunctions.Day => Day(args[0]), 
			SQLFunctions.Year => Year(args[0]), 
			SQLFunctions.Month => Month(args[0]), 
			SQLFunctions.Minute => Minute(args[0]), 
			SQLFunctions.Second => Second(args[0]), 
			SQLFunctions.NetWorkDays => NetWorkDays(args[0], args[1], args.Skip(2)), 
			SQLFunctions.Now => Now(), 
			SQLFunctions.ToDay => ToDay(), 
			SQLFunctions.Days => Days(args[0], args[1]), 
			SQLFunctions.Weakday => Weakday(args[0], args[1]), 
			SQLFunctions.WeakNum => WeakNum(args[0]), 
			SQLFunctions.WorkDay => WorkDay(args[0], args[1], args.Skip(2)), 
			SQLFunctions.Abs => Abs(args[0]), 
			SQLFunctions.Rand => Rand(), 
			SQLFunctions.RandBetween => RandBetween(args[0], args[1]), 
			SQLFunctions.Round => Round(args[0], args[1]), 
			SQLFunctions.RoundUp => RoundUp(args[0], args[1]), 
			SQLFunctions.RoundDown => RoundDown(args[0], args[1]), 
			SQLFunctions.Sum => Sum(args), 
			SQLFunctions.Count => Count(args), 
			SQLFunctions.CountA => CountA(args), 
			SQLFunctions.Average => Average(args), 
			SQLFunctions.Max => Max(args), 
			SQLFunctions.Min => Min(args), 
			SQLFunctions.Median => Median(args), 
			SQLFunctions.Char => Char(args[1]), 
			SQLFunctions.Concatenate => Concatenate(args), 
			SQLFunctions.Left => Left(args[0], args[1]), 
			SQLFunctions.Right => Right(args[0], args[1]), 
			SQLFunctions.Len => Len(args[0]), 
			SQLFunctions.Lower => Lower(args[0]), 
			SQLFunctions.Mid => Mid(args[0], args[1], args[2]), 
			SQLFunctions.Replace => Replace(args[0], args[1], args[2], args[3]), 
			SQLFunctions.ToDate => ToDate(args[0]), 
			SQLFunctions.Trim => Trim(args[0]), 
			SQLFunctions.Upper => Upper(args[0]), 
			SQLFunctions.If => If(args[0], args[1], args[2]), 
			SQLFunctions.True => True(), 
			SQLFunctions.False => False(), 
			SQLFunctions.And => And(args), 
			SQLFunctions.Or => Or(args), 
			SQLFunctions.Not => Not(args[0]), 
			SQLFunctions.Bracket => Bracket(args[0]), 
			SQLFunctions.DateAdd => DateAdd(args[0], args[1], (DateTimeUnit)Enum.Parse(typeof(DateTimeUnit), args[2])), 
			SQLFunctions.IsNull => IsNull(args[0]), 
			SQLFunctions.Like => Like(args[0]), 
			SQLFunctions.Reverse => Reverse(args[0]), 
			SQLFunctions.DayOfYear => DayOfYear(args[0]), 
			SQLFunctions.LastDay => LastDay(args[0]), 
			SQLFunctions.MinC => MinC(args[0]), 
			SQLFunctions.MaxC => MaxC(args[0]), 
			SQLFunctions.AverageC => AverageC(args[0]), 
			SQLFunctions.SumC => SumC(args[0]), 
			SQLFunctions.CountC => CountC(args[0]), 
			SQLFunctions.DistinctCountC => DistinctCountC(args[0]), 
			SQLFunctions.Coalesce => Coalesce(args[0], args[1]), 
			SQLFunctions.RowNumber => RowNumber((args.Length != 0) ? args[0] : null), 
			SQLFunctions.Rank => Rank((args.Length != 0) ? args[0] : null), 
			SQLFunctions.ACos => ACos(args[0]), 
			SQLFunctions.ASin => ASin(args[0]), 
			SQLFunctions.ATan => ATan(args[0]), 
			SQLFunctions.ATan2 => ATan2(args[0], args[2]), 
			SQLFunctions.Cos => Cos(args[0]), 
			SQLFunctions.Sin => Sin(args[0]), 
			SQLFunctions.Cot => Cot(args[0]), 
			SQLFunctions.Degress => Degress(args[0]), 
			SQLFunctions.Exp => Exp(args[0]), 
			SQLFunctions.Ln => Ln(args[0]), 
			SQLFunctions.PI => PI(), 
			SQLFunctions.Pow => Pow(args[0], args[1]), 
			SQLFunctions.Sqrt => Sqrt(args[0]), 
			SQLFunctions.Log => Log(args[0], (args.Length > 1) ? args[1] : null), 
			_ => null, 
		};
	}

	public string? LastDay(string date)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "DATEADD(day, -1, DATEADD(month, DATEDIFF(month, 0, " + date + ") + 1, 0))";
		case SqlType.MySql:
			return "LAST_DAY(" + date + ")";
		case SqlType.SQLite:
			return "DATE(strftime('%Y-%m-', " + date + ") || '01', '+1 month', '-1 day')";
		case SqlType.PostgreSql:
			return "DATE_TRUNC('month', " + date + ") + INTERVAL '1 month - 1 day'";
		default:
			return null;
		}
	}

	public string? DayOfYear(string date)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "DATEPART(dayofyear, " + date + ")";
		case SqlType.MySql:
			return "DAYOFYEAR(" + date + ")";
		case SqlType.SQLite:
			return "STRFTIME('%j', " + date + ")";
		case SqlType.PostgreSql:
			return "EXTRACT(DOY FROM " + date + ")";
		default:
			return null;
		}
	}

	public string? Date(string year, string month, string day)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"DATEFROMPARTS({year}, {month}, {day})";
		case SqlType.MySql:
			return $"STR_TO_DATE(CONCAT({year}, '-', {month}, '-', {day}), '%Y-%m-%d')";
		case SqlType.SQLite:
			return $"DATE({year}|| '-'|| {month}|| '-'|| {day})";
		case SqlType.PostgreSql:
			return $"TO_DATE({year}|| '-'|| {month}|| '-'|| {day},'YYYY-MM-DD')";
		default:
			return null;
		}
	}

	public string DateDif(string timeA, string timeB, string unit)
	{
		return $"\nCASE WHEN {Ascii(unit)}={Ascii("'Y'")} THEN {Year(timeA)}-{Year(timeB)}\nWHEN {Ascii(unit)}={Ascii("'M'")} THEN {Month(timeA)}-{Month(timeB)} \nWHEN {Ascii(unit)}={Ascii("'D'")} THEN {Day(timeA)}-{Day(timeB)}\nWHEN {Ascii(unit)}={Ascii("'h'")} THEN {Hour(timeA)}-{Hour(timeB)}\nWHEN {Ascii(unit)}={Ascii("'m'")} THEN {Minute(timeA)}-{Minute(timeB)}\nWHEN {Ascii(unit)}={Ascii("'s'")} THEN {Second(timeA)}-{Second(timeB)}\nEND\n";
	}

	public string? GetUnitString(DateTimeUnit unit)
	{
		return unit.ToString().ToUpper();
	}

	public string? DateAdd(string time, string num, DateTimeUnit unit)
	{
		string unitString = GetUnitString(unit);
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"DATEADD({unitString}, {num}, {time})";
		case SqlType.MySql:
			return $"DATE_ADD({time}, INTERVAL {num} {unitString})";
		case SqlType.SQLite:
			return $"DATE({time}, '{num} {unitString}')";
		case SqlType.PostgreSql:
			return $"{time} + INTERVAL '{num} {unitString}'";
		default:
			return null;
		}
	}

	public string Day(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%d', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(day," + time + ")";
		}
		return "DAY(" + time + ")";
	}

	public string Year(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%Y', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(year," + time + ")";
		}
		return "YEAR(" + time + ")";
	}

	public string Month(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%m', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(month," + time + ")";
		}
		return "MONTH(" + time + ")";
	}

	public string Hour(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%H', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(hour," + time + ")";
		}
		return "HOUR(" + time + ")";
	}

	public string Minute(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%M', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(minute," + time + ")";
		}
		return "Minute(" + time + ")";
	}

	public string Second(string time)
	{
		if (SqlType == SqlType.SQLite)
		{
			return "strftime('%S', " + time + ")";
		}
		if (SqlType == SqlType.SqlServer || SqlType == SqlType.SqlServerCe)
		{
			return "DATEPART(second," + time + ")";
		}
		return "Second(" + time + ")";
	}

	public string? NetWorkDays(string timeA, string timeB, IEnumerable<string> times)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"\nSELECT COUNT(*)\nFROM (\n    SELECT DATEADD(d, number, {timeA}) AS Date\n    FROM master..spt_values\n    WHERE type = 'P'\n        AND DATEADD(d, number, {timeA}) <= {timeB}\n        AND DATEPART(dw, DATEADD(d, number, {timeA})) NOT IN (1, 7)\n        AND DATEADD(d, number, {timeA}) NOT IN ( {string.Join(",", times.Select((string x) => "CONVERT(DATETIME," + x + ")"))} )\n) AS [___NetWorkDays]\n";
		case SqlType.MySql:
			return $"\nSELECT COUNT(*)\nFROM (\n    SELECT DATE_ADD({timeA}, INTERVAL d DAY) AS Date\n    FROM (\n        SELECT (t4 + t3*10 + t2*100 + t1*1000) AS d\n        FROM (SELECT 0 AS t1 UNION SELECT 1 UNION SELECT 2 UNION SELECT 3) AS a\n            JOIN (SELECT 0 AS t2 UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) AS b\n            JOIN (SELECT 0 AS t3 UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) AS c\n            JOIN (SELECT 0 AS t4 UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9) AS d\n    ) AS days\n    WHERE DATE_ADD({timeA}, INTERVAL d DAY) <= {timeB}\n        AND DAYOFWEEK(DATE_ADD({timeA}, INTERVAL d DAY)) NOT IN (1, 7)\n        AND DATE_ADD({timeA}, INTERVAL d DAY) NOT IN ({string.Join(",", times)})\n) AS `___NetWorkDays`\n";
		case SqlType.SQLite:
			return $"\nSELECT COUNT(*) FROM (\n    SELECT DISTINCT strftime('%Y-%m-%d', date) AS date FROM (\n        SELECT date({timeA}, '+' || (a.a + (10 * b.a) + (100 * c.a)) || ' days') AS date\n        FROM (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS a\n        CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS b\n        CROSS JOIN (SELECT 0 AS a UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) AS c\n    ) WHERE date BETWEEN {timeA} AND {timeB} AND date NOT IN ({string.Join(",", times)})\n)\n";
		case SqlType.PostgreSql:
			return $"\nSELECT COUNT(*)\nFROM (\n    SELECT d::DATE\n    FROM generate_series({timeA}::DATE, {timeB}::DATE, '1 day'::INTERVAL) AS s(d)\n    WHERE EXTRACT('isodow' FROM d) < 6\n      AND d::DATE NOT IN ({string.Join(",", times)})\n      AND d::DATE NOT IN (\n          SELECT unnest(ARRAY[{string.Join(",", times)}]::DATE[])\n      )\n) AS \"___NetWorkDays\"\n";
		default:
			return null;
		}
	}

	public string Now()
	{
		return SqlType switch
		{
			SqlType.SQLite => "strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')", 
			SqlType.SqlServer => "GETDATE()", 
			SqlType.PostgreSql => "CURRENT_TIMESTAMP", 
			_ => "NOW()", 
		};
	}

	public string ToDay()
	{
		return SqlType switch
		{
			SqlType.SQLite => "strftime('%Y-%m-%d 00:00:00', 'now', 'localtime')", 
			SqlType.SqlServer => "CONVERT(DATETIME,CONVERT(VARCHAR(10),GETDATE(),120)+' 00:00:00',120)", 
			SqlType.PostgreSql => "CAST(CURRENT_DATE||' 00:00:00' AS TIMESTAMP)", 
			_ => "CAST(CONCAT(DATE_FORMAT(NOW(),'%Y-%m-%d'),' 00:00:00') AS DATETIME)", 
		};
	}

	public string? Days(string timeA, string timeB)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"DATEDIFF(DAY, {timeA},{timeB})";
		case SqlType.MySql:
			return $"DATEDIFF({timeA}, {timeB})";
		case SqlType.SQLite:
			return $"JULIANDAY({timeA}) - JULIANDAY({timeB})";
		case SqlType.PostgreSql:
			return $"DATE_PART('day', {timeA}::timestamp - {timeB}::timestamp)";
		default:
			return null;
		}
	}

	public string? Weakday(string time, string returnType)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $" \n    CASE {returnType} \n        WHEN 1 THEN DATEPART(WEEKDAY, {time})\n        WHEN 2 THEN DATEPART(WEEKDAY, {time}) - 1\n        WHEN 3 THEN (DATEPART(WEEKDAY, {time}) + 1 - 2) % 7 + 1\n        WHEN 11 THEN (DATEPART(WEEKDAY, {time}) + 1 - 1) % 7\n        ELSE NULL\n    END\n";
		case SqlType.MySql:
			return $"\n    CASE {returnType} \n        WHEN 1 THEN DAYOFWEEK({time})\n        WHEN 2 THEN DAYOFWEEK({time}) - 1\n        WHEN 3 THEN CASE DAYOFWEEK({time})\n                        WHEN 1 THEN 7\n                        ELSE DAYOFWEEK({time}) - 1\n                    END\n        WHEN 11 THEN CASE DAYOFWEEK({time})\n                        WHEN 1 THEN 6\n                        ELSE DAYOFWEEK({time}) - 2\n                    END\n        ELSE NULL\n    END\n";
		case SqlType.SQLite:
			return $"\nSELECT\n    CASE {returnType}\n        WHEN 1 THEN CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') AS INT)\n        WHEN 2 THEN CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') - 1 AS INT)\n        WHEN 3 THEN CAST(CASE CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') AS INT)\n                          WHEN 0 THEN 7\n                          ELSE CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') AS INT)\n                          END AS INT)\n        WHEN 11 THEN CAST(CASE CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') AS INT)\n                          WHEN 0 THEN 6\n                          ELSE CAST(strftime('%w', {time}, 'iso8601', 'weekday 1') - 1 AS INT)\n                          END AS INT)\n        ELSE NULL\n    END\n";
		case SqlType.PostgreSql:
			return $"\nSELECT \n    CASE {returnType}\n        WHEN 1 THEN EXTRACT(DOW FROM TIMESTAMP {time}::timestamp)\n        WHEN 2 THEN EXTRACT(DOW FROM TIMESTAMP {time}::timestamp) - 1\n        WHEN 3 THEN ((EXTRACT(DOW FROM TIMESTAMP {time}::timestamp) + 6) % 7) + 1\n        WHEN 11 THEN (EXTRACT(DOW FROM TIMESTAMP {time}::timestamp) + 6) % 7\n        ELSE NULL\n    END\n";
		default:
			return null;
		}
	}

	public string? WeakNum(string time)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "DATEPART(WEEK, " + time + ")";
		case SqlType.MySql:
			return "WEEK(" + time + ")";
		case SqlType.SQLite:
			return "STRFTIME('%W', " + time + ")";
		case SqlType.PostgreSql:
			return "EXTRACT(WEEK FROM DATE " + time + "::timestamp)";
		default:
			return null;
		}
	}

	public string? WorkDay(string time, string days, IEnumerable<string> holidays)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"\nSELECT COUNT(*)\nFROM(\nSELECT TOP ({days})\n    DATEADD(day, number, {time}) AS Workday\nFROM master..spt_values\nWHERE type = 'P'\n  AND DATEADD(day, number, {time}) NOT IN ({string.Join(",", holidays)})\n  AND DATEPART(WEEKDAY, DATEADD(day, number, {time})) NOT IN (1, 7)\n) AS [___WeakNum]";
		case SqlType.MySql:
			return "WEEK(" + time + ")";
		case SqlType.SQLite:
			return "STRFTIME('%W', " + time + ")";
		case SqlType.PostgreSql:
			return "EXTRACT(WEEK FROM DATE " + time + "::timestamp)";
		default:
			return null;
		}
	}

	public string If(string condition, string @true, string @false)
	{
		return $"CASE WHEN {condition} THEN {@true} ELSE {@false} END";
	}

	public string True()
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "1";
		}
		return "true";
	}

	public string False()
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "0";
		}
		return "false";
	}

	public string And(IEnumerable<string> inputs)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CASE WHEN " + string.Join(" AND ", inputs.Select(CaseInput)) + " THEN 1 ELSE 0 END";
		}
		return string.Join(" AND ", inputs);
	}

	private string CaseInput(string input)
	{
		if (input == "0")
		{
			return "0=1";
		}
		if (input == "1")
		{
			return "1=1";
		}
		return input;
	}

	public string Or(IEnumerable<string> inputs)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CASE WHEN " + string.Join(" OR ", inputs.Select(CaseInput)) + " THEN 1 ELSE 0 END";
		}
		return string.Join(" OR ", inputs);
	}

	public string Not(string input)
	{
		if (SqlType == SqlType.SqlServer)
		{
			return "CASE WHEN " + input + "=1 THEN 0 ELSE 1 END";
		}
		return "!" + input;
	}

	public string? ACos(string input)
	{
		return "ACOS(" + input + ")";
	}

	public string? ASin(string input)
	{
		return "ASIN(" + input + ")";
	}

	public string? Abs(string input)
	{
		return "ABS(" + input + ")";
	}

	public string? ATan(string input)
	{
		return "ATAN(" + input + ")";
	}

	public string? ATan2(string n, string m)
	{
		return $"ATAN2({n},{m})";
	}

	public string? Cos(string n)
	{
		return "COS(" + n + ")";
	}

	public string? Sin(string n)
	{
		return "SIN(" + n + ")";
	}

	public string? Cot(string n)
	{
		return "COT(" + n + ")";
	}

	public string? Degress(string n)
	{
		return "DEGREES(" + n + ")";
	}

	public string? Exp(string n)
	{
		return "EXP(" + n + ")";
	}

	public string? Ln(string n)
	{
		return "Ln(" + n + ")";
	}

	public string? PI()
	{
		return "PI()";
	}

	public string? Pow(string x, string y)
	{
		return $"Pow({x},{y})";
	}

	public string? Sqrt(string x)
	{
		return "SQRT(" + x + ")";
	}

	public string? Log(string n, string? @base = null)
	{
		if (string.IsNullOrEmpty(@base))
		{
			return "Log(" + n + ")";
		}
		return $"Log({@base},{n})";
	}

	public string? Rand()
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "RAND(CHECKSUM(NEWID()))";
		case SqlType.MySql:
			return "RAND()";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return "RANDOM()";
		default:
			return null;
		}
	}

	public string? RandBetween(string left, string right)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"FLOOR(({right}-{left}+1)*RAND() + {left})";
		case SqlType.MySql:
			return $"FLOOR(({right}-{left}+1)*RAND() + {left})";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return $"FLOOR(({right}-{left}+1)*RANDOM() + {left})";
		default:
			return null;
		}
	}

	public string? Round(string input, string digit)
	{
		return $"ROUND({input}, {digit})";
	}

	public string? RoundUp(string input, string digit)
	{
		return $"ROUND({input} + 0.5 * POWER(10, -{digit}), {digit})";
	}

	public string? RoundDown(string input, string digit)
	{
		return $"ROUND({input} - 0.5 * POWER(10, -{digit}), {digit})";
	}

	public string? Sum(params string[] inputs)
	{
		return string.Join("+", inputs);
	}

	public string? Count(params string[] inputs)
	{
		return string.Join("+", inputs.Select((string x) => "(CASE WHEN CAST(" + x + " AS DECIMAL) IS NULL THEN 0 ELSE 1 END)"));
	}

	public string? CountA(params string[] inputs)
	{
		return string.Join("+", inputs.Select((string x) => "(CASE " + x + " WHEN NULL THEN 0 ELSE 1 END)"));
	}

	public string? Average(params string[] inputs)
	{
		return $"({string.Join("+", inputs)})/{inputs.Count()}";
	}

	public string? Average(IEnumerable<string> inputs, string? count)
	{
		if (count == null)
		{
			count = inputs.Count().ToString();
		}
		return "(" + string.Join("+", inputs) + ")/" + count;
	}

	public string? Max(IEnumerable<string> inputs)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "SELECT MAX(value) FROM (VALUES " + string.Join(",", inputs.Select((string x) => "(" + x + ")")) + ") AS t(value)";
		case SqlType.MySql:
		case SqlType.PostgreSql:
			return "GREATEST(" + string.Join(",", inputs) + ")";
		case SqlType.SQLite:
			return "SELECT MAX(value) FROM (" + string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS value" : string.Empty))) + ")";
		default:
			return null;
		}
	}

	public string? MinC(string input)
	{
		return "MIN(" + input + ")";
	}

	public string? MaxC(string input)
	{
		return "MAX(" + input + ")";
	}

	public string? AverageC(string input)
	{
		return "Avg(" + input + ")";
	}

	public string? SumC(string input)
	{
		return "SUM(" + input + ")";
	}

	public string? CountC(string input)
	{
		return "COUNT(" + input + ")";
	}

	public string? DistinctCountC(string input)
	{
		return "COUNT(DISTINCT " + input + ")";
	}

	public string? Min(params string[] inputs)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "SELECT MIN(value) FROM (VALUES " + string.Join(",", inputs.Select((string x) => "(" + x + ")")) + ") AS t(value)";
		case SqlType.MySql:
		case SqlType.PostgreSql:
			return "LEAST(" + string.Join(",", inputs) + ")";
		case SqlType.SQLite:
			return "SELECT MIN(value) FROM (" + string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS value" : string.Empty))) + ")";
		default:
			return null;
		}
	}

	public string? Median(params string[] inputs)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"\nSELECT AVG(val)\nFROM \n(\n\tSELECT val \n\tFROM \n\t(\n\t\tSELECT num AS val, ROW_NUMBER() OVER (ORDER BY num ASC) AS row_num\n\t\tFROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t\n\t) t1 \n\tWHERE t1.row_num IN ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) / 2 + 1, (SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) / 2 + ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) % 2))\n) t2\n";
		case SqlType.PostgreSql:
			return $"SELECT AVG(val) AS median \nFROM (\n    SELECT val \n    FROM (\n        SELECT num AS val, ROW_NUMBER() OVER (ORDER BY num ASC) AS row_num \n        FROM ( {string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))} ) vals\n    ) t1\n    WHERE t1.row_num IN ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM (\n        {string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}\n    ) vals) t) / 2 + 1, (SELECT COUNT(*) FROM (SELECT DISTINCT num FROM (\n        {string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}\n    ) vals) t) / 2 + ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM (\n        {string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}\n    ) vals) t) % 2))\n    ORDER BY val\n    LIMIT 2\n) t2\n";
		case SqlType.MySql:
			return $"\nSELECT AVG(val)\nFROM (\n  SELECT num as val\n  FROM (\n    SELECT num, ROW_NUMBER() OVER (ORDER BY num ASC) AS row_num\n    FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t\n  ) numbered_list,\n  (SELECT FLOOR((COUNT(*) + 1) / 2) AS floor_median, CEIL((COUNT(*) + 1) / 2) AS ceil_median\n   FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) stats\n  WHERE numbered_list.row_num IN (stats.floor_median, stats.ceil_median)\n) subquery\n";
		case SqlType.SQLite:
			return $"\nSELECT AVG(val)\nFROM \n(\n    SELECT val\n    FROM \n    (\n        SELECT num AS val, ROW_NUMBER() OVER (ORDER BY num ASC) AS row_num \n        FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t\n    ) t1\n    WHERE t1.row_num IN ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) / 2 + 1, (SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) / 2 + ((SELECT COUNT(*) FROM (SELECT DISTINCT num FROM ({string.Join(" UNION ", inputs.Select((string x, int i) => "SELECT " + x + " " + ((i == 0) ? "AS num" : string.Empty)))}) vals) t) % 2))\n) t2\n";
		default:
			return null;
		}
	}

	public string Reverse(string input)
	{
		return "REVERSE(" + input + ")";
	}

	public string Like(string input)
	{
		return "like " + input;
	}

	public string? Stdev(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SQLite:
		case SqlType.SqlServerCe:
			return "STDEV(" + input + ")";
		case SqlType.MySql:
		case SqlType.PostgreSql:
			return "STDDEV_POP(" + input + ")";
		default:
			return null;
		}
	}

	public string? Var(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "VAR(" + input + ")";
		case SqlType.MySql:
			return "VAR_POP(" + input + ")";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return "VARIANCE(" + input + ")";
		default:
			return null;
		}
	}

	public string? Char(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.MySql:
		case SqlType.SQLite:
		case SqlType.SqlServerCe:
			return "CHAR(" + input + ")";
		case SqlType.PostgreSql:
			return "chr(" + input + ")";
		default:
			return null;
		}
	}

	public string? Concatenate(params string[] inputs)
	{
		IEnumerable<string> values = inputs.Select((string x) => Cast(x, DbType.String));
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.MySql:
		case SqlType.SqlServerCe:
			return "CONCAT(" + string.Join(" , ", values) + ")";
		case SqlType.SQLite:
		case SqlType.PostgreSql:
			return string.Join(" || ", values);
		default:
			return null;
		}
	}

	public string? Ascii(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.MySql:
		case SqlType.SqlServerCe:
		case SqlType.PostgreSql:
			return "ASCII(" + input + ")";
		case SqlType.SQLite:
			return "UNICODE(substr(" + input + ", 1, 1))";
		default:
			return null;
		}
	}

	public string Left(string input, string length)
	{
		string value = ((SqlType == SqlType.PostgreSql) ? "::VARCHAR" : string.Empty);
		return $"LEFT({input}{value},{length})";
	}

	public string Right(string input, string length)
	{
		string value = ((SqlType == SqlType.PostgreSql) ? "::VARCHAR" : string.Empty);
		return $"RIGHT({input}{value},{length})";
	}

	public string? Len(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "LEN(" + input + ")";
		case SqlType.MySql:
			return "CHAR_LENGTH(CAST(" + input + " AS CHAR))";
		case SqlType.SQLite:
			return "LENGTH(CAST(" + input + " AS TEXT))";
		case SqlType.PostgreSql:
			return "LENGTH(CAST(" + input + " AS VARCHAR))";
		default:
			return null;
		}
	}

	public string? Lower(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "LOWER(" + input + ")";
		case SqlType.MySql:
			return "LOWER(CAST(" + input + " AS CHAR))";
		case SqlType.SQLite:
			return "LOWER(CAST(" + input + " AS TEXT))";
		case SqlType.PostgreSql:
			return "LOWER(CAST(" + input + " AS VARCHAR))";
		default:
			return null;
		}
	}

	public string? Mid(string input, string startIndex, string length)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"SUBSTRING({input},{startIndex},{length})";
		case SqlType.MySql:
			return $"SUBSTR(CAST({input} AS CHAR),{startIndex},{length})";
		case SqlType.SQLite:
			return $"SUBSTR(CAST({input} AS TEXT),{startIndex},{length})";
		case SqlType.PostgreSql:
			return $"SUBSTRING(CAST({input} AS VARCHAR),{startIndex},{length})";
		default:
			return null;
		}
	}

	public string? Replace(string input, string startIndex, string length, string newText)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"STUFF({input},{startIndex},{length},{newText})";
		case SqlType.MySql:
			return $"INSERT(CAST({input} AS CHAR),{startIndex},{length},{newText})";
		case SqlType.SQLite:
			return $"SUBSTR(CAST({input} AS TEXT),{startIndex},{length})";
		case SqlType.PostgreSql:
			return $"OVERLAY(CAST({input} AS VARCHAR) PLACING {newText} FROM {startIndex} FOR {length})";
		default:
			return null;
		}
	}

	public string? ToDate(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "CONVERT(datetime, " + input + ")";
		case SqlType.MySql:
			return "CAST(" + input + " AS DATETIME)";
		case SqlType.SQLite:
			return "strftime('%Y-%m-%d %H:%M:%S', " + input + ")";
		case SqlType.PostgreSql:
			return "to_timestamp(" + input + ",\"YYYY-MM-DD HH:mm:ss\")";
		default:
			return null;
		}
	}

	public string? Trim(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "TRIM(" + input + ")";
		case SqlType.MySql:
			return "TRIM(CAST(" + input + " AS CHAR))";
		case SqlType.SQLite:
			return "TRIM(CAST(" + input + " AS TEXT))";
		case SqlType.PostgreSql:
			return "TRIM(CAST(" + input + " AS VARCHAR))";
		default:
			return null;
		}
	}

	public string? Upper(string input)
	{
		switch (SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return "UPPER(" + input + ")";
		case SqlType.MySql:
			return "UPPER(CAST(" + input + " AS CHAR))";
		case SqlType.SQLite:
			return "UPPER(CAST(" + input + " AS TEXT))";
		case SqlType.PostgreSql:
			return "UPPER(CAST(" + input + " AS VARCHAR))";
		default:
			return null;
		}
	}
}
