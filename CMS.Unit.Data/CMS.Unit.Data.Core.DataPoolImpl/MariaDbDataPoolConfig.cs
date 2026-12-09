using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class MariaDbDataPoolConfig : SQLDataPoolConfig<MariaDbMetadataInfo>
{
	public override string Type => "MariaDb";

	public override Type HandlerType => typeof(MariaDbDataPool);

	public MariaDbDataPoolConfig(string id, MariaDbMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
