using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public class TimeDataMigrationHelper
{
	public static string? Sql(MergeHelper helper, string name, ToRawMethod type)
	{
		switch (helper.SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return SqlServer(helper, name, type);
		case SqlType.MySql:
			return MySql(helper, name, type);
		case SqlType.SQLite:
			return Sqlite(helper, name, type);
		case SqlType.PostgreSql:
			return Postgresql(helper, name, type);
		default:
			return null;
		}
	}

	public static string? GetMissDatePart(ToRawMethod type)
	{
		return type switch
		{
			ToRawMethod.Year => "'-01-01 00:00:00'", 
			ToRawMethod.Month => "'-01 00:00:00'", 
			ToRawMethod.Day => "' 00:00:00'", 
			ToRawMethod.Hour => "':00:00'", 
			ToRawMethod.Minute => "':00'", 
			_ => null, 
		};
	}

	public static string NormalSupplement(MergeHelper helper, string name, string miss)
	{
		return "LEFT(" + helper.JoinString(name, miss) + ",19)";
	}

	public static string? Postgresql(MergeHelper helper, string name, ToRawMethod type)
	{
		switch (type)
		{
		case ToRawMethod.Year:
		case ToRawMethod.Month:
		case ToRawMethod.Day:
		case ToRawMethod.Hour:
		case ToRawMethod.Minute:
			return NormalSupplement(helper, name, GetMissDatePart(type));
		case ToRawMethod.Quarter:
			return $"\n  LEFT({name},4)||\n    '-'||\n    CASE RIGHT({name}, 2)\n      WHEN '01' THEN '01'\n      WHEN '02' THEN '04'\n      WHEN '03' THEN '07'\n      WHEN '04' THEN '10'\n    END||\n    '-01'";
		case ToRawMethod.Week:
			return "(date_trunc('week', to_date('2022-01', 'YYYY-W')) + interval '1 week')::TIMESTAMP";
		default:
			return null;
		}
	}

	public static string? Sqlite(MergeHelper helper, string name, ToRawMethod type)
	{
		switch (type)
		{
		case ToRawMethod.Year:
		case ToRawMethod.Month:
		case ToRawMethod.Day:
		case ToRawMethod.Hour:
		case ToRawMethod.Minute:
			return NormalSupplement(helper, name, GetMissDatePart(type));
		case ToRawMethod.Quarter:
			return $"\n  SUBSTR({name}, 1, 4)||\n    '-'||\n    CASE SUBSTR({name}, 6)\n      WHEN '01' THEN '01'\n      WHEN '02' THEN '04'\n      WHEN '03' THEN '07'\n      WHEN '04' THEN '10'\n    END||\n    '-01'";
		case ToRawMethod.Week:
			return $"date(substr({name},1,4)||'-01-01', 'weekday 1', '+'||((substr({name},6)-1)*7)||' day')";
		default:
			return null;
		}
	}

	public static string? SqlServer(MergeHelper helper, string name, ToRawMethod type)
	{
		switch (type)
		{
		case ToRawMethod.Year:
		case ToRawMethod.Month:
		case ToRawMethod.Day:
		case ToRawMethod.Hour:
		case ToRawMethod.Minute:
			return NormalSupplement(helper, name, GetMissDatePart(type));
		case ToRawMethod.Quarter:
			return $"\n  LEFT({name},4)+\n    '-'+\n    CASE RIGHT({name},2)\n      WHEN '01' THEN '01'\n      WHEN '02' THEN '04'\n      WHEN '03' THEN '07'\n      WHEN '04' THEN '10'\n    END+\n    '-01';";
		case ToRawMethod.Week:
			return $"DATEADD(WEEK, CAST(RIGHT({name}, 2) AS int), DATEADD(YEAR, CAST(LEFT({name}, 4) AS int) - 1900, 0)) - DATEPART(WEEKDAY, DATEADD(YEAR, CAST(LEFT({name}, 4) AS int) - 1900, -1)) + 1";
		default:
			return null;
		}
	}

	public static string? MySql(MergeHelper helper, string name, ToRawMethod type)
	{
		switch (type)
		{
		case ToRawMethod.Year:
		case ToRawMethod.Month:
		case ToRawMethod.Day:
		case ToRawMethod.Hour:
		case ToRawMethod.Minute:
			return NormalSupplement(helper, name, GetMissDatePart(type));
		case ToRawMethod.Quarter:
			return $"\n  CONCAT(\n    SUBSTRING({name}, 1, 4),\n    '-',\n    CASE SUBSTRING({name}, 6)\n      WHEN '01' THEN '01'\n      WHEN '02' THEN '04'\n      WHEN '03' THEN '07'\n      WHEN '04' THEN '10'\n    END,\n    '-01'\n  )";
		case ToRawMethod.Week:
			return $"STR_TO_DATE(CONCAT(SUBSTRING({name}, 1, 4 ), '-W', SUBSTRING( {name}, 6 ), '-1' ), '%X-W%V-%w' )";
		default:
			return null;
		}
	}
}
