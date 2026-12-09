namespace CMS.TimeSeries;

public interface ITimeSeriesOperatorCreator
{
	ITimeSeriesOperator Create(ITimeSeriesIdentity identity);
}
