using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class SIOTListeningLiteDataSource : DynamicExpressoDataSource<SIOTListeningLiteDataSourceConfig>, IRunningControl
{
	private readonly IVariableDataCache _dataCache;

	private readonly ILogger _logger;

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public SIOTListeningLiteDataSource(SIOTListeningLiteDataSourceConfig config, PubSubClient pubSubClient, IVariableDataCache dataCache, ILogger<SIOTListeningLiteDataSource> logger)
		: base(config, pubSubClient, (ILogger<DynamicExpressoDataSource<SIOTListeningLiteDataSourceConfig>>)logger)
	{
		_dataCache = dataCache;
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	private void AddListen()
	{
		if (Config.Variables.Length != 0)
		{
			_dataCache.TagChanged += OnTagValueChanged;
			OnTagValueChanged(this, new TagChangedEventArgs(new TagValueChanged[1]
			{
				new TagValueChanged(Config.Variables.First(), null, null)
			}, null, DateTime.Now));
		}
	}

	private void CancelListen()
	{
		if (Config.Variables.Length != 0)
		{
			_dataCache.TagChanged -= OnTagValueChanged;
		}
	}

	private void OnTagValueChanged(object? sender, TagChangedEventArgs e)
	{
		try
		{
			foreach (TagValueChanged changed in e.Changeds)
			{
				if (Enumerable.Contains(Config.Variables, changed.Name))
				{
					DataMessage dataMessage = GetDataMessage(changed);
					if (_logger.IsEnabled(LogLevel.Trace))
					{
						_logger.LogTrace("【" + ID + "】Invoked," + dataMessage.ToJsonString());
					}
					PublishDataMessage(dataMessage);
				}
			}
		}
		catch (Exception exception)
		{
			_logger.LogWarning(exception, "OnTagValueChanged throw error");
		}
	}

	private DataMessage GetDataMessage(TagValueChanged? raw)
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
		{
			Data = { 
			{
				SIOTListeningDataSource.ChangedTagName,
				(object)raw?.Name
			} }
		});
		return dataMessage;
	}

	public new void Start()
	{
		AddListen();
	}

	public new void Stop()
	{
		CancelListen();
	}
}
