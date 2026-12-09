using System;
using System.Collections.Generic;
using CMS.Unit.Data.Core.DataProcessingUnitImpl;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class OracleDataPoolConfig : SQLDataPoolConfig<OracleMetadataInfo>
{
	public override string Type => "Oracle";

	public override Type HandlerType => typeof(OracleDataPool);

	public OracleDataPoolConfig(string id, OracleMetadataInfo metadataInfo, List<DataAggregationConfigItem>? dataAggregationConfigItems = null)
		: base(id, metadataInfo, dataAggregationConfigItems)
	{
	}
}
