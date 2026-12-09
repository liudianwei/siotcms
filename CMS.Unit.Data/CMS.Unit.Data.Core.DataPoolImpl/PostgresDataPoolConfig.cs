using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class PostgresDataPoolConfig : SQLDataPoolConfig<PostgresMetadataInfo>
{
	public override string Type => "Postgres";

	public override Type HandlerType => typeof(PostgresDataPool);

	public PostgresDataPoolConfig(string id, PostgresMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
