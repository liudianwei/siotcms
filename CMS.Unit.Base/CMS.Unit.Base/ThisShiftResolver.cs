using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Base.Core;
using CMS.Unit.Base.Core.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CMS.Unit.Base;

public class ThisShiftResolver : IThisShiftResolver
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	public ThisShiftResolver(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScopeFactory = serviceScopeFactory;
	}

	public async Task<TimeSpans?> GetThisShiftAsync()
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		List<Shift> list = (await scope.ServiceProvider.GetRequiredService<IShiftRepository>().GetAllAsync()).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		DateTime now = DateTime.Now;
		DateTime today = now.Date;
		List<TimeSpans> source = list.Select((Shift s) => ShiftToTimeSpans(s, today)).ToList();
		TimeSpans timeSpans = source.FirstOrDefault((TimeSpans s) => s.InSpan(now));
		if (timeSpans != null)
		{
			return timeSpans;
		}
		return source.Select(GetPrevious).FirstOrDefault((TimeSpans s) => s.InSpan(now));
	}

	public async Task<TimeSpans?> GetThisShiftDateAsync()
	{
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		List<Shift> list = (await scope.ServiceProvider.GetRequiredService<IShiftRepository>().GetAllAsync()).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		DateTime now = DateTime.Now;
		DateTime date = now.Date;
		TimeSpans timeSpans = new TimeSpans
		{
			StartTime = GetShiftTime(date, list.First().StartTime),
			EndTime = GetShiftTime(date, list.Last().EndTime)
		};
		if (timeSpans.InSpan(now))
		{
			return timeSpans;
		}
		TimeSpans previous = GetPrevious(timeSpans);
		if (previous.InSpan(now))
		{
			return previous;
		}
		return null;
	}

	private DateTime GetShiftTime(DateTime dateOnly, string time)
	{
		int[] array = time.Split(':').Select(int.Parse).ToArray();
		int num = array[0] * 60 + array[1];
		return dateOnly.AddMinutes(num);
	}

	private TimeSpans ShiftToTimeSpans(Shift shift, DateTime dateOnly)
	{
		return new TimeSpans
		{
			StartTime = GetShiftTime(dateOnly, shift.StartTime),
			EndTime = GetShiftTime(dateOnly, shift.EndTime)
		};
	}

	private TimeSpans GetPrevious(TimeSpans timeSpans)
	{
		return new TimeSpans
		{
			StartTime = timeSpans.StartTime.AddDays(-1.0),
			EndTime = timeSpans.EndTime.AddDays(-1.0)
		};
	}
}
