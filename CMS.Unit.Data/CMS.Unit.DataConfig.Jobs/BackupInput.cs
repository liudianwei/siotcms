using System;

namespace CMS.Unit.DataConfig.Jobs;

public class BackupInput : TableJobInput
{
	public Func<DateTime, DateTime> KeepsFunction { get; set; }

	public override string Key => "backup." + base.Key;
}
