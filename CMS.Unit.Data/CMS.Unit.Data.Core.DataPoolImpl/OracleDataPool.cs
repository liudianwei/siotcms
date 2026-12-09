using System.Data.Common;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class OracleDataPool : SQLDataPool<OracleDataPoolConfig, OracleMetadataInfo, OracleMetadataFieldInfo>
{
	public OracleDataPool(OracleDataPoolConfig config, ILogger<SQLDataPool<OracleDataPoolConfig, OracleMetadataInfo, OracleMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, logger, pubSubClient, filingTableRepository, mediator)
	{
	}

	protected override DbConnection GetDbConnection()
	{
		return new OracleConnection(Config.MetadataInfo.ConnectionString);
	}

	protected override Compiler GetCompiler()
	{
		return new OracleCompiler();
	}
}
