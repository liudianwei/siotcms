using System;
using System.Linq;

namespace CMS.Unit.DeviceStats.Models.Dtos.Data;

/// <summary>
/// 班次或班次日的计划时间
/// </summary>
public class ShiftOrDatePlan
{
	/// <summary>
	/// 班次或班次日的开始时间
	/// </summary>
	public DateTime StartTime { get; set; }

	/// <summary>
	/// 班次或班次日的完整时长分钟数
	/// </summary>
	public int FullPlanMinutes { get; set; }

	/// <summary>
	/// 当班时间占当班次日的比例；
	/// 当统计范围为班次日时，此值为1；
	/// 因为变量传入的计划时间总是日计划，因此要计算班次的时间比例。
	/// </summary>
	public decimal TimeRate { get; set; }

	/// <summary>
	/// 从班次开始时间到指定时间的运行分钟数
	/// </summary>
	/// <param name="endTime">指定的时间</param>
	/// <returns>分钟数</returns>
	public decimal RunMinutes(DateTime endTime)
	{
		double num = (endTime - StartTime).TotalMinutes;
		if (num < 0.0)
		{
			num += 1440.0;
		}
		return (decimal)num;
	}

	/// <summary>
	/// 到指定时间与完整时长的比率
	/// </summary>
	/// <param name="endTime"></param>
	/// <returns></returns>
	public decimal RunRate(DateTime endTime)
	{
		if (FullPlanMinutes <= 0)
		{
			return 0m;
		}
		return RunMinutes(endTime) / (decimal)FullPlanMinutes;
	}

	/// <summary>
	/// 班次时长的分钟数
	/// </summary>
	/// <param name="startTime">开始时间，如8:0</param>
	/// <param name="endTime">结束时间，如32:0</param>
	/// <returns>分钟数</returns>
	public static int ShiftMinutes(string startTime, string endTime)
	{
		int[] array = startTime.Split(':').Select(int.Parse).ToArray();
		int[] array2 = endTime.Split(':').Select(int.Parse).ToArray();
		int num = array[0] * 60 + array[1];
		return array2[0] * 60 + array2[1] - num;
	}

	/// <summary>
	/// 获得班次的时间
	/// </summary>
	/// <param name="dateOnly">日期，不应包含时间</param>
	/// <param name="time">班次时间字符串，如12:00</param>
	/// <returns></returns>
	public static DateTime GetShiftTime(DateTime dateOnly, string time)
	{
		int[] array = time.Split(':').Select(int.Parse).ToArray();
		int num = array[0] * 60 + array[1];
		return dateOnly.AddMinutes(num);
	}
}
