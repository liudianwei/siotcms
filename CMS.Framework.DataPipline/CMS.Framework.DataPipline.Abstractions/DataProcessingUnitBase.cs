using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.Abstractions;

public abstract class DataProcessingUnitBase<T> : DataProcessingUnitBase, IDataPipelineParts<T>, IDataPipelineParts where T : IDataProcessingUnitConfig
{
	public override string ID => Config.ID;

	public new T Config { get; }

	protected DataProcessingUnitBase(T config, ILogger<DataProcessingUnitBase<T>> logger)
		: base(config, logger)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		Config = config;
	}
}
public abstract class DataProcessingUnitBase : IDataPipelineParts
{
	protected readonly ILogger<DataProcessingUnitBase> _logger;

	public abstract string ID { get; }

	public NodeType NodeType => NodeType.DataProcessingUnit;

	public IDataProcessingUnitConfig Config { get; }

	public abstract void Configure(List<IDataPipelineParts> parentPipeline);

	public void Handle(List<DataMessage> messages)
	{
		try
		{
			Process(messages);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			messages.ForEach((DataMessage p) =>
			{
				p.UpdateProcessFlowInfo(this, ex2);
			});
		}
		finally
		{
			if (messages.SelectMany((DataMessage p) => p.ProcessFlowInfos).Any((ProcessFlowInfo p) => p.IsError))
			{
				_logger.LogError("【" + ID + "】Invoked," + messages.ToJsonString());
			}
			else if (_logger.IsEnabled(LogLevel.Trace))
			{
				_logger.LogTrace("【" + ID + "】Invoked," + messages.ToJsonString());
			}
		}
	}

	protected abstract void Process(List<DataMessage> messages);

	public DataProcessingUnitBase(IDataProcessingUnitConfig config, ILogger<DataProcessingUnitBase> logger)
	{
		Config = config ?? throw new ArgumentNullException("config");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}
}
