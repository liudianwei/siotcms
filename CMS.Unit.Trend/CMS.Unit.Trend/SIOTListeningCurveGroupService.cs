using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Autofac;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.Trend.Abstractions;
using CMS.Unit.Trend.Models;
using CMS.Unit.Trend.Repository.Abstractions;

namespace CMS.Unit.Trend;

public class SIOTListeningCurveGroupService : ISIOTListeningCurveGroupService
{
	private readonly IVariableDataCache _dataCache;

	private readonly ILifetimeScope _scope;

	private SemaphoreSlim _lock = new SemaphoreSlim(1);

	private string? prevousRenderValue;

	private string? prevousClearValue;

	private CurveGroup? CurveGroup { get; set; }

	public int? CurveGroupId => CurveGroup?.Id;

	public SIOTListeningCurveGroupService(ILifetimeScope scope, IVariableDataCache dataCache)
	{
		_scope = scope ?? throw new ArgumentNullException("scope");
		_dataCache = dataCache ?? throw new ArgumentNullException("dataCache");
	}

	public async Task<bool> AddListenAsync(CurveGroup curveGroup)
	{
		CurveGroup = curveGroup;
		if (CurveGroup != null && CurveGroup.RealTimeConfigEnabled && CurveGroup.RealTimeSignalEnabled)
		{
			List<TagValueChanged> list = new List<TagValueChanged>();
			if (!string.IsNullOrWhiteSpace(CurveGroup.RealTimeClearSignal))
			{
				list.Add(new TagValueChanged(CurveGroup.RealTimeClearSignal, null, _dataCache.GetEntity(CurveGroup.RealTimeClearSignal)));
			}
			if (!string.IsNullOrWhiteSpace(CurveGroup.RealTimeRenderSignal))
			{
				list.Add(new TagValueChanged(CurveGroup.RealTimeRenderSignal, null, _dataCache.GetEntity(CurveGroup.RealTimeRenderSignal)));
			}
			if (list.Any())
			{
				_dataCache.TagChanged += OnTagValueChanged;
				OnTagValueChanged(null, new TagChangedEventArgs(list, null, DateTime.Now));
			}
			return await Task.FromResult(result: true);
		}
		return await Task.FromResult(result: false);
	}

	public async Task<bool> CancelListenAsync()
	{
		_dataCache.TagChanged -= OnTagValueChanged;
		return await Task.FromResult(result: true);
	}

	private async void OnTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		bool flag = false;
		DateTime? triggerTime = null;
		TagValueChanged tagValueChanged = e.Changeds.FirstOrDefault((TagValueChanged tagValueChanged3) => tagValueChanged3.Name == CurveGroup.RealTimeClearSignal);
		if (tagValueChanged != null)
		{
			string currentValue = tagValueChanged.New?.Value?.ToString();
			if (IsMatchRule(CurveGroup.RealTimeClearSignalRule, prevousClearValue, currentValue))
			{
				triggerTime = null;
				flag = true;
			}
			prevousClearValue = currentValue;
		}
		TagValueChanged tagValueChanged2 = e.Changeds.FirstOrDefault((TagValueChanged tagValueChanged3) => tagValueChanged3.Name == CurveGroup?.RealTimeRenderSignal);
		if (tagValueChanged2 != null)
		{
			string currentValue2 = tagValueChanged2.New?.Value?.ToString();
			if (IsMatchRule(CurveGroup.RealTimeRenderSignalRule, prevousRenderValue, currentValue2))
			{
				triggerTime = DateTime.Now;
				flag = true;
			}
			prevousRenderValue = currentValue2;
		}
		if (!flag)
		{
			return;
		}
		await _lock.WaitAsync();
		try
		{
			ICurveGroupTriggerRepository respository = _scope.BeginLifetimeScope().Resolve<ICurveGroupTriggerRepository>();
			CurveGroupTrigger curveGroupTrigger = await respository.GetByCurveGroupIdAsyc(CurveGroupId.Value);
			if (curveGroupTrigger != null)
			{
				curveGroupTrigger.RealTimeRenderSignalLastTriggerTime = triggerTime;
				respository.Update(curveGroupTrigger);
			}
			else
			{
				respository.Add(new CurveGroupTrigger
				{
					CurveGroupId = CurveGroupId.Value,
					RealTimeRenderSignalLastTriggerTime = triggerTime
				});
			}
		}
		finally
		{
			_lock.Release();
		}
	}

	private bool IsMatchRule(ESignalRule? rule, string? prevousValue, string? currentValue)
	{
		return rule switch
		{
			ESignalRule.BeTrue => currentValue.IsTrue(), 
			ESignalRule.BeFalse => currentValue.IsFalse(), 
			ESignalRule.TrueFalseChanged => (prevousValue.IsFalse() && currentValue.IsTrue()) || (prevousValue.IsTrue() && currentValue.IsFalse()), 
			ESignalRule.ValueChanged => prevousValue != currentValue, 
			_ => false, 
		};
	}
}
