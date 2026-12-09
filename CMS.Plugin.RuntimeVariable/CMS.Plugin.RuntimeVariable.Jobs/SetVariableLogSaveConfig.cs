using System;
using Structing.Quartz;
using Structing.Quartz.Annotations;

namespace CMS.Plugin.RuntimeVariable.Jobs;

[ConfigJob(typeof(SetVariableLogSaveJob))]
internal class SetVariableLogSaveConfig : SimpleJobConfiger
{
	protected override IQuartzSchedule GetSchedule(IJobTriggerScheduleJobContext context)
	{
		return SimpleJobConfiger.Simple(TimeSpan.FromSeconds(5.0), null);
	}
}
