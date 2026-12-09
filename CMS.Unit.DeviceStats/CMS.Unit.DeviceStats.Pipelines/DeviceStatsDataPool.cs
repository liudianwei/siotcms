using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.DeviceStats.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace CMS.Unit.DeviceStats.Pipelines;

public class DeviceStatsDataPool : DataPoolBase<DeviceStatsDataPoolConfig>
{
	private readonly IDeviceStatsProcessor _deviceStatsProcessor;

	public DeviceStatsDataPool(DeviceStatsDataPoolConfig config, IDeviceStatsProcessor deviceStatsProcessor, ILogger<DeviceStatsDataPool> logger)
		: base(config, (ILogger<DataPoolBase<DeviceStatsDataPoolConfig>>)logger)
	{
		_deviceStatsProcessor = deviceStatsProcessor;
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	protected override void Process(List<DataMessage> messages)
	{
		if (Config.ID == "ByMinute")
		{
			_deviceStatsProcessor.ProcessByMinuteAsync().Wait();
		}
		else if (Config.ID == "ByShift")
		{
			_deviceStatsProcessor.ProcessByShiftAsync().Wait();
		}
		else if (Config.ID == "ByClear")
		{
			_deviceStatsProcessor.ProcessByClearAsync().Wait();
		}
		else if (Config.ID == "ByRange")
		{
			messages.ForEach(ProcessByRange);
		}
		else
		{
			messages.ForEach(ProcessByRunningState);
		}
	}

	private void ProcessByRunningState(DataMessage message)
	{
		_deviceStatsProcessor.ProcessByRunningStateAsync(Guid.Parse(Config.ID));
	}

	private void ProcessByRange(DataMessage message)
	{
		string rangeFlag = message.ProcessFlowInfos[2].Payload.Data["ByRange"].ToString();
		_deviceStatsProcessor.ProcessByRangeAsync(rangeFlag);
	}
}
