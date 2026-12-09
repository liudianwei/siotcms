using System;
using System.Linq;
using CMS.Project.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class InnerVariableSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IVarTagRepository> _repository;

	public InnerVariableSumStatisticWork(Lazy<IVarTagRepository> repository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			int num = (from x in _repository.Value.AsQueryable()
				where (int)x.Type != 1
				select x).Count();
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "InnerVariableSum",
					StatisticValue = num
				}
			});
		}
	}
}
