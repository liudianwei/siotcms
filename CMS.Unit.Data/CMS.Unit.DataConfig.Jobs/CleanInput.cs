using System;

namespace CMS.Unit.DataConfig.Jobs;

public class CleanInput : TableJobInput
{
	public Func<DateTime, DateTime> KeepsFunction { get; set; }

	public bool CleanAll { get; set; }

	public override string Key => "clean." + base.Key;
}
