using System;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class CalculatedFieldSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IFilingTableRepository> _filingTableRepository;

	private readonly Lazy<IAggregateTableRepository> _aggregateTableRepository;

	public CalculatedFieldSumStatisticWork(Lazy<IFilingTableRepository> filingTableRepository, Lazy<IAggregateTableRepository> aggregateTableRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_filingTableRepository = filingTableRepository ?? throw new ArgumentNullException("filingTableRepository");
		_aggregateTableRepository = aggregateTableRepository ?? throw new ArgumentNullException("aggregateTableRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			long allFilingTableFieldCount = _filingTableRepository.Value.GetAllFilingTableFieldCount(isCalculated: true);
			long allAggregateTableFieldCount = _aggregateTableRepository.Value.GetAllAggregateTableFieldCount(isCalculated: true);
			long num = allFilingTableFieldCount + allAggregateTableFieldCount;
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "CalculatedFieldSum",
					StatisticValue = num
				}
			});
		}
	}
}
