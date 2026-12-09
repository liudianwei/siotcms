using System;
using CMS.Project.Abstractions;
using CMS.Unit.DataConfig.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class FilingTableSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IFilingTableRepository> _filingTableRepository;

	public FilingTableSumStatisticWork(Lazy<IFilingTableRepository> filingTableRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_filingTableRepository = filingTableRepository ?? throw new ArgumentNullException("filingTableRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			long allFilingTableCount = _filingTableRepository.Value.GetAllFilingTableCount();
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "FilingTableSum",
					StatisticValue = allFilingTableCount
				}
			});
		}
	}
}
