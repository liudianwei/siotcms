using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CMS.Plugin.DataMiningTry.Services;
using Scriban;

namespace CMS.Plugin.DataMiningTry;

public static class MiningRecordModelExtensions
{
	public static string Analysis(this MiningRecordModel m, decimal step)
	{
		List<VariableErrorRecorder> list = new List<VariableErrorRecorder>();
		int num = 1;
		foreach (MiningRecorder recorder in m.Recorders)
		{
			VariableErrorRecorder variableErrorRecorder = new VariableErrorRecorder
			{
				Variable = recorder.Variable,
				Errors = new List<ErrorRecorder>()
			};
			List<MiningRecord> list2 = recorder.Sort();
			variableErrorRecorder.Total = list2.Count;
			for (int i = 0; i < list2.Count; i++)
			{
				MiningRecord miningRecord = null;
				MiningRecord miningRecord2 = list2[i];
				MiningRecord next = null;
				if (i != 0)
				{
					miningRecord = list2[i - 1];
				}
				if (i + 1 < list2.Count)
				{
					next = list2[i + 1];
				}
				decimal? num2 = miningRecord2.DecimalSub();
				if (!(num2 == (decimal?)step))
				{
					variableErrorRecorder.Errors.Add(new ErrorRecorder
					{
						Actual = num2,
						Dataindex = i,
						Index = num++,
						Next = next,
						Prev = miningRecord,
						Target = miningRecord2,
						Type = ErrorRecordeTypes.ChangedNotEqualsStep,
						Elapsedtime = ((miningRecord == null) ? null : (miningRecord2.Time - miningRecord.Time).ToString())
					});
				}
				if (miningRecord != null)
				{
					miningRecord2.Subtime = (miningRecord2.Time - miningRecord.Time).ToString();
				}
			}
			variableErrorRecorder.Distintcount = variableErrorRecorder.Errors.DistinctBy((ErrorRecorder x) => x.Dataindex).Count();
			if (variableErrorRecorder.Errors.Count != 0)
			{
				list.Add(variableErrorRecorder);
				if (variableErrorRecorder.Distintcount == 0)
				{
					variableErrorRecorder.Proportion = "0";
				}
				else
				{
					variableErrorRecorder.Proportion = ((double)variableErrorRecorder.Distintcount / (double)list2.Count * 100.0).ToString("F10").Trim('0').Trim('.');
				}
			}
		}
		Template template = Template.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(new Uri(m.GetType().Assembly.Location).AbsolutePath), "Templates", "ReportTemplate.txt")));
		int num3 = list.Sum((VariableErrorRecorder q) => q.Errors.DistinctBy((ErrorRecorder x) => x.Dataindex).Count());
		int num4 = m.Recorders.Sum((MiningRecorder x) => x.Records.Count);
		var model = new
		{
			Startt = m.CreateTime.ToString("yyyy-MM-dd HH:mm:ss.fff"),
			Endt = m.EndTime.ToString("yyyy-MM-dd HH:mm:ss.fff"),
			Step = step.ToString().TrimEnd('0').TrimEnd('.'),
			Variables = m.Variables,
			Recorders = m.Recorders,
			Errs = list,
			Errcount = num3,
			Varcount = m.Variables.Length,
			Totalsample = num4,
			Proportion = ((num4 == 0 || num3 == 0) ? "0" : ((double)num3 / (double)num4 * 100.0).ToString("F10").Trim('0').Trim('.'))
		};
		return template.Render(model);
	}
}
