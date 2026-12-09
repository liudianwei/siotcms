using System;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class AggregateTableSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IAggregateTableRepository> _aggregateTableRepository;

	public AggregateTableSumStatisticWork(Lazy<IAggregateTableRepository> aggregateTableRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_aggregateTableRepository = aggregateTableRepository ?? throw new ArgumentNullException("aggregateTableRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			long allAggregateTableCount = _aggregateTableRepository.Value.GetAllAggregateTableCount();
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "AggregateTableSum",
					StatisticValue = allAggregateTableCount
				}
			});
		}
	}
}
