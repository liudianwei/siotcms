using System;

namespace SYC.Tool.Quartz.Annotations;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class QuartzDescriptIdentityAttribute : Attribute
{
	public string Descript { get; }

	public QuartzDescriptIdentityAttribute(string descript)
	{
		Descript = descript;
	}
}
