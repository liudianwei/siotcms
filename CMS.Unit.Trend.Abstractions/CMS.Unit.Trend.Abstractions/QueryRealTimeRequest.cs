using System;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;

namespace CMS.Unit.Trend.Abstractions;

public class QueryRealTimeRequest : QueryTrendDataBaseRequest
{
	public DateTime? From { get; set; }

	public DateTime? To { get; set; }

	public bool HistoryUseWindow { get; set; }

	public int WindowValue { get; set; } = 1;

	public WindowUnits? WindowUnit { get; set; } = WindowUnits.Second;

	public AggregationMode? WindowMethod { get; set; }
}
