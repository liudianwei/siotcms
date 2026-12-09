using System;
using CMS.Unit.Base.Core;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class PostgreSqlAggregationQueryConditionHelper : AggregationQueryConditionHelperBase
{
	public PostgreSqlAggregationQueryConditionHelper(IThisShiftResolver thisShiftResolver)
		: base(thisShiftResolver)
	{
	}

	protected override string GetDateFormatter(string f)
	{
		return f switch
		{
			"yyyy" => "YYYY", 
			"yyyy-MM" => "YYYY-MM", 
			"yyyy-MM-dd" => "YYYY-MM-dd", 
			"yyyy-MM-dd HH:mm:ss" => "YYYY-MM-dd HH24:MI:SS", 
			_ => throw new ArgumentException("Invalid date format"), 
		};
	}

	protected override string GetFieldName(string field)
	{
		return "\"" + field + "\"";
	}

	protected override string GetDateFunc(string field)
	{
		return field + "::Date";
	}

	protected override string GetDateFormatFunc(string field, string formatter)
	{
		return $"to_char({field}::TIMESTAMP, '{formatter}')";
	}

	protected override string GetDateCastFunc(string field)
	{
		return field + "::TIMESTAMP";
	}

	protected override string Contain(string field, string content)
	{
		return field + "::VARCHAR LIKE '%" + content + "%'";
	}

	protected override string NotContain(string field, string content, string compare)
	{
		return AddOrIsNULL(field + "::VARCHAR NOT LIKE '%" + content + "%'", field, compare);
	}
}
