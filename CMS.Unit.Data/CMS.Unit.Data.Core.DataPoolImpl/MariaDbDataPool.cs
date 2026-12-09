using System.Data.Common;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class MariaDbDataPool : SQLDataPool<MariaDbDataPoolConfig, MariaDbMetadataInfo, MariaDbMetadataFieldInfo>
{
	public MariaDbDataPool(MariaDbDataPoolConfig config, ILogger<SQLDataPool<MariaDbDataPoolConfig, MariaDbMetadataInfo, MariaDbMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, logger, pubSubClient, filingTableRepository, mediator)
	{
	}

	protected override DbConnection GetDbConnection()
	{
		return new MySqlConnection(Config.MetadataInfo.ConnectionString);
	}

	protected override Compiler GetCompiler()
	{
		return new MySqlCompiler();
	}
}
