using System.Collections.Generic;
using System.Timers;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;

namespace CMS.Framework.DataPipline.DataSourceImpl;

public class OnceDataSource : DataSourceBase<OnceDataSourceConfig>, IRunningControl
{
	private Timer? _timer;

	public OnceDataSource(OnceDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public new void Start()
	{
		base.Start();
		if (Config.Delay > 0)
		{
			StartTimer();
		}
		else
		{
			SendMessage();
		}
	}

	public new void Stop()
	{
		base.Stop();
	}

	private void SendMessage()
	{
		DataMessage dataMessage = new DataMessage(Config);
		dataMessage.AddProcessFlowInfo(this);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (Config.Parameters != null)
		{
			foreach (var (key, value) in Config.Parameters)
			{
				dictionary.Add(key, value);
			}
		}
		dataMessage.UpdateProcessFlowInfo(this, new ProcessFlowPayload
		{
			Data = dictionary
		});
		PublishDataMessage(dataMessage);
	}

	private void StartTimer()
	{
		_timer = new Timer(Config.Delay);
		_timer.Elapsed += TimerElapsed;
		_timer.AutoReset = false;
		_timer.Start();
	}

	private void StopTimer()
	{
		if (_timer != null)
		{
			_timer.Elapsed -= TimerElapsed;
			_timer.Stop();
			_timer.Dispose();
			_timer = null;
		}
	}

	private void TimerElapsed(object? sender, ElapsedEventArgs e)
	{
		SendMessage();
		StopTimer();
	}
}
