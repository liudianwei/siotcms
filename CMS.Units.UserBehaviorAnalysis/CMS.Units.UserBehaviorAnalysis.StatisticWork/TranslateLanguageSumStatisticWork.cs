using System;
using System.Linq;
using CMS.Project.Abstractions;
using CMS.Unit.MultipleLanguage.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class TranslateLanguageSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<ILanguageListRepository> _languageListRepository;

	public TranslateLanguageSumStatisticWork(Lazy<ILanguageListRepository> languageListRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_languageListRepository = languageListRepository ?? throw new ArgumentNullException("languageListRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState == ProjectState.Started)
		{
			int num = _languageListRepository.Value.AsQueryable().Count();
			_recorder.WriteLog(new UserBehaviorAnalysisLog
			{
				Statistic = new Statistic
				{
					StatisticType = "TranslateLanguageSum",
					StatisticValue = num
				}
			});
		}
	}
}
