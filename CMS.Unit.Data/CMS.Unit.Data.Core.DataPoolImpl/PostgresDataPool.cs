using System.Data.Common;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Repository.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;
using Npgsql;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class PostgresDataPool : SQLDataPool<PostgresDataPoolConfig, PostgresMetadataInfo, PostgresMetadataFieldInfo>
{
	public PostgresDataPool(PostgresDataPoolConfig config, ILogger<SQLDataPool<PostgresDataPoolConfig, PostgresMetadataInfo, PostgresMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, logger, pubSubClient, filingTableRepository, mediator)
	{
	}

	protected override DbConnection GetDbConnection()
	{
		return new NpgsqlConnection(Config.MetadataInfo.ConnectionString);
	}

	protected override Compiler GetCompiler()
	{
		return new PostgresCompiler();
	}
}
