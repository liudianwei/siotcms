using System;
using CMS.Unit.Base.Core;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class SQLServerAggregationQueryConditionHelper : AggregationQueryConditionHelperBase
{
	public SQLServerAggregationQueryConditionHelper(IThisShiftResolver thisShiftResolver)
		: base(thisShiftResolver)
	{
	}

	protected override string GetDateFormatter(string f)
	{
		return f switch
		{
			"yyyy" => "yyyy", 
			"yyyy-MM" => "yyyy-MM", 
			"yyyy-MM-dd" => "yyyy-MM-dd", 
			"yyyy-MM-dd HH:mm:ss" => "yyyy-MM-dd HH:mm:ss", 
			_ => throw new ArgumentException("Invalid date format"), 
		};
	}

	protected override string GetFieldName(string field)
	{
		return "[" + field + "]";
	}

	protected override string GetDateFunc(string field)
	{
		return "CAST(" + field + " AS DATE)";
	}

	protected override string GetDateFormatFunc(string field, string formatter)
	{
		return $"FORMAT({field}, '{formatter}')";
	}

	protected override string GetDateCastFunc(string field)
	{
		return "CONVERT(DATETIME, " + field + ")";
	}

	protected override string CastTextField(string field)
	{
		return "CAST(" + field + " AS NVARCHAR(MAX))";
	}
}
