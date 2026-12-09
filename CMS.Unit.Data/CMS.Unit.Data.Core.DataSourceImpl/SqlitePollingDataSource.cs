using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class SqlitePollingDataSource : SQLPollingDataSource<SqlitePollingDataSourceConfig, SqliteMetadataInfo>
{
	public SqlitePollingDataSource(SqlitePollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
