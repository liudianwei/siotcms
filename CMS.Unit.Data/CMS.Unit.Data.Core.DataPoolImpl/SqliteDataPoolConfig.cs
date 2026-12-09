using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class SqliteDataPoolConfig : SQLDataPoolConfig<SqliteMetadataInfo>
{
	public override string Type => "Sqlite";

	public override Type HandlerType => typeof(SqliteDataPool);

	public SqliteDataPoolConfig(string id, SqliteMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
