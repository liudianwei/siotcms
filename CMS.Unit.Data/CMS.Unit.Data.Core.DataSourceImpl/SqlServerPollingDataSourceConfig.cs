using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class SqlServerPollingDataSourceConfig : SQLPollingDataSourceConfig<SqlServerMetadataInfo>
{
	public override Type HandlerType => typeof(SqlServerPollingDataSource);

	public SqlServerPollingDataSourceConfig(string id, SqlServerMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
