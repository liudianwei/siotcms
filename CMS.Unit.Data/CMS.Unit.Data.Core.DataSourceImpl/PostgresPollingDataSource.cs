using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class PostgresPollingDataSource : SQLPollingDataSource<PostgresPollingDataSourceConfig, PostgresMetadataInfo>
{
	public PostgresPollingDataSource(PostgresPollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
