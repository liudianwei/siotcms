using System;
using System.Linq;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class AlarmPointSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IAlarmPointRepository> _alarmPointRepository;

	public AlarmPointSumStatisticWork(Lazy<IAlarmPointRepository> alarmPointRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_alarmPointRepository = alarmPointRepository ?? throw new ArgumentNullException("alarmPointRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			int num = _alarmPointRepository.Value.AsQueryable().Count();
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "AlarmPointSum",
					StatisticValue = num
				}
			});
		}
	}
}
