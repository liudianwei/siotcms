using System.Data.Common;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Repository.Abstractions;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class SqliteDataPool : SQLDataPool<SqliteDataPoolConfig, SqliteMetadataInfo, SqliteMetadataFieldInfo>
{
	public SqliteDataPool(SqliteDataPoolConfig config, ILogger<SQLDataPool<SqliteDataPoolConfig, SqliteMetadataInfo, SqliteMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, logger, pubSubClient, filingTableRepository, mediator)
	{
	}

	protected override DbConnection GetDbConnection()
	{
		return new SqliteConnection(Config.MetadataInfo.ConnectionString);
	}

	protected override Compiler GetCompiler()
	{
		return new SqliteCompiler();
	}
}
