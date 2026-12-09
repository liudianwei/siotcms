using System;
using System.Collections.Generic;
using System.Data.Common;
using CMS.DataPersistence.Data;
using CMS.Project.Abstractions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Consts.Apis;
using Microsoft.Extensions.Logging;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace CMS.Unit.Connection.Repository.Apis;

public class ApiInvokedLogRepository : IApiInvokedLogRepository
{
	protected QueryFactory _queryFactory;

	private readonly IDataRuntimeConfig _dataRuntimeConfig;

	private readonly IProjectAccessor _projectAccessor;

	public ApiInvokedLogRepository(ILogger<ApiInvokedLogRepository> logger, IDataRuntimeConfig dataRuntimeConfig, IProjectAccessor projectAccessor)
	{
		_dataRuntimeConfig = dataRuntimeConfig ?? throw new ArgumentNullException("dataRuntimeConfig");
		_projectAccessor = projectAccessor ?? throw new ArgumentNullException("projectAccessor");
		InitQueryFactory();
	}

	public void Insert(List<string> cols, List<object[]> data)
	{
		_queryFactory.Query(InterconnectionConst.InterconnectionAPICallLogTableID.ToString()).Insert(cols, data);
	}

	private void InitQueryFactory()
	{
		string dbName = _projectAccessor.GetProjectAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult()
			.Info.Id.ToLower() + "_data";
		Compiler compiler = _dataRuntimeConfig.GetCurrentProvider().Get<Compiler, int>(0);
		DbConnection dbConnection = _dataRuntimeConfig.GetDbConnection(dbName);
		_queryFactory = new QueryFactory(dbConnection, compiler);
	}
}
