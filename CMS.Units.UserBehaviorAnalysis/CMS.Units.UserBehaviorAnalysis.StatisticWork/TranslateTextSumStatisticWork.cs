using System;
using System.Linq;
using CMS.Project.Abstractions;
using CMS.Unit.MultipleLanguage.Models;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class TranslateTextSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<ITranslationRepository> _translationRepository;

	public TranslateTextSumStatisticWork(Lazy<ITranslationRepository> translationRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_translationRepository = translationRepository ?? throw new ArgumentNullException("translationRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			int num = _translationRepository.Value.AsQueryable().Count((Translation p) => p.Text != null);
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "TranslateTextSum",
					StatisticValue = num
				}
			});
		}
	}
}
