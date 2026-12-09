using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class QuartzCronAttribute : Attribute
{
	public string Cron { get; }

	public QuartzCronAttribute(string cron)
	{
		Cron = cron ?? throw new ArgumentNullException("cron");
	}
}
