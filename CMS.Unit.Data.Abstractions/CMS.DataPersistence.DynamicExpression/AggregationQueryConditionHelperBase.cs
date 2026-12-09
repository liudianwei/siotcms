using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CMS.Unit.Base.Core;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models.Enums;
using Newtonsoft.Json.Linq;

namespace CMS.DataPersistence.DynamicExpression;

public abstract class AggregationQueryConditionHelperBase
{
	private readonly IThisShiftResolver _thisShiftResolver;

	protected AggregationQueryConditionHelperBase(IThisShiftResolver thisShiftResolver)
	{
		_thisShiftResolver = thisShiftResolver;
	}

	public string Test()
	{
		string jsonString = "[\r\n            [\r\n                \"到货数量\",\r\n                \"contain\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"到货数量\",\r\n                \"contain\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\",\r\n                        \"30\",\r\n                        \"50\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"到货数量\",\r\n                \"notContain\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"到货数量\",\r\n                \"notContain\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\",\r\n                        \"30\",\r\n                        \"50\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"到货数量\",\r\n                \">=\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"到货数量\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"20\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"记录时间\",\r\n                \">=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"relative\",\r\n                        \"after\",\r\n                        7,\r\n                        \"day\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"记录时间\",\r\n                \"<\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"lastYear\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"A\",\r\n                \">\",\r\n                {\r\n                    \"content\": 1\r\n                }\r\n            ],\r\n            [\r\n                \"B\",\r\n                \"contain\",\r\n                {\r\n                    \"content\": \"abc\"\r\n                }\r\n            ],\r\n            [\r\n                \"B\",\r\n                \"notContain\",\r\n                {\r\n                    \"content\": \"abc\"\r\n                }\r\n            ],\r\n            [\r\n                \"C\",\r\n                \"isEmpty\",\r\n                {}\r\n            ],\r\n            [\r\n                \"C\",\r\n                \"isNotEmpty\",\r\n                {}\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"yyyy-MM-dd\",\r\n                        \"2023-06-05\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"yyyy-MM-dd HH:mm:ss\",\r\n                        \"2023-06-05 01:01:01\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"relative\",\r\n                        \"before\",\r\n                        7,\r\n                        \"second\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"relative\",\r\n                        \"after\",\r\n                        7,\r\n                        \"day\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"lastYear\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"thisQuarter\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"date\",\r\n                    \"content\": [\r\n                        \"lastYear\"\r\n                    ]\r\n                }\r\n            ],\r\n            [\r\n                \"D\",\r\n                \"=\",\r\n                {\r\n                    \"type\": \"select\",\r\n                    \"content\": [\r\n                        \"a\",\r\n                        \"b\",\r\n                        \"c\"\r\n                    ]\r\n                }\r\n            ]\r\n        ]";
		return GenerateQueryCondition(jsonString, null);
	}

	public string GenerateQueryCondition(string jsonString, MigratorTypeInfo? info)
	{
		List<object[]> conditions = (from ja in JArray.Parse(jsonString)
			select ja.ToObject<object[]>()).ToList();
		return GenerateQueryCondition(conditions, info);
	}

	protected virtual string Contain(string field, string content)
	{
		return field + " LIKE '%" + content + "%'";
	}

	protected virtual string NotContain(string field, string content, string compare)
	{
		return AddOrIsNULL(field + " NOT LIKE '%" + content + "%'", field, compare);
	}

	private string GenerateQueryCondition(List<object[]> conditions, MigratorTypeInfo? info)
	{
		string text = "";
		if (!conditions.Any())
		{
			return text;
		}
		object[] array = conditions.First();
		string fieldName = GetFieldName(array, info);
		string text2 = (string)array[1];
		JObject jObject = (JObject)array[2];
		bool isMondayFirst = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek == DayOfWeek.Monday;
		if (text2 == "isEmpty")
		{
			text += $"({fieldName} IS NULL OR COALESCE({fieldName}, '') = '')";
		}
		else if (text2 == "isNotEmpty")
		{
			text += $"({fieldName} IS NOT NULL AND COALESCE({fieldName}, '') != '')";
		}
		else if (!jObject.ContainsKey("type") || !((string?)jObject["type"] == "date"))
		{
			if (jObject.ContainsKey("type") && (string?)jObject["type"] == "select")
			{
				text += AddOrIsNULL(GetSelectContentSql(fieldName, text2, jObject), fieldName, text2);
			}
			else if (text2 == "contain")
			{
				text += Contain(fieldName, jObject["content"].ToString());
			}
			else
			{
				text = ((!(text2 == "notContain")) ? (text + AddOrIsNULL($"{fieldName} {text2} '{jObject["content"]}'", fieldName, text2)) : (text + NotContain(fieldName, jObject["content"].ToString(), text2)));
			}
		}
		else
		{
			JToken dateContent = jObject["content"];
			GetDateContentSqlPart(fieldName, isMondayFirst, dateContent, out string fieldSql, out string leftTime, out string rightTime);
			text += AddOrIsNULL(DateContentSql(text2, fieldSql, leftTime, rightTime), fieldSql, text2);
		}
		if (conditions.Count > 1)
		{
			text += " AND \n";
			text += GenerateQueryCondition(conditions.Skip(1).ToList(), info);
		}
		return text;
	}

	protected virtual string AddOrIsNULL(string originalSQL, string field, string compare)
	{
		if (compare == "!=" || compare == "notContain")
		{
			return $"({originalSQL} OR {field} IS NULL)";
		}
		return originalSQL;
	}

	private string DateContentSql(string compare, string fieldSql, string leftTime, string rightTime)
	{
		string value = (string.IsNullOrEmpty(rightTime) ? leftTime : rightTime);
		if (compare != null)
		{
			int length = compare.Length;
			if (length <= 2)
			{
				if (length == 1)
				{
					switch (compare[0])
					{
					case '=':
						break;
					case '>':
						return $"{fieldSql} {compare} {value}";
					case '<':
						return $"{fieldSql} {compare} {leftTime}";
					default:
						goto IL_040f;
					}
					goto IL_013d;
				}
				if (length == 2)
				{
					char c = compare[0];
					if (c != '!')
					{
						switch (c)
						{
						case '>':
							if (!(compare == ">="))
							{
								break;
							}
							return $"{fieldSql} {compare} {leftTime}";
						case '<':
							if (!(compare == "<="))
							{
								break;
							}
							return $"{fieldSql} {compare} {value}";
						}
					}
					else if (compare == "!=")
					{
						goto IL_01de;
					}
				}
			}
			else if (length != 7)
			{
				if (length == 10)
				{
					char c = compare[0];
					if (c != 'i')
					{
						if (c == 'n' && compare == "notContain")
						{
							goto IL_01de;
						}
					}
					else if (compare == "isNotEmpty")
					{
						return $"({fieldSql} IS NOT NULL AND COALESCE({fieldSql}, '') != '')";
					}
				}
			}
			else
			{
				char c = compare[0];
				if (c != 'c')
				{
					if (c == 'i' && compare == "isEmpty")
					{
						return $"({fieldSql} IS NULL OR COALESCE({fieldSql}, '') = '')";
					}
				}
				else if (compare == "contain")
				{
					goto IL_013d;
				}
			}
		}
		goto IL_040f;
		IL_013d:
		if (!string.IsNullOrEmpty(rightTime))
		{
			return $"{fieldSql} >= {leftTime} AND {fieldSql} <= {rightTime}";
		}
		return $"{fieldSql} {compare} {leftTime}";
		IL_01de:
		if (!string.IsNullOrEmpty(rightTime))
		{
			return $"{fieldSql} < {leftTime} OR {fieldSql} > {rightTime}";
		}
		return $"{fieldSql} {compare} {leftTime}";
		IL_040f:
		throw new NotSupportedException("不支持的连接符:" + compare);
	}

	private void GetDateContentSqlPart(string field, bool isMondayFirst, JToken dateContent, out string fieldSql, out string leftTime, out string rightTime)
	{
		rightTime = string.Empty;
		string text = (string?)dateContent[0];
		switch (text)
		{
		case "thisHour":
			fieldSql = field;
			leftTime = $"'{DateTime.Now:yyyy-MM-dd HH}:00:00'";
			rightTime = $"'{DateTime.Now:yyyy-MM-dd HH}:59:59'";
			break;
		case "today":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{DateTime.Now:yyyy-MM-dd}'";
			break;
		case "yesterday":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{DateTime.Now.AddDays(-1.0):yyyy-MM-dd}'";
			rightTime = $"'{DateTime.Now.AddDays(-1.0):yyyy-MM-dd}'";
			break;
		case "thisWeek":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetThisWeekBegin(isMondayFirst):yyyy-MM-dd}'";
			rightTime = $"'{GetThisWeekBegin(isMondayFirst).AddDays(6.0):yyyy-MM-dd}'";
			break;
		case "lastWeek":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetThisWeekBegin(isMondayFirst).AddDays(-7.0):yyyy-MM-dd}'";
			rightTime = $"'{GetThisWeekBegin(isMondayFirst).AddDays(-1.0):yyyy-MM-dd}'";
			break;
		case "thisMonth":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetThisMonthBegin():yyyy-MM-dd}'";
			rightTime = $"'{GetThisMonthBegin().AddMonths(1).AddDays(-1.0):yyyy-MM-dd}'";
			break;
		case "lastMonth":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetThisMonthBegin().AddMonths(-1):yyyy-MM-dd}'";
			rightTime = $"'{GetThisMonthBegin().AddDays(-1.0):yyyy-MM-dd}'";
			break;
		case "thisQuarter":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetThisQuarterBegin():yyyy-MM-dd}'";
			rightTime = $"'{GetThisQuarterEnd():yyyy-MM-dd}'";
			break;
		case "lastQuarter":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{GetLastQuarterBegin():yyyy-MM-dd}'";
			rightTime = $"'{GetLastQuarterEnd():yyyy-MM-dd}'";
			break;
		case "thisYear":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{DateTime.Today.Year}-01-01'";
			rightTime = $"'{DateTime.Today.Year}-12-31'";
			break;
		case "lastYear":
			fieldSql = GetDateFunc(field);
			leftTime = $"'{DateTime.Today.Year - 1}-01-01'";
			rightTime = $"'{DateTime.Today.Year - 1}-12-31'";
			break;
		case "thisShift":
		{
			fieldSql = field;
			TimeSpans result3 = _thisShiftResolver.GetThisShiftAsync().GetAwaiter().GetResult();
			if (result3 == null)
			{
				leftTime = $"'{DateTime.MinValue:yyyy-MM-dd HH:mm:ss}'";
				rightTime = $"'{DateTime.MaxValue:yyyy-MM-dd HH:mm:ss}'";
			}
			else
			{
				leftTime = $"'{result3.StartTime:yyyy-MM-dd HH:mm:ss}'";
				rightTime = $"'{result3.EndTime:yyyy-MM-dd HH:mm:ss}'";
			}
			break;
		}
		case "thisShiftDatePart":
		{
			fieldSql = GetDateFunc(field);
			TimeSpans result2 = _thisShiftResolver.GetThisShiftDateAsync().GetAwaiter().GetResult();
			if (result2 == null)
			{
				leftTime = $"'{DateTime.MinValue:yyyy-MM-dd}'";
				rightTime = $"'{DateTime.MaxValue:yyyy-MM-dd}'";
			}
			else
			{
				leftTime = $"'{result2.StartTime:yyyy-MM-dd}'";
				rightTime = $"'{result2.StartTime:yyyy-MM-dd}'";
			}
			break;
		}
		case "thisShiftDate":
		case "thisShiftDateRange":
		{
			fieldSql = field;
			TimeSpans result = _thisShiftResolver.GetThisShiftDateAsync().GetAwaiter().GetResult();
			if (result == null)
			{
				leftTime = $"'{DateTime.MinValue:yyyy-MM-dd HH:mm:ss}'";
				rightTime = $"'{DateTime.MaxValue:yyyy-MM-dd HH:mm:ss}'";
			}
			else
			{
				leftTime = $"'{result.StartTime:yyyy-MM-dd HH:mm:ss}'";
				rightTime = $"'{result.EndTime:yyyy-MM-dd HH:mm:ss}'";
			}
			break;
		}
		case "relative":
		{
			string? text3 = (string?)dateContent[1];
			int num = (int)dateContent[2];
			string text4 = dateContent[3].ToString();
			DateTime dateTime = DateTime.Now;
			if (text3 == "before")
			{
				num = -num;
			}
			switch (text4)
			{
			case "day":
				dateTime = dateTime.AddDays(num);
				break;
			case "hour":
				dateTime = dateTime.AddHours(num);
				break;
			case "minute":
				dateTime = dateTime.AddMinutes(num);
				break;
			case "second":
				dateTime = dateTime.AddSeconds(num);
				break;
			}
			DateTime value;
			DateTime value2;
			if (text3 == "before")
			{
				value = dateTime;
				value2 = DateTime.Now;
			}
			else
			{
				value = DateTime.Now;
				value2 = dateTime;
			}
			fieldSql = GetDateCastFunc(field);
			leftTime = $"'{value:yyyy-MM-dd HH:mm:ss}'";
			rightTime = $"'{value2:yyyy-MM-dd HH:mm:ss}'";
			break;
		}
		default:
		{
			string text2 = (string?)dateContent[1];
			string dateFormatter = GetDateFormatter(text);
			fieldSql = GetDateFormatFunc(field, dateFormatter);
			leftTime = "'" + text2 + "'";
			break;
		}
		}
	}

	private string GetSelectContentSql(string field, string compare, JToken value)
	{
		List<string> list = (from p in value["content"].Values()
			select p.ToString()).ToList();
		string text = list.First();
		if (compare != null)
		{
			int length = compare.Length;
			if (length <= 2)
			{
				if (length == 1)
				{
					switch (compare[0])
					{
					case '=':
						break;
					case '<':
					case '>':
						goto IL_030a;
					default:
						goto IL_0357;
					}
					if (list.Count > 1)
					{
						return field + " IN (" + string.Join(",", list.Select((string p) => "'" + p + "'")) + ")";
					}
					return $"{field} {compare} '{text}'";
				}
				if (length == 2)
				{
					char c = compare[0];
					if (c != '!')
					{
						if (c != '<')
						{
							if (c == '>' && compare == ">=")
							{
								goto IL_030a;
							}
						}
						else if (compare == "<=")
						{
							goto IL_030a;
						}
					}
					else if (compare == "!=")
					{
						if (list.Count > 1)
						{
							return field + " NOT IN (" + string.Join(",", list.Select((string p) => "'" + p + "'")) + ")";
						}
						return $"{field} {compare} '{text}'";
					}
				}
			}
			else
			{
				switch (length)
				{
				case 7:
					if (!(compare == "contain"))
					{
						break;
					}
					if (list.Count > 1)
					{
						return field + " IN (" + string.Join(",", list.Select((string p) => "'" + p + "'")) + ")";
					}
					if (string.IsNullOrEmpty(text))
					{
						return "1=1";
					}
					return field + " LIKE '%" + text + "%'";
				case 10:
					if (!(compare == "notContain"))
					{
						break;
					}
					if (list.Count > 1)
					{
						return field + " NOT IN (" + string.Join(",", list.Select((string p) => "'" + p + "'")) + ")";
					}
					return field + " NOT LIKE '%" + text + "%'";
				}
			}
		}
		goto IL_0357;
		IL_030a:
		return $"{field} {compare} '{text}'";
		IL_0357:
		throw new NotSupportedException("不支持的连接符:" + compare);
	}

	private string GetFieldName(object[] condition, MigratorTypeInfo? info)
	{
		string text = (string)condition[0];
		if (info != null && info.IdNameMap.TryGetValue(text, out string value))
		{
			text = value;
		}
		string fieldName = GetFieldName(text);
		if (info != null && info.GetFieldTypeOrUnknow(text) == FieldType.文本)
		{
			return CastTextField(fieldName);
		}
		return fieldName;
	}

	protected abstract string GetFieldName(string field);

	protected abstract string GetDateFormatter(string f);

	protected abstract string GetDateFunc(string field);

	protected abstract string GetDateFormatFunc(string field, string formatter);

	protected abstract string GetDateCastFunc(string field);

	protected virtual string CastTextField(string field)
	{
		return field;
	}

	public static DateTime GetThisWeekBegin(bool isMondayFirst = true)
	{
		DateTime today = DateTime.Today;
		DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
		int num = today.DayOfWeek - firstDayOfWeek;
		if (num < 0)
		{
			num += 7;
		}
		return today.AddDays(-num);
	}

	public static DateTime GetThisMonthBegin()
	{
		DateTime today = DateTime.Today;
		return new DateTime(today.Year, today.Month, 1);
	}

	public static DateTime GetThisQuarterBegin()
	{
		DateTime today = DateTime.Today;
		int month = ((today.Month - 1) / 3 + 1 - 1) * 3 + 1;
		return new DateTime(today.Year, month, 1);
	}

	public static DateTime GetThisQuarterEnd()
	{
		DateTime today = DateTime.Today;
		int month = ((today.Month - 1) / 3 + 1) * 3;
		return new DateTime(today.Year, month, 1).AddMonths(1).AddDays(-1.0).AddHours(23.0)
			.AddMinutes(59.0)
			.AddSeconds(59.0);
	}

	public static DateTime GetLastQuarterBegin()
	{
		return GetThisQuarterBegin().AddMonths(-3);
	}

	public static DateTime GetLastQuarterEnd()
	{
		return GetThisQuarterEnd().AddMonths(-3);
	}
}
