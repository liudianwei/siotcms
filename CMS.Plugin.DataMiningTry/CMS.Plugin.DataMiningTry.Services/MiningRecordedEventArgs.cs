using System;

namespace CMS.Plugin.DataMiningTry.Services;

public class MiningRecordedEventArgs : EventArgs
{
	public string SessionId { get; set; }

	public MiningRecord MiningRecord { get; }

	public MiningRecordedEventArgs(string sessionId, MiningRecord miningRecord)
	{
		SessionId = sessionId;
		MiningRecord = miningRecord;
	}
}
