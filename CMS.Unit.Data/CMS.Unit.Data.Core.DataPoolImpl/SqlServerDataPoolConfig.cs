using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class SqlServerDataPoolConfig : SQLDataPoolConfig<SqlServerMetadataInfo>
{
	public override string Type => "SqlServer";

	public override Type HandlerType => typeof(SqlServerDataPool);

	public SqlServerDataPoolConfig(string id, SqlServerMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
