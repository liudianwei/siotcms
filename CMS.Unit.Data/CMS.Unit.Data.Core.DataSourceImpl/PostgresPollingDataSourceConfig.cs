using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class PostgresPollingDataSourceConfig : SQLPollingDataSourceConfig<PostgresMetadataInfo>
{
	public override Type HandlerType => typeof(PostgresPollingDataSource);

	public PostgresPollingDataSourceConfig(string id, PostgresMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
