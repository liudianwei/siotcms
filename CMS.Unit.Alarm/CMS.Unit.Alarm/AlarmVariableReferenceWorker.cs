using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.DataPipline.DataSourceImpl;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;

namespace CMS.Unit.Alarm;

public class AlarmVariableReferenceWorker : IVariableReferenceWorker
{
	private const string 报警模块 = "报警模块";

	private const string 报警配置 = "报警配置";

	private readonly IAlarmPointRepository _alarmPointRepository;

	private readonly IAlarmGroupRepository _alarmGroupRepository;

	public AlarmVariableReferenceWorker(IAlarmPointRepository alarmPointRepository, IAlarmGroupRepository alarmGroupRepository)
	{
		_alarmPointRepository = alarmPointRepository ?? throw new ArgumentNullException("alarmPointRepository");
		_alarmGroupRepository = alarmGroupRepository ?? throw new ArgumentNullException("alarmGroupRepository");
	}

	public string GetModuleName()
	{
		return "报警模块";
	}

	public List<string> GetReferenceTypeList()
	{
		return new List<string> { "报警配置" };
	}

	public async Task<List<VariableReferenceRecord>> FindVariableReference(List<string> variablenNames)
	{
		IEnumerable<AlarmPoint> allAlarmPoint = await _alarmPointRepository.GetAllAsync();
		IEnumerable<AlarmGroup> allAlarmGroup = await _alarmGroupRepository.GetAllAsync();
		List<VariableReferenceRecord> result = new List<VariableReferenceRecord>();
		allAlarmPoint.ToList().ForEach((AlarmPoint p) =>
		{
			variablenNames.ForEach((string variablenName) =>
			{
				if (TriggerExpressionHelper.ContainsVariable(p.Expression, variablenName))
				{
					result.Add(new VariableReferenceRecord
					{
						Key = variablenName,
						ModuleName = "报警模块",
						GroupName = allAlarmGroup.FirstOrDefault((AlarmGroup g) => g.Id == p.GroupID)?.Name,
						Type = "报警配置",
						LocationDescription = p.Name
					});
				}
			});
		});
		return result;
	}

	public async Task RedirectVariableReference(Dictionary<string, string> variablenNamePairs)
	{
		List<AlarmPoint> matchAlarmPoint = new List<AlarmPoint>();
		(await _alarmPointRepository.GetAllAsync()).ToList().ForEach((AlarmPoint p) =>
		{
			bool isUpdate = false;
			variablenNamePairs.ToList().ForEach((KeyValuePair<string, string> kv) =>
			{
				if (p.Expression.Contains(kv.Key))
				{
					p.Expression = TriggerExpressionHelper.ReplaceVariables(p.Expression, kv.Key, kv.Value);
					isUpdate = true;
				}
			});
			if (isUpdate)
			{
				matchAlarmPoint.Add(p);
			}
		});
		await _alarmPointRepository.UpdateRangeAsync(matchAlarmPoint);
	}
}
