using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Const;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.Abstractions;

public abstract class DataPoolBase<T> : DataPoolBase, IDataPipelineParts<T>, IDataPipelineParts where T : IDataPoolConfig
{
	public override string ID => Config.ID;

	public new T Config { get; }

	protected DataPoolBase(T config, ILogger<DataPoolBase<T>> logger)
		: base(config, logger)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		Config = config;
	}
}
public abstract class DataPoolBase : IDataPipelineParts
{
	private readonly ILogger<DataPoolBase> _logger;

	public abstract string ID { get; }

	public NodeType NodeType => NodeType.DataPool;

	public IDataPoolConfig Config { get; }

	public abstract void Configure(List<IDataPipelineParts> parentPipeline);

	public virtual void Handle(List<DataMessage> messages)
	{
		List<DataMessage> list = messages.ToList();
		try
		{
			Process(messages);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			list.ForEach((DataMessage p) =>
			{
				p.UpdateProcessFlowInfo(this, ex2);
			});
		}
		finally
		{
			if (list.SelectMany((DataMessage p) => p.ProcessFlowInfos).Any((ProcessFlowInfo p) => p.IsError))
			{
				_logger.LogError("【" + ID + "】Invoked," + list.ToJsonString());
			}
			else if (_logger.IsEnabled(LogLevel.Trace))
			{
				_logger.LogTrace("【" + ID + "】Invoked," + list.ToJsonString());
			}
		}
	}

	protected abstract void Process(List<DataMessage> messages);

	public DataPoolBase(IDataPoolConfig config, ILogger<DataPoolBase> logger)
	{
		Config = config ?? throw new ArgumentNullException("config");
		_logger = logger ?? throw new ArgumentNullException("logger");
	}
}
