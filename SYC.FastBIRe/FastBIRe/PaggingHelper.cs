using System;
using System.Runtime.CompilerServices;
using DatabaseSchemaReader.DataSchema;

namespace FastBIRe;

public static class PaggingHelper
{
	public static string Sql(int? skip, int? take, SqlType sqlType)
	{
		switch (sqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return SqlServer(skip, take);
		case SqlType.MySql:
			return MySql(skip, take);
		case SqlType.SQLite:
			return Sqlite(skip, take);
		case SqlType.PostgreSql:
			return PostgreSql(skip, take);
		default:
			throw new NotSupportedException(sqlType.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string MySql(int? skip, int? take)
	{
		if (!skip.HasValue && !take.HasValue)
		{
			return string.Empty;
		}
		if (skip.HasValue && take.HasValue)
		{
			return $"LIMIT {skip}, {take}";
		}
		if (!skip.HasValue)
		{
			return $"LIMIT 0,{skip}";
		}
		return $"LIMIT {skip}";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string SqlServer(int? skip, int? take)
	{
		if (!skip.HasValue && !take.HasValue)
		{
			return string.Empty;
		}
		if (skip.HasValue && take.HasValue)
		{
			return $"OFFSET {skip} ROWS FETCH NEXT {take} ROWS ONLY";
		}
		if (!skip.HasValue)
		{
			return $"OFFSET 0 ROWS FETCH NEXT {take} ROWS ONLY";
		}
		return $" OFFSET {skip} ROWS";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Sqlite(int? skip, int? take)
	{
		if (!skip.HasValue && !take.HasValue)
		{
			return string.Empty;
		}
		if (skip.HasValue && take.HasValue)
		{
			return $"LIMIT {take} OFFSET {skip}";
		}
		if (!skip.HasValue)
		{
			return $"LIMIT {take} OFFSET 0";
		}
		return $"LIMIT -1 OFFSET {skip}";
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string PostgreSql(int? skip, int? take)
	{
		if (!skip.HasValue && !take.HasValue)
		{
			return string.Empty;
		}
		if (skip.HasValue && take.HasValue)
		{
			return $"OFFSET {skip} LIMIT {take}";
		}
		if (!skip.HasValue)
		{
			return $"LIMIT {take}";
		}
		return $"OFFSET {skip}";
	}
}
