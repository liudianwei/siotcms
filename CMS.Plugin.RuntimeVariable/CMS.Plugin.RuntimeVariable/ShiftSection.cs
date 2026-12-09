using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.Base.Core.Models;

namespace CMS.Plugin.RuntimeVariable;

public class ShiftSection
{
	public TimeOnly Start { get; init; }

	public TimeOnly End { get; init; }

	public string Name { get; init; } = string.Empty;

	public static ShiftSection[] FromShifts(Shift[] shifts)
	{
		if (shifts == null)
		{
			return Array.Empty<ShiftSection>();
		}
		List<ShiftSection> list = new List<ShiftSection>();
		foreach (Shift shift in shifts)
		{
			bool flag = false;
			int[] array = (from p in shift.StartTime.Split(':')
				select int.Parse(p)).ToArray();
			if (array[0] >= 24)
			{
				array[0] -= 24;
				flag = true;
			}
			TimeOnly start = new TimeOnly(array[0], array[1]);
			bool flag2 = false;
			int[] array2 = (from p in shift.EndTime.Split(':')
				select int.Parse(p)).ToArray();
			if (array2[0] >= 24)
			{
				array2[0] -= 24;
				flag2 = true;
			}
			TimeOnly end = new TimeOnly(array2[0], array2[1]);
			if (!flag && flag2)
			{
				list.Add(new ShiftSection
				{
					Name = shift.Name,
					Start = start,
					End = TimeOnly.MaxValue
				});
				list.Add(new ShiftSection
				{
					Name = shift.Name,
					Start = TimeOnly.MinValue,
					End = end
				});
			}
			else
			{
				list.Add(new ShiftSection
				{
					Name = shift.Name,
					Start = start,
					End = end
				});
			}
		}
		return list.ToArray();
	}
}
