using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Unit.Log.Models;
using MediatR;
using Quartz;

namespace CMS.Plugin.RuntimeVariable.Jobs;

internal class SetVariableLogSaveJob : IJob
{
	private readonly IMediator _mediator;

	private readonly VarLogCreator _varLogCreator;

	private readonly SetVariableLogStorage _setVariableLogStorage;

	public SetVariableLogSaveJob(IMediator mediator, VarLogCreator varLogCreator, SetVariableLogStorage setVariableLogStorage)
	{
		_mediator = mediator;
		_varLogCreator = varLogCreator;
		_setVariableLogStorage = setVariableLogStorage;
	}

	public async Task Execute(IJobExecutionContext context)
	{
		List<SetVariableLogPair> list = new List<SetVariableLogPair>();
		while (!_setVariableLogStorage.IsEmpty)
		{
			if (_setVariableLogStorage.TryDequeue(out SetVariableLogPair result))
			{
				list.Add(result);
			}
		}
		if (list.Count > 0)
		{
			await LogResult(list);
		}
	}

	private async Task LogResult(List<SetVariableLogPair> pairs)
	{
		int num = pairs.Sum((SetVariableLogPair x) => x.Result.Count);
		if (num == 0)
		{
			return;
		}
		List<DeviceLogAddDTO> list = new List<DeviceLogAddDTO>(num);
		foreach (SetVariableLogPair pair in pairs)
		{
			if (pair.Result.Count == 0)
			{
				continue;
			}
			foreach (SetVariableLogItem item in pair.Result)
			{
				IVarLogBox logBox = _varLogCreator.GetLogBox(item.Variable);
				if (logBox != null)
				{
					list.Add(logBox.CreateLog(pair.UserName, item.Value, item.PreValue, pair.TimeStamp, pair.Page, pair.Component, pair.Event));
				}
			}
		}
		if (list.Count > 0)
		{
			await _mediator.Send(new DeviceLogAddListRequest(list.ToArray()));
		}
	}
}
