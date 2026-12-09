using System;
using System.Collections.Generic;
using System.Text.Json;
using CMS.Framework.Repository;
using CMS.Project.Abstractions;
using CMS.Unit.View.Models.Entities;
using CMS.Unit.View.Repository.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions;
using CMS.Units.UserBehaviorAnalysis.Abstractions.Server;

namespace CMS.Units.UserBehaviorAnalysis.StatisticWork;

internal class CustomPageSumStatisticWork : UserBehaviorAnalysisStatisticWorkBase
{
	private readonly Lazy<IViewNodeRepository> _nodeRepository;

	private readonly Lazy<IViewInfoRepository> _infoRepository;

	public CustomPageSumStatisticWork(Lazy<IViewNodeRepository> nodeRepository, Lazy<IViewInfoRepository> infoRepository, IUserBehaviorAnalysisRecorder recorder, IProjectRunner projectRunner)
		: base(recorder, projectRunner)
	{
		_nodeRepository = nodeRepository ?? throw new ArgumentNullException("nodeRepository");
		_infoRepository = infoRepository ?? throw new ArgumentNullException("infoRepository");
	}

	public override void Run()
	{
		if (_projectRunner.CurrentState != ProjectState.Started)
		{
			return;
		}
		IEnumerable<ViewNode> enumerable = _nodeRepository.Value.Search((ViewNode x) => (int)x.Type != 0);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		foreach (ViewNode item in enumerable)
		{
			num++;
			ViewInfo viewInfo = _infoRepository.Value.Find(item.Id);
			if (viewInfo != null && !string.IsNullOrWhiteSpace(viewInfo.Statistics))
			{
				ViewItemStatistics viewItemStatistics = JsonSerializer.Deserialize<ViewItemStatistics>(viewInfo.Statistics);
				if (viewItemStatistics != null)
				{
					num3 = viewItemStatistics.ProjectEventCount;
					num2 += viewItemStatistics.PageEventCount;
					num4 += viewItemStatistics.StandardComponentCount;
					num5 += viewItemStatistics.RunningComponentCount;
					num6 += viewItemStatistics.ChartComponentCount;
					num7 += viewItemStatistics.ControlComponentCount;
					num8 += viewItemStatistics.ImageComponentCount;
				}
			}
		}
		num2 += num3;
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("CustomPageSum", num));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("EventElementSum", num2));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("StandardElementSum", num4));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("RunningElementSum", num5));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("TableElementSum", num6));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("ControlElementSum", num7));
		_recorder.WriteLog(GetUserBehaviorAnalysisLog("ImageElementSum", num8));
	}

	private UserBehaviorAnalysisLog GetUserBehaviorAnalysisLog(string type, double value)
	{
		return new UserBehaviorAnalysisLog
		{
			Statistic = new Statistic
			{
				StatisticType = type,
				StatisticValue = value
			}
		};
	}
}
