using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.ConfigDb.Entities;
using CMS.Project.Abstractions;
using CMS.Project.Event;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMS.Project.Store.SQLite;

public class SQLiteProjectFile : IProjectFile
{
	public const string PasswordKey = "password";

	private readonly ILogger _logger;

	private readonly IMediator _mediator;

	public SQLiteProjectFile(ILogger<SQLiteProjectFile> logger, IMediator mediator)
	{
		_logger = logger;
		_mediator = mediator;
	}

	public async Task CreateAsync(string projectFilePath, ProjectInfo newInfo)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(projectFilePath);
			if (directoryName != null && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
			dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
			using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
			await context.Database.MigrateAsync();
			Dictionary<string, string> infos = newInfo.GetInfos();
			await context.ProjectInfos.AddRangeAsync(infos.Select((KeyValuePair<string, string> x) => new CMS.ConfigDb.Entities.ProjectInfo
			{
				Key = x.Key,
				Value = x.Value
			}));
			await context.SaveChangesAsync();
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Project file create error:");
		}
		await _mediator.Publish(new ProjectCreateEvent());
	}

	public async Task UpgradeAsync(string projectFilePath)
	{
		if (!File.Exists(projectFilePath))
		{
			return;
		}
		try
		{
			DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
			dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
			using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
			string[] newMigrations = (await context.Database.GetPendingMigrationsAsync()).ToArray();
			await context.Database.MigrateAsync();
			await context.MigrateConfigDataAsync(newMigrations);
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Project file upgrade error:");
		}
	}

	public async Task DeleteAsync(string projectFilePath)
	{
		if (File.Exists(projectFilePath))
		{
			File.Delete(projectFilePath);
			await _mediator.Publish(new ProjectDeleteEvent());
		}
	}

	public async Task<Project> GetProjectAsync(string projectFilePath)
	{
		return new Project(projectFilePath, await GetProjectInfoAsync(projectFilePath));
	}

	public async Task<ProjectInfo> GetProjectInfoAsync(string projectFilePath)
	{
		DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
		dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
		using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
		return ProjectInfo.NewInfo(await context.ProjectInfos.ToDictionaryAsync((CMS.ConfigDb.Entities.ProjectInfo x) => x.Key, (CMS.ConfigDb.Entities.ProjectInfo x) => x.Value));
	}

	public async Task UpdateProjectInfoAsync(string projectFilePath, ProjectInfo newInfo)
	{
		DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
		dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
		using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
		CMS.ConfigDb.Entities.ProjectInfo[] array = await context.ProjectInfos.ToArrayAsync();
		foreach (KeyValuePair<string, string> info in newInfo.GetInfos())
		{
			CMS.ConfigDb.Entities.ProjectInfo projectInfo = array.FirstOrDefault((CMS.ConfigDb.Entities.ProjectInfo x) => x.Key == info.Key);
			if (projectInfo != null)
			{
				projectInfo.Value = info.Value;
			}
		}
		context.ProjectInfos.UpdateRange(array);
		await context.SaveChangesAsync();
	}

	public Task<DateTime> GetUpdateTimeAsync(string projectFilePath)
	{
		return Task.FromResult(new FileInfo(projectFilePath).LastWriteTime);
	}

	public Task<DateTime> GetCreateTimeAsync(string projectFilePath)
	{
		return Task.FromResult(new FileInfo(projectFilePath).CreationTime);
	}

	public async Task GenerateNewProjectIDAsync(string projectFilePath)
	{
		ProjectInfo projectInfo = await GetProjectInfoAsync(projectFilePath);
		projectInfo.NewId();
		await UpdateProjectInfoAsync(projectFilePath, projectInfo);
	}

	public async Task<string?> GetPasswordAsync(string projectFilePath)
	{
		if (!File.Exists(projectFilePath))
		{
			return null;
		}
		DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
		dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
		using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
		return (await context.ProjectInfos.Where((CMS.ConfigDb.Entities.ProjectInfo x) => x.Key == "password").FirstOrDefaultAsync())?.Value;
	}

	public async Task<bool> CheckPasswordAsync(string projectFilePath, string? password)
	{
		string value = await GetPasswordAsync(projectFilePath);
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		string b = ProjectPasswordHelper.Decrypt(value);
		return string.Equals(password, b);
	}

	public async Task SetPasswordAsync(string projectFilePath, string? password)
	{
		if (!File.Exists(projectFilePath))
		{
			return;
		}
		DbContextOptionsBuilder<ConfigDbContext> dbContextOptionsBuilder = new DbContextOptionsBuilder<ConfigDbContext>();
		dbContextOptionsBuilder.UseSqlite("Data Source=" + projectFilePath + ";Pooling=False;");
		using ConfigDbContext context = new ConfigDbContext(dbContextOptionsBuilder.Options);
		if (string.IsNullOrEmpty(password))
		{
			CMS.ConfigDb.Entities.ProjectInfo projectInfo = await (from x in context.ProjectInfos.AsTracking()
				where x.Key == "password"
				select x).FirstOrDefaultAsync();
			if (projectInfo != null)
			{
				context.ProjectInfos.Remove(projectInfo);
				await context.SaveChangesAsync();
			}
			return;
		}
		password = ProjectPasswordHelper.Encrypt(password);
		CMS.ConfigDb.Entities.ProjectInfo projectInfo2 = await (from x in context.ProjectInfos.AsTracking()
			where x.Key == "password"
			select x).FirstOrDefaultAsync();
		if (projectInfo2 == null)
		{
			context.ProjectInfos.Add(new CMS.ConfigDb.Entities.ProjectInfo
			{
				Key = "password",
				Value = password
			});
		}
		else
		{
			projectInfo2.Value = password;
		}
		await context.SaveChangesAsync();
	}
}
