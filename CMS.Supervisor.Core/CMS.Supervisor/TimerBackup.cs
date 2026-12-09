using System;
using System.Linq;

namespace CMS.Supervisor;

public class TimerBackup
{
	public TimerBackupType Type { get; set; }

	public int Interval { get; set; } = 1;

	public TimeSpan StartTime { get; set; }

	public int[] SelectWeekDay { get; set; } = Array.Empty<int>();

	public int[] SelectMonthDay { get; set; } = Array.Empty<int>();

	public TimerBackup Clone()
	{
		return new TimerBackup
		{
			Type = Type,
			Interval = Interval,
			StartTime = StartTime,
			SelectMonthDay = SelectMonthDay.ToArray(),
			SelectWeekDay = SelectWeekDay.ToArray()
		};
	}

	public void Apply(TimerBackup backup)
	{
		Type = backup.Type;
		Interval = backup.Interval;
		StartTime = backup.StartTime;
		SelectWeekDay = backup.SelectWeekDay;
		SelectMonthDay = backup.SelectMonthDay;
	}

	public string ToCron()
	{
		string text = $"{StartTime.Seconds} {StartTime.Minutes} {StartTime.Hours}";
		if (Type != TimerBackupType.PreDay)
		{
			if (Type != TimerBackupType.PreMonth)
			{
				text += " ?";
			}
			else
			{
				text = ((!SelectMonthDay.Any((int x) => x == -1)) ? (text + " " + string.Join(",", SelectMonthDay)) : (text + " L"));
			}
		}
		else
		{
			text += $" */{Interval}";
		}
		text += " *";
		if (Type == TimerBackupType.PreWeek)
		{
			return text + " " + string.Join(",", SelectWeekDay);
		}
		return text + " ?";
	}
}
