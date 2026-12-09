using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class MariaDbPollingDataSource : SQLPollingDataSource<MariaDbPollingDataSourceConfig, MariaDbMetadataInfo>
{
	public MariaDbPollingDataSource(MariaDbPollingDataSourceConfig config, PubSubClient pubSubClient)
		: base(config, pubSubClient)
	{
	}
}
