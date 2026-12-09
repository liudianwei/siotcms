using System;
using System.Collections.Concurrent;
using CMS.Unit.RuntimeValue.Abstractions;

namespace CMS.Plugin.DataMiningTry.Services;

public class DataMiningManager : ConcurrentDictionary<string, DataMiningSession>
{
	public IVariableDataCache DataCache { get; }

	public DataMiningManager(IVariableDataCache dataCache)
	{
		DataCache = dataCache;
	}

	public DataMiningSession CreateSession(DataMiningSessionConfig config)
	{
		string text = DateTime.Now.ToString("yyyyMMddHHmmssffff");
		DataMiningSession dataMiningSession = new DataMiningSession(text, DataCache, config);
		TryAdd(text, dataMiningSession);
		return dataMiningSession;
	}

	public MiningRecordModel? RemoveSession(string id, IDataMiningStore? store)
	{
		if (TryRemove(id, out DataMiningSession value))
		{
			value.Dispose();
			MiningRecordModel miningRecordModel = value.ToRecordModel();
			store?.Store(miningRecordModel);
			return miningRecordModel;
		}
		return null;
	}
}
