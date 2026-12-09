using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.Unit.Base.Core.Dto;
using CMS.Unit.Base.Core.Models;

namespace CMS.Unit.Base;

public static class ShiftHelper
{
	public static ShiftConfig ToShiftConfig<T>(IEnumerable<T> shifts) where T : IShift
	{
		List<T> source = shifts.ToList();
		ShiftConfig shiftConfig = new ShiftConfig();
		shiftConfig.Count = Enumerable.Count(source);
		shiftConfig.Shifts = Array.Empty<ShiftTimeArray>();
		if (source.Any())
		{
			ShiftTimeArray[] array = (from p in source
				select new ShiftTimeArray
				{
					ShiftName = p.Name,
					StartTime = ShiftTime.Parse(p.StartTime),
					EndTime = ShiftTime.Parse(p.EndTime)
				} into p
				orderby p.StartTime.IsNextDay, p.StartTime.Time
				select p).ToArray();
			shiftConfig.StartTime = array.First().StartTime;
			shiftConfig.EndTime = array.Last().EndTime;
			shiftConfig.Shifts = array;
		}
		return shiftConfig;
	}

	public static ShiftTemplateConfig ToShiftTemplateConfig(IEnumerable<ShiftTemplateItem> items)
	{
		ShiftConfig shiftConfig = ToShiftConfig(items);
		return new ShiftTemplateConfig
		{
			Count = shiftConfig.Count,
			StartTime = shiftConfig.StartTime,
			EndTime = shiftConfig.EndTime,
			Shifts = shiftConfig.Shifts
		};
	}

	public static void ValidateConfig(ShiftConfig shiftConfig, ILanguageRoot lang)
	{
		if (shiftConfig.Shifts == null || shiftConfig.Shifts.Length == 0)
		{
			return;
		}
		if (shiftConfig.Shifts != null && shiftConfig.Count != shiftConfig.Shifts.Length)
		{
			throw new CMSArgumentException(lang["Shift:CountNotMatch", Array.Empty<object>()]);
		}
		if (shiftConfig.Shifts.Any((ShiftTimeArray p) => string.IsNullOrEmpty(p.ShiftName)))
		{
			throw new CMSArgumentException(lang["Shift:NameEmpty", Array.Empty<object>()]);
		}
		if (shiftConfig.Shifts.Any((ShiftTimeArray p) => !TimeOnly.TryParse(p.StartTime.Time, out var result) || !TimeOnly.TryParse(p.EndTime.Time, out result)))
		{
			throw new CMSArgumentException(lang["Shift:TimeFormatError", Array.Empty<object>()]);
		}
		if (shiftConfig.Shifts.Any((ShiftTimeArray p) => p.StartTime > p.EndTime))
		{
			throw new CMSArgumentException(lang["Shift:StartTimeError", Array.Empty<object>()]);
		}
		for (int num = 1; num < shiftConfig.Shifts.Length; num++)
		{
			if (shiftConfig.Shifts[num].StartTime < shiftConfig.Shifts[num - 1].EndTime)
			{
				throw new CMSArgumentException(lang["Shift:TimeOverlap", Array.Empty<object>()]);
			}
		}
		if (shiftConfig.EndTime.IsNextDay && TimeOnly.Parse(shiftConfig.EndTime.Time) > TimeOnly.Parse(shiftConfig.StartTime.Time))
		{
			throw new CMSArgumentException(lang["Shift:TimeOverflow", Array.Empty<object>()]);
		}
		if (!(from p in shiftConfig.Shifts
			group p by p.ShiftName).Any((IGrouping<string, ShiftTimeArray> g) => g.Count() > 1))
		{
			return;
		}
		throw new CMSArgumentException(lang["Shift:NameDuplicate", Array.Empty<object>()]);
	}
}
