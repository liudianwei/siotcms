using System;
using System.Collections.Generic;
using System.Linq;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Plugin.DataMiningTry.Services;

public class DataMiningSession : IDisposable
{
	public string Id { get; }

	public IVariableDataCache DataCache { get; }

	public DataMiningSessionConfig Config { get; }

	public Dictionary<string, MiningRecorder> RecorderMap { get; }

	public DateTime CreateTime { get; }

	public DateTime EndTime { get; set; }

	public event EventHandler<MiningRecordedEventArgs> MiningRecorded;

	public static event EventHandler<MiningRecordedEventArgs>? GlobalMiningRecorded;

	internal DataMiningSession(string id, IVariableDataCache dataCache, DataMiningSessionConfig config)
	{
		Id = id;
		DataCache = dataCache;
		Config = config;
		DataCache.TagChanged += VariableMap_DataChanged;
		RecorderMap = new Dictionary<string, MiningRecorder>();
		for (int i = 0; i < config.ListenVariables.Length; i++)
		{
			string text = config.ListenVariables[i];
			if (!RecorderMap.ContainsKey(text))
			{
				RecorderMap.Add(text, new MiningRecorder
				{
					Records = new List<MiningRecord>(),
					Variable = text
				});
			}
		}
		CreateTime = DateTime.Now;
		MiningRecorded += OnDataMiningSessionMiningRecorded;
	}

	private void OnDataMiningSessionMiningRecorded(object? sender, MiningRecordedEventArgs e)
	{
		GlobalMiningRecorded?.Invoke(sender, e);
	}

	private void VariableMap_DataChanged(object? sender, TagChangedEventArgs e)
	{
		foreach (TagValueChanged changed in e.Changeds)
		{
			if (RecorderMap.TryGetValue(changed.Name, out MiningRecorder value))
			{
				MiningRecord miningRecord = new MiningRecord(DateTime.Now, changed);
				value.Records.Add(miningRecord);
				MiningRecorded?.Invoke(this, new MiningRecordedEventArgs(Id, miningRecord));
			}
		}
	}

	public void Dispose()
	{
		DataCache.TagChanged -= VariableMap_DataChanged;
		MiningRecorded -= OnDataMiningSessionMiningRecorded;
		EndTime = DateTime.Now;
	}

	public MiningRecordModel ToRecordModel()
	{
		return new MiningRecordModel
		{
			Id = Id,
			Recorders = RecorderMap.Values.ToList(),
			Variables = Config.ListenVariables,
			CreateTime = CreateTime,
			EndTime = EndTime
		};
	}
}
