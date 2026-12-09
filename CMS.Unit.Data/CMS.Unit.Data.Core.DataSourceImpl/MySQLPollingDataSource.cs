using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class MySQLPollingDataSource : SQLPollingDataSource<MySQLPollingDataSourceConfig, MySQLMetadataInfo>, IRunningControl
{
	public MySQLPollingDataSource(MySQLPollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
