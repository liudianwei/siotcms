using System.Data.Common;
using CMS.Framework.DataPipline;
using CMS.Unit.Data.Core.Models.Metadata;
using CMS.Unit.DataConfig.Repository.Abstractions;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using SqlKata.Compilers;

namespace CMS.Unit.Data.Core.DataPoolImpl;

public class SqlServerDataPool : SQLDataPool<SqlServerDataPoolConfig, SqlServerMetadataInfo, SqlServerMetadataFieldInfo>
{
	public SqlServerDataPool(SqlServerDataPoolConfig config, ILogger<SQLDataPool<SqlServerDataPoolConfig, SqlServerMetadataInfo, SqlServerMetadataFieldInfo>> logger, PubSubClient pubSubClient, IFilingTableRepository filingTableRepository, IMediator mediator)
		: base(config, logger, pubSubClient, filingTableRepository, mediator)
	{
	}

	protected override DbConnection GetDbConnection()
	{
		return new SqlConnection(Config.MetadataInfo.ConnectionString);
	}

	protected override Compiler GetCompiler()
	{
		return new SqlServerCompiler();
	}
}
