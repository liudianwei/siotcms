using System;
using System.Data.Common;
using CMS.DataPersistence.Data;
using CMS.DataPersistence.SQLConfig.Models;
using CMS.Project.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CMS.Extensions.Data;

public class RuntimeDataSource
{
	private readonly IDataSourceProvider _provider;

	private readonly IProjectAccessor _projectAccessor;

	public RuntimeDataSource(IDataSourceProvider provider, IProjectAccessor projectAccessor)
	{
		_projectAccessor = projectAccessor;
		_provider = provider;
	}

	public void ConfigureDbContextOptionsBuilder(DbContextOptionsBuilder builder)
	{
		_provider.Config(ref builder, new ConfigDbContextModel
		{
			ConnectionString = GetDbConnectionString()
		});
	}

	public DbConnection GetDbConnection()
	{
		return _provider.Get<DbConnection, string>(GetDbConnectionString());
	}

	public string? GetDbConnectionString()
	{
		string databaseName = GetDatabaseName();
		return _provider.CreateConnectionString(databaseName);
	}

	private string GetDatabaseName()
	{
		return (_projectAccessor.GetProjectAsync().GetAwaiter().GetResult() ?? throw new Exception("Project not found")).Info.Id + "_runtime";
	}
}
