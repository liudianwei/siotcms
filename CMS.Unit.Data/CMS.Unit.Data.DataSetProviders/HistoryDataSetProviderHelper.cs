using System;
using System.Collections.Generic;
using System.Globalization;
using CMS.DataPersistence.DynamicExpression;
using CMS.Unit.Base.Core;
using Newtonsoft.Json.Linq;

namespace CMS.Unit.Data.DataSetProviders;

public class HistoryDataSetProviderHelper
{
	private readonly IThisShiftResolver _thisShiftResolver;

	public HistoryDataSetProviderHelper(IThisShiftResolver thisShiftResolver)
	{
		_thisShiftResolver = thisShiftResolver;
	}

	public void GetHistoryWhereItems(string? json, out bool hasLeft, out bool hasRight, out DateTime leftTime, out DateTime rightTime, out bool isEquals, out bool leftEquals, out bool rightEquals)
	{
		leftEquals = (rightEquals = false);
		isEquals = false;
		leftTime = DateTime.MinValue;
		rightTime = DateTime.MaxValue;
		hasLeft = false;
		hasRight = false;
		new List<string>();
		bool isMondayFirst = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek == DayOfWeek.Monday;
		if (string.IsNullOrWhiteSpace(json))
		{
			return;
		}
		foreach (JArray item in JArray.Parse(json))
		{
			if (!(item[0].ToString() == "记录时间") || !(item[2] is JObject jObject))
			{
				continue;
			}
			string text = null;
			string text2 = null;
			if (jObject.TryGetValue("content", out JToken value) && value is JArray jArray2)
			{
				DateTime? dateTime = null;
				DateTime? dateTime2 = null;
				DateTime now = DateTime.Now;
				bool flag = false;
				int? num = null;
				switch (jArray2[0].ToString())
				{
				case "today":
					dateTime = DateTime.Parse(GetMinTime(now.ToString("yyyy-MM-dd")));
					dateTime2 = DateTime.Parse(GetMaxTime(now.ToString("yyyy-MM-dd")));
					break;
				case "yesterday":
					dateTime = new DateTime(now.Year, now.Month, now.Day).AddDays(-1.0);
					dateTime2 = new DateTime(now.Year, now.Month, now.Day).AddSeconds(-1.0);
					break;
				case "thisWeek":
					dateTime = AggregationQueryConditionHelperBase.GetThisWeekBegin(isMondayFirst);
					dateTime2 = AggregationQueryConditionHelperBase.GetThisWeekBegin(isMondayFirst).AddDays(7.0).AddSeconds(-1.0);
					break;
				case "lastWeek":
					dateTime = AggregationQueryConditionHelperBase.GetThisWeekBegin(isMondayFirst).AddDays(-7.0);
					dateTime2 = AggregationQueryConditionHelperBase.GetThisWeekBegin(isMondayFirst).AddSeconds(-1.0);
					break;
				case "thisMonth":
					dateTime = AggregationQueryConditionHelperBase.GetThisMonthBegin();
					dateTime2 = AggregationQueryConditionHelperBase.GetThisMonthBegin().AddMonths(1).AddSeconds(-1.0);
					break;
				case "lastMonth":
					dateTime = AggregationQueryConditionHelperBase.GetThisMonthBegin().AddMonths(-1);
					dateTime2 = AggregationQueryConditionHelperBase.GetThisMonthBegin().AddSeconds(-1.0);
					break;
				case "thisQuarter":
					dateTime = AggregationQueryConditionHelperBase.GetThisQuarterBegin();
					dateTime2 = AggregationQueryConditionHelperBase.GetThisQuarterEnd();
					break;
				case "lastQuarter":
					dateTime = AggregationQueryConditionHelperBase.GetLastQuarterBegin();
					dateTime2 = AggregationQueryConditionHelperBase.GetLastQuarterEnd();
					break;
				case "thisYear":
					dateTime = new DateTime(DateTime.Today.Year, 1, 1);
					dateTime2 = dateTime.Value.AddYears(1).AddSeconds(-1.0);
					break;
				case "lastYear":
					dateTime = new DateTime(DateTime.Today.Year - 1, 1, 1);
					dateTime2 = dateTime.Value.AddYears(1).AddSeconds(-1.0);
					break;
				case "thisHour":
					dateTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
					dateTime2 = dateTime.Value.AddHours(1.0).AddSeconds(-1.0);
					break;
				case "thisShift":
				{
					TimeSpans result = _thisShiftResolver.GetThisShiftAsync().GetAwaiter().GetResult();
					if (result == null)
					{
						dateTime = DateTime.MinValue;
						dateTime2 = DateTime.MaxValue;
					}
					else
					{
						dateTime = result.StartTime;
						dateTime2 = result.EndTime;
					}
					break;
				}
				case "thisShiftDatePart":
				{
					TimeSpans result3 = _thisShiftResolver.GetThisShiftDateAsync().GetAwaiter().GetResult();
					if (result3 == null)
					{
						dateTime = DateTime.MinValue;
						dateTime2 = DateTime.MaxValue;
					}
					else
					{
						dateTime = new DateTime(result3.StartTime.Year, result3.StartTime.Month, result3.StartTime.Day).AddDays(-1.0);
						dateTime2 = dateTime.Value.AddDays(1.0).AddSeconds(-1.0);
					}
					break;
				}
				case "thisShiftDate":
				case "thisShiftDateRange":
				{
					TimeSpans result2 = _thisShiftResolver.GetThisShiftDateAsync().GetAwaiter().GetResult();
					if (result2 == null)
					{
						dateTime = DateTime.MinValue;
						dateTime2 = DateTime.MaxValue;
					}
					else
					{
						dateTime = result2.StartTime;
						dateTime2 = result2.EndTime;
					}
					break;
				}
				case "relative":
				{
					string text3 = (string?)jArray2[1];
					int num2 = (int)jArray2[2];
					string text4 = jArray2[3].ToString();
					DateTime dateTime3 = DateTime.Now;
					if (text3 == "before")
					{
						num2 = -num2;
					}
					switch (text4)
					{
					case "day":
						dateTime3 = dateTime3.AddDays(num2);
						break;
					case "hour":
						dateTime3 = dateTime3.AddHours(num2);
						break;
					case "minute":
						dateTime3 = dateTime3.AddMinutes(num2);
						break;
					case "second":
						dateTime3 = dateTime3.AddSeconds(num2);
						break;
					}
					DateTime value2;
					DateTime value3;
					if (text3 == "before")
					{
						value2 = dateTime3;
						value3 = DateTime.Now;
					}
					else
					{
						value2 = DateTime.Now;
						value3 = dateTime3;
					}
					dateTime = value2;
					dateTime2 = value3;
					break;
				}
				default:
				{
					JToken jToken = jArray2[1];
					text = ((jToken != null) ? jToken.Value<string>() : null);
					num = text.Length;
					text2 = text;
					flag = true;
					break;
				}
				}
				if (!flag)
				{
					text = dateTime?.ToString("yyyy-MM-dd HH:mm:ss");
					text2 = dateTime2?.ToString("yyyy-MM-dd HH:mm:ss");
					if (num.HasValue)
					{
						text = text.Substring(0, num.Value);
						text2 = text2.Substring(0, num.Value);
					}
				}
			}
			switch (item[1].ToString())
			{
			case "<":
				rightTime = ((DateTime.Parse(GetMinTime(text)) < rightTime || rightTime == DateTime.MaxValue) ? DateTime.Parse(GetMinTime(text)) : rightTime);
				hasRight = true;
				break;
			case "<=":
				rightTime = ((DateTime.Parse(GetMaxTime(text2)) < rightTime || rightTime == DateTime.MaxValue) ? DateTime.Parse(GetMaxTime(text2)) : rightTime);
				hasRight = true;
				rightEquals = true;
				break;
			case ">":
				leftTime = ((DateTime.Parse(GetMaxTime(text2)) > leftTime || leftTime == DateTime.MinValue) ? DateTime.Parse(GetMaxTime(text2)) : leftTime);
				hasLeft = true;
				break;
			case ">=":
				leftTime = ((DateTime.Parse(GetMinTime(text)) > leftTime || leftTime == DateTime.MinValue) ? DateTime.Parse(GetMinTime(text)) : leftTime);
				hasLeft = true;
				leftEquals = true;
				break;
			case "=":
				isEquals = true;
				leftTime = ((DateTime.Parse(GetMinTime(text)) > leftTime || leftTime == DateTime.MinValue) ? DateTime.Parse(GetMinTime(text)) : leftTime);
				rightTime = ((DateTime.Parse(GetMaxTime(text2)) < rightTime || rightTime == DateTime.MaxValue) ? DateTime.Parse(GetMaxTime(text2)) : rightTime);
				hasLeft = (hasRight = true);
				leftEquals = (rightEquals = true);
				break;
			}
		}
	}

	private string FillTime(string time, bool max)
	{
		if (time.Length == 7)
		{
			DateTime dateTime = DateTime.Parse(time + "-1");
			if (max)
			{
				dateTime = dateTime.AddMonths(1).AddSeconds(-1.0);
			}
			return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
		}
		if (time.Length == 4)
		{
			DateTime dateTime2 = DateTime.Parse(time + "-1-1");
			if (max)
			{
				dateTime2 = dateTime2.AddYears(1).AddSeconds(-1.0);
			}
			return dateTime2.ToString("yyyy-MM-dd HH:mm:ss");
		}
		if (time.Length == 10)
		{
			DateTime dateTime3 = DateTime.Parse(time);
			if (max)
			{
				dateTime3 = dateTime3.AddDays(1.0).AddSeconds(-1.0);
			}
			return dateTime3.ToString("yyyy-MM-dd HH:mm:ss");
		}
		return time;
	}

	private string GetMinTime(string time)
	{
		time = FillTime(time, max: false);
		string text = "0001-01-01 00:00:00";
		return time + text.Substring(time.Length);
	}

	private string GetMaxTime(string time)
	{
		time = FillTime(time, max: true);
		string text = "0001-12-31 23:59:59";
		return time + text.Substring(time.Length);
	}
}
