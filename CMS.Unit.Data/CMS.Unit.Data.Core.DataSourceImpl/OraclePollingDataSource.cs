using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class OraclePollingDataSource : SQLPollingDataSource<OraclePollingDataSourceConfig, OracleMetadataInfo>, IRunningControl
{
	public OraclePollingDataSource(OraclePollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
