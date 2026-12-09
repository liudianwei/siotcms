using System;
using System.Collections.Generic;
using System.Linq;
using Autofac;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;

namespace CMS.Framework.DataPipline;

public class DataPipeline : IRunningControl
{
	private readonly List<IDataPipelineParts> _dataPipelineParts;

	private readonly ILifetimeScope _currentScope;

	public IReadOnlyCollection<IDataPipelineParts> DataPipelineParts => _dataPipelineParts.AsReadOnly();

	public DataPipeline(List<IDataPipelineParts> dataPipelineParts, ILifetimeScope currentScope)
	{
		_dataPipelineParts = dataPipelineParts ?? throw new ArgumentNullException("dataPipelineParts");
		_currentScope = currentScope ?? throw new ArgumentNullException("currentScope");
	}

	public void Start()
	{
		_dataPipelineParts.ForEach((IDataPipelineParts p) =>
		{
			if (p is IRunningControl runningControl)
			{
				runningControl.Start();
			}
		});
	}

	public void Stop()
	{
		_dataPipelineParts.ForEach((IDataPipelineParts p) =>
		{
			if (p is IRunningControl runningControl)
			{
				runningControl.Stop();
			}
		});
		_currentScope.Dispose();
	}

	public List<PipelineDebugInfo> CurrentDebugInfo()
	{
		return _dataPipelineParts.Select((IDataPipelineParts p) =>
		{
			IQueueCacheable queueCacheable = p as IQueueCacheable;
			IDataPipelineParts<IDataPipelinePartsConfig> dataPipelineParts = null;
			if (p is IDataPipelineParts<IDataPipelinePartsConfig>)
			{
				dataPipelineParts = p as IDataPipelineParts<IDataPipelinePartsConfig>;
			}
			else if (p is IPipelinePartsDecorator pipelinePartsDecorator)
			{
				dataPipelineParts = pipelinePartsDecorator.Inner;
			}
			return new PipelineDebugInfo
			{
				PartsID = p.ID,
				IsQueuecaCheable = (queueCacheable != null),
				QueueLength = (queueCacheable?.CurrentQueueLength ?? 0),
				Conifg = dataPipelineParts?.Config
			};
		}).ToList();
	}
}
