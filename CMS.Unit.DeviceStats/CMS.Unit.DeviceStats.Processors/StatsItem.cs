using System;
using System.Collections.Generic;

namespace CMS.Unit.DeviceStats.Processors;

public class StatsItem
{
	public Guid DeviceId { get; set; }

	public IDictionary<string, decimal> StatePeriods { get; } = new Dictionary<string, decimal>();

	public DateTime CurrentStartTime { get; set; }

	public decimal GetActualStatePeriod(string state, DateTime? now = null)
	{
		decimal historyRunningPeriod = GetHistoryRunningPeriod(state);
		decimal num = 0m;
		if (now.HasValue)
		{
			num = (decimal)(now.Value - CurrentStartTime).TotalMinutes;
		}
		if (num < 0m)
		{
			num = 0m;
		}
		return historyRunningPeriod + num;
	}

	public void UpdateStatePeriod(string state, DateTime now)
	{
		double num = (now - CurrentStartTime).TotalMinutes;
		if (num < 0.0)
		{
			num = 0.0;
		}
		StatePeriods[state] += (decimal)num;
		CurrentStartTime = now;
	}

	private decimal GetHistoryRunningPeriod(string state)
	{
		if (StatePeriods.TryGetValue(state, out var value))
		{
			return value;
		}
		return 0m;
	}
}
