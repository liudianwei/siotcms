using System;
using System.Linq;

namespace CMS.Unit.Base.Core.Dto;

public struct ShiftTime
{
	public bool IsNextDay { get; set; }

	public string Time { get; set; }

	public static ShiftTime Parse(string value)
	{
		ShiftTime result = default;
		int[] array = (from p in value.Split(':')
			select int.Parse(p)).ToArray();
		if (array[0] >= 24)
		{
			result.IsNextDay = true;
			array[0] -= 24;
		}
		result.Time = new TimeOnly(array[0], array[1], 0).ToString("HH:mm");
		return result;
	}

	public override string ToString()
	{
		TimeOnly timeOnly = TimeOnly.Parse(Time);
		int num = (IsNextDay ? 24 : 0);
		return $"{timeOnly.Hour + num}:{timeOnly.Minute}";
	}

	public static bool operator >(ShiftTime left, ShiftTime right)
	{
		if (left.IsNextDay && !right.IsNextDay)
		{
			return true;
		}
		if (!left.IsNextDay && right.IsNextDay)
		{
			return false;
		}
		return TimeOnly.Parse(left.Time) > TimeOnly.Parse(right.Time);
	}

	public static bool operator <(ShiftTime left, ShiftTime right)
	{
		if (left.IsNextDay && !right.IsNextDay)
		{
			return false;
		}
		if (!left.IsNextDay && right.IsNextDay)
		{
			return true;
		}
		return TimeOnly.Parse(left.Time) < TimeOnly.Parse(right.Time);
	}
}
