using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class MySQLPollingDataSourceConfig : SQLPollingDataSourceConfig<MySQLMetadataInfo>
{
	public override Type HandlerType => typeof(MySQLPollingDataSource);

	public MySQLPollingDataSourceConfig(string id, MySQLMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
