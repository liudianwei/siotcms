using System;
using System.Collections;
using System.Linq;
using DatabaseSchemaReader.DataSchema;
using FastBIRe;

namespace CMS.DataPersistence.TranslationMethods;

public class TranslationMethods
{
	public FunctionMapper FunctionMapper { get; }

	public TranslationMethods(FunctionMapper functionMapper)
	{
		FunctionMapper = functionMapper;
	}

	public Fun BRACKET(object input)
	{
		return new Fun(FunctionMapper.Bracket(FunOrWrap(input)), this);
	}

	public Fun DATE(object year, object month, object day)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun($"DATE({year}|| '-'|| (CASE WHEN LENGTH({month})==1 THEN '0'|| {month} ELSE {month} END)|| '-'|| CASE WHEN LENGTH({day}) ==1 THEN '0'|| {day} ELSE {day} END)", this);
		}
		return new Fun(FunctionMapper.Date(FunOrWrap(year), FunOrWrap(month), FunOrWrap(day)), this);
	}

	private string DATEIFCore(string left, string right, string unit)
	{
		switch (FunctionMapper.SqlType)
		{
		case SqlType.SqlServer:
		case SqlType.SqlServerCe:
			return $"DATEDIFF({unit}, {right},{left})";
		case SqlType.MySql:
			return $"TIMESTAMPDIFF({unit}, {right},{left})";
		case SqlType.Oracle:
		case SqlType.Db2:
			return string.Empty;
		case SqlType.PostgreSql:
			return unit switch
			{
				"YEAR" => $"(extract(year from {left}::TIMESTAMP)::INTEGER-extract(year from {right}::TIMESTAMP)::INTEGER)", 
				"MONTH" => $"((extract(year from {left}::TIMESTAMP)::INTEGER-extract(year from {right}::TIMESTAMP)::INTEGER)*12 + (extract(month from {left}::TIMESTAMP)::INTEGER-extract(month from {right}::TIMESTAMP)))", 
				"DAY" => $"(extract(EPOCH from {left}::TIMESTAMP - {right}::TIMESTAMP)/60/60/24)::INTEGER", 
				"HOUR" => $"((extract(EPOCH from {left}::TIMESTAMP - {right}::TIMESTAMP))/60/60)::INTEGER", 
				"MINUTE" => $"((extract(EPOCH from {left}::TIMESTAMP - {right}::TIMESTAMP))/60)::INTEGER", 
				"SECOND" => $"extract(EPOCH from {left}::TIMESTAMP - {right}::TIMESTAMP)", 
				_ => string.Empty, 
			};
		case SqlType.SQLite:
			return unit switch
			{
				"YEAR" => $"(strftime('%Y',{left})-strftime('%Y',{right}))", 
				"MONTH" => $"((strftime('%Y',{left})-strftime('%Y',{right}))*12 + (strftime('%m',{left})-strftime('%m',{right})))", 
				"DAY" => $"(strftime('%s', {left}) - strftime('%s', {right}))/60/60/24", 
				"HOUR" => $"(strftime('%s', {left}) - strftime('%s', {right}))/60/60", 
				"MINUTE" => $"(strftime('%s', {left}) - strftime('%s', {right}))/60", 
				"SECOND" => $"strftime('%s', {left}) - strftime('%s', {right})", 
				_ => string.Empty, 
			};
		default:
			return string.Empty;
		}
	}

	public Fun DATEDIF(object a, object b, object unit)
	{
		string left = FunOrWrap(b);
		string right = FunOrWrap(a);
		string input = FunOrWrap(unit);
		return new Fun($"\r\nCASE WHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'Y'")} THEN {DATEIFCore(left, right, "YEAR")}\r\nWHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'M'")} THEN {DATEIFCore(left, right, "MONTH")}\r\nWHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'D'")} THEN {DATEIFCore(left, right, "DAY")}\r\nWHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'h'")} THEN {DATEIFCore(left, right, "HOUR")}\r\nWHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'m'")} THEN {DATEIFCore(left, right, "MINUTE")}\r\nWHEN {FunctionMapper.Ascii(input)}={FunctionMapper.Ascii("'s'")} THEN {DATEIFCore(left, right, "SECOND")}\r\nEND\r\n", this);
	}

	public Fun DAY(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(day from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Day(FunOrWrap(a)), this);
	}

	public Fun DAYS(object a, object b)
	{
		if (FunctionMapper.SqlType == SqlType.MySql)
		{
			return new Fun(FunctionMapper.Days(FunOrWrap(a), FunOrWrap(b)), this);
		}
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun($"DATE_PART('day', {FunOrWrap(a)}::timestamp - {FunOrWrap(b)}::timestamp)", this);
		}
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun($"JULIANDAY({FunOrWrap(a)}) - JULIANDAY({FunOrWrap(b)})", this);
		}
		return new Fun(FunctionMapper.Days(FunOrWrap(b), FunOrWrap(a)), this);
	}

	public Fun YEAR(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(year from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Year(FunOrWrap(a)), this);
	}

	public Fun HOUR(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(hour from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Hour(FunOrWrap(a)), this);
	}

	public Fun MINUTE(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(minute from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Minute(FunOrWrap(a)), this);
	}

	public Fun MONTH(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(month from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Month(FunOrWrap(a)), this);
	}

	public Fun SECOND(object a)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("extract(second from " + FunOrWrap(a) + ")", this);
		}
		return new Fun(FunctionMapper.Second(FunOrWrap(a)), this);
	}

	public int NETWORKDAYS(object a, object b, IEnumerable jiejiari)
	{
		throw new NotSupportedException();
	}

	public Fun NOW()
	{
		return new Fun(FunctionMapper.Now(), this);
	}

	public Fun TODAY()
	{
		if (FunctionMapper.SqlType == SqlType.SqlServer)
		{
			return new Fun("cast(CURRENT_TIMESTAMP AS DATE)", this);
		}
		return new Fun(FunctionMapper.ToDay(), this);
	}

	public int WEEKDAY(object a, object returnType)
	{
		throw new NotSupportedException();
	}

	public int WEEKNUM(object a, object offset)
	{
		throw new NotSupportedException();
	}

	public int WORKDAY(object a, object b, IEnumerable jiejiari)
	{
		throw new NotSupportedException();
	}

	public Fun IF(object value, object trueValue, object falseValue)
	{
		return new Fun(FunctionMapper.If(FunOrWrap(value), FunOrWrap(trueValue), FunOrWrap(falseValue)), this);
	}

	public Fun TRUE()
	{
		return new Fun(FunctionMapper.True(), this);
	}

	public Fun FALSE()
	{
		return new Fun(FunctionMapper.False(), this);
	}

	public Fun AND(params object[] values)
	{
		return new Fun(FunctionMapper.And(values.Select((object x) => FunOrWrap(x)).ToArray()), this);
	}

	public Fun OR(params object[] values)
	{
		return new Fun(FunctionMapper.Or(values.Select((object x) => FunOrWrap(x)).ToArray()), this);
	}

	public Fun NOT(object value)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite || FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun("NOT " + FunOrWrap(value, forceString: true), this);
		}
		return new Fun(FunctionMapper.Not(FunOrWrap(value)), this);
	}

	public string FunOrWrap(object input, bool forceString = false)
	{
		if (input is Fun fun)
		{
			return fun.Text;
		}
		if (forceString && FunctionMapper.SqlType == SqlType.SqlServer)
		{
			return "CONVERT(VARCHAR," + FunctionMapper.Value(input) + ")";
		}
		return FunctionMapper.Value(input);
	}

	public Fun ABS(object value)
	{
		return new Fun(FunctionMapper.Abs(FunOrWrap(value)), this);
	}

	public Fun RAND()
	{
		return new Fun(FunctionMapper.Rand(), this);
	}

	public Fun RANDBETWEEN(object min, object max)
	{
		return new Fun(FunctionMapper.RandBetween(FunOrWrap(min), FunOrWrap(max)), this);
	}

	public Fun ROUND(object value, object digits)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun($"ROUND({FunOrWrap(value)}::NUMERIC,{FunOrWrap(digits)}::INTEGER)", this);
		}
		return new Fun(FunctionMapper.Round(FunOrWrap(value), FunOrWrap(digits)), this);
	}

	public Fun ROUNDUP(object value, object digits)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun($"ROUND(({FunOrWrap(value)} + 0.5 * POWER(10, -{FunOrWrap(digits)}))::NUMERIC, {FunOrWrap(digits)}::INTEGER)", this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.RoundUp(FunOrWrap(value), FunOrWrap(digits))), this);
	}

	public Fun ROUNDDOWN(object value, object digits)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun($"ROUND(({FunOrWrap(value)} - 0.5 * POWER(10, -{FunOrWrap(digits)}))::NUMERIC, {FunOrWrap(digits)}::INTEGER)", this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.RoundDown(FunOrWrap(value), FunOrWrap(digits))), this);
	}

	public Fun SUM(params object[] values)
	{
		return new Fun(FunctionMapper.Sum(values.Select((object x) => FunOrWrap(x)).ToArray()), this);
	}

	public Fun COUNT(params object[] values)
	{
		return new Fun(FunctionMapper.Bracket(FunctionMapper.Count(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	private string? CountASqlite(params string[] inputs)
	{
		return string.Join("+", inputs.Select((string x) => "(CASE " + x + " IS NULL WHEN NULL THEN 0 ELSE 1 END)"));
	}

	public Fun COUNTA(params object[] values)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun(FunctionMapper.Bracket(CountASqlite(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.CountA(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	public Fun AVERAGE(params object[] values)
	{
		if (values.Length == 1)
		{
			return new Fun(FunOrWrap(values[0]), this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.Average(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	public Fun MAX(params object[] values)
	{
		if (values.Length == 1)
		{
			return new Fun(FunOrWrap(values[0]), this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.Max(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	public Fun MIN(params object[] values)
	{
		if (values.Length == 1)
		{
			return new Fun(FunOrWrap(values[0]), this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.Min(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	public Fun MEDIAN(params object[] values)
	{
		if (values.Length == 1)
		{
			return new Fun(FunOrWrap(values[0]), this);
		}
		return new Fun(FunctionMapper.Bracket(FunctionMapper.Median(values.Select((object x) => FunOrWrap(x)).ToArray())), this);
	}

	public Fun CHAR(object input)
	{
		return new Fun(FunctionMapper.Char(FunOrWrap(input, forceString: true)), this);
	}

	public Fun CONCATENATE(params object[] inputs)
	{
		return new Fun(FunctionMapper.Concatenate(inputs.Select((object x) => FunOrWrap(x, forceString: true)).ToArray()), this);
	}

	public Fun LEFT(object input, object length)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun($"SUBSTR({FunOrWrap(input, forceString: true)},1,{FunOrWrap(length, forceString: true)})", this);
		}
		return new Fun(FunctionMapper.Left(FunOrWrap(input, forceString: true), FunOrWrap(length)), this);
	}

	public Fun LEN(object input)
	{
		return new Fun(FunctionMapper.Len(FunOrWrap(input, forceString: true)), this);
	}

	public Fun LOWER(object input)
	{
		return new Fun(FunctionMapper.Lower(FunOrWrap(input, forceString: true)), this);
	}

	public Fun MID(object input, object startIndex, object length)
	{
		return new Fun(FunctionMapper.Mid(FunOrWrap(input, forceString: true), FunOrWrap(startIndex), FunOrWrap(length)), this);
	}

	public Fun REPLACE(object input, object startIndex, object length, object newText)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun($"SUBSTR({FunOrWrap(input)},{FunOrWrap(startIndex)},{FunOrWrap(length)}-1-{FunOrWrap(startIndex)}) || {FunOrWrap(newText)} ||SUBSTR({FunOrWrap(input)},{FunOrWrap(length)}+1,LENGTH({FunOrWrap(input)}))", this);
		}
		return new Fun(FunctionMapper.Replace(FunOrWrap(input, forceString: true), FunOrWrap(startIndex), FunOrWrap(length), FunOrWrap(newText, forceString: true)), this);
	}

	public Fun RIGHT(object input, object length)
	{
		if (FunctionMapper.SqlType == SqlType.SQLite)
		{
			return new Fun($"SUBSTR({FunOrWrap(input, forceString: true)},-{FunOrWrap(length, forceString: true)})", this);
		}
		return new Fun(FunctionMapper.Right(FunOrWrap(input, forceString: true), FunOrWrap(length)), this);
	}

	public object TEXT(object input, object format)
	{
		throw new NotSupportedException();
	}

	public Fun TODATE(object input)
	{
		if (FunctionMapper.SqlType == SqlType.PostgreSql)
		{
			return new Fun(FunOrWrap(input, forceString: true) + "::DATE", this);
		}
		return new Fun(FunctionMapper.ToDate(FunOrWrap(input, forceString: true)), this);
	}

	public Fun TRIM(object input)
	{
		return new Fun(FunctionMapper.Trim(FunOrWrap(input, forceString: true)), this);
	}

	public Fun UPPER(object input)
	{
		return new Fun(FunctionMapper.Upper(FunOrWrap(input, forceString: true)), this);
	}
}
