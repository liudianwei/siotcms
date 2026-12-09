using System;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public static class SpecialDatasetName
{
	public const string RealTimeDataset = "realtime";

	public const string HistoryDataset = "history";

	public static bool IsRealTime(string input)
	{
		return string.Equals("realtime", input, StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsHistory(string input)
	{
		return string.Equals("history", input, StringComparison.OrdinalIgnoreCase);
	}
}
