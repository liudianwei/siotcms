using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class MySQLDataPoolConfig : SQLDataPoolConfig<MySQLMetadataInfo>
{
	public override string Type => "MySQL";

	public override Type HandlerType => typeof(MySQLDataPool);

	public MySQLDataPoolConfig(string id, MySQLMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
