using System;
using CMS.Unit.Data.Core.Models.Metadata;

namespace CMS.Unit.Data.Core.DataSourceImpl;

public class OraclePollingDataSourceConfig : SQLPollingDataSourceConfig<OracleMetadataInfo>
{
	public override Type HandlerType => typeof(OraclePollingDataSource);

	public OraclePollingDataSourceConfig(string id, OracleMetadataInfo metadataInfo, int invokeInterval)
		: base(id, metadataInfo, invokeInterval)
	{
	}
}
