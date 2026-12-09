using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class MariaDbPollingDataSourceConfig : SQLPollingDataSourceConfig<MariaDbMetadataInfo>
{
	public override Type HandlerType => typeof(MariaDbPollingDataSource);

	public MariaDbPollingDataSourceConfig(string id, MariaDbMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
