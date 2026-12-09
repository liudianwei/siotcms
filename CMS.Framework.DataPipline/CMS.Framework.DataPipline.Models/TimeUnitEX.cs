using System;

namespace CMS.Framework.DataPipline.Models;

public static class TimeUnitEX
{
	public static int? ToSeconds(this TimeUnit unit, int? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		return unit switch
		{
			TimeUnit.秒 => (int?)(int)TimeSpan.FromSeconds(value.Value).TotalSeconds, 
			TimeUnit.分 => (int)TimeSpan.FromMinutes(value.Value).TotalSeconds, 
			TimeUnit.时 => (int)TimeSpan.FromHours(value.Value).TotalSeconds, 
			TimeUnit.日 => (int)TimeSpan.FromDays(value.Value).TotalSeconds, 
			TimeUnit.周 => (int)TimeSpan.FromDays(value.Value * 7).TotalSeconds, 
			TimeUnit.月 => (int)TimeSpan.FromDays(value.Value * 30).TotalSeconds, 
			TimeUnit.年 => (int)TimeSpan.FromDays(value.Value * 365).TotalSeconds, 
			_ => null, 
		};
	}
}
