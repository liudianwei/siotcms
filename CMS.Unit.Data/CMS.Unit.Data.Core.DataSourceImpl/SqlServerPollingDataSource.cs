using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class SqlServerPollingDataSource : SQLPollingDataSource<SqlServerPollingDataSourceConfig, SqlServerMetadataInfo>
{
	public SqlServerPollingDataSource(SqlServerPollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
