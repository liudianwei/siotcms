using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using CMS.Unit.VariableTimingData;
using InfluxDB.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Data.Stressing;

public class InfluxDataPackage : DataPackage
{
	public const string InfluxFolder = "influx";

	public string Package { get; set; }

	public IServiceScopeFactory ServiceScopeFactory { get; }

	public override DataTypes Type { get; }

	public string ProjectId { get; }

	public InfluxDataPackage(string id, string name, PathInfo pathInfo, DataTypes type, IServiceScopeFactory serviceScopeFactory, string projectId)
		: base(id, name, pathInfo)
	{
		Type = type;
		ServiceScopeFactory = serviceScopeFactory;
		ProjectId = projectId;
	}

	private InfluxDbBackupRestore GetOperator(IServiceProvider provider)
	{
		string text = provider.GetRequiredService<IConfiguration>()["InfluxDB:ConnectionString"];
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(new Uri(text).Query);
		string text2 = nameValueCollection.Get("token");
		string absoluteUri = new Uri(text).AbsoluteUri;
		HttpClient httpClient = new HttpClient();
		httpClient.BaseAddress = new Uri(absoluteUri);
		httpClient.Timeout = Timeout.InfiniteTimeSpan;
		httpClient.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse("Token " + text2);
		return new InfluxDbBackupRestore(httpClient, nameValueCollection.Get("org"), new InfluxDBClient(text));
	}

	private string GetPath()
	{
		string text = Path.Combine(PathInfo.RootPath, "influx");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public override async Task BackupAsync(IServiceProvider provider)
	{
		using IServiceScope scope = ServiceScopeFactory.CreateScope();
		using InfluxDbBackupRestore res = GetOperator(scope.ServiceProvider);
		using InfluxDbBackupRestore.BackupResult result = await res.BackupAsync();
		await result.SaveToFolderAsync(GetPath(), ProjectId);
	}

	public override async Task ClearAsync(IServiceProvider provider)
	{
		ILogger<InfluxDataPackage> logger = provider.GetRequiredService<ILogger<InfluxDataPackage>>();
		VariableTimingDataServiceBox box = provider.GetRequiredService<VariableTimingDataServiceBox>();
		box.Close();
		using (IServiceScope scope = ServiceScopeFactory.CreateScope())
		{
			using InfluxDbBackupRestore res = GetOperator(scope.ServiceProvider);
			await res.DeleteAsync(ProjectId);
		}
		box.Init(ProjectId, provider);
		logger.LogInformation("InfluxDB data cleared for project {projectId}", ProjectId);
	}

	public override async Task<RestoreResultItem> RestoreAsync(IServiceProvider provider)
	{
		if (!Directory.Exists(Path.Combine(PathInfo.RootPath, "influx")))
		{
			return new RestoreResultItem();
		}
		using IServiceScope scope = ServiceScopeFactory.CreateScope();
		using InfluxDbBackupRestore res = GetOperator(scope.ServiceProvider);
		ILogger<InfluxDataPackage> logger = scope.ServiceProvider.GetRequiredService<ILogger<InfluxDataPackage>>();
		string newBk = ProjectId + Guid.NewGuid().ToString("N").Substring(0, 4);
		try
		{
			InfluxDbBackupRestore.Bucket bucket = await res.GetBucketAsync(ProjectId);
			if (bucket == null)
			{
				logger.LogInformation("Not found bucket");
				await res.RestoreAsync(GetPath(), ProjectId);
			}
			else
			{
				logger.LogInformation("Found bucket {id}", bucket.Id);
				await res.RestoreAsync(GetPath(), newBk);
				await res.DeleteAsync(ProjectId);
				await res.RenameAsync(newBk, ProjectId);
			}
			return new RestoreResultItem
			{
				Id = Id,
				Operators = new List<IRestoreResult>
				{
					new RestoreOneOperator
					{
						Succeed = true,
						OperatorName = "Restore influxdb"
					}
				}
			};
		}
		catch (Exception exception)
		{
			logger.LogError(exception, "Fail to restore influxdb");
			try
			{
				await res.DeleteAsync(newBk);
			}
			catch (Exception exception2)
			{
				logger.LogError(exception2, "Fail to delete bucket {bucket}", newBk);
			}
			return new RestoreResultItem
			{
				Id = Id,
				Operators = new List<IRestoreResult>
				{
					new RestoreOneOperator
					{
						Succeed = false,
						OperatorName = "Restore influxdb"
					}
				}
			};
		}
	}
}
