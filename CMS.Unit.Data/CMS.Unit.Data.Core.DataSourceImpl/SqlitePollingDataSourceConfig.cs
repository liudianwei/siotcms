using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class SqlitePollingDataSourceConfig : SQLPollingDataSourceConfig<SqliteMetadataInfo>
{
	public override Type HandlerType => typeof(SqlitePollingDataSource);

	public SqlitePollingDataSourceConfig(string id, SqliteMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
