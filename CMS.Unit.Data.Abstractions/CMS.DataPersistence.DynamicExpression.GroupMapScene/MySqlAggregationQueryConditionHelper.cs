using System;
using CMS.Unit.Base.Core;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class MySqlAggregationQueryConditionHelper : AggregationQueryConditionHelperBase
{
	public MySqlAggregationQueryConditionHelper(IThisShiftResolver thisShiftResolver)
		: base(thisShiftResolver)
	{
	}

	protected override string GetDateFormatter(string f)
	{
		return f switch
		{
			"yyyy" => "%Y", 
			"yyyy-MM" => "%Y-%m", 
			"yyyy-MM-dd" => "%Y-%m-%d", 
			"yyyy-MM-dd HH:mm:ss" => "%Y-%m-%d %H:%i:%s", 
			_ => throw new ArgumentException("Invalid date format"), 
		};
	}

	protected override string GetFieldName(string field)
	{
		return "`" + field + "`";
	}

	protected override string GetDateFunc(string field)
	{
		return "DATE(" + field + ")";
	}

	protected override string GetDateFormatFunc(string field, string formatter)
	{
		return $"DATE_FORMAT({field}, '{formatter}')";
	}

	protected override string GetDateCastFunc(string field)
	{
		return "CONVERT(" + field + ",DATETIME)";
	}
}
