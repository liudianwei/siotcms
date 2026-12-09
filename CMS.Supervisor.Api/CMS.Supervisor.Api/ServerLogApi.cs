using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ao.Lang;
using Ao.Lang.Runtime;
using CMS.Supervisor.Models;
using CMS.Supervisor.Services;
using CMS.Supervisor.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CMS.Supervisor.Api;

public static class ServerLogApi
{
	public static IEndpointRouteBuilder MapServerLogApi(this IEndpointRouteBuilder builder)
	{
		RouteGroupBuilder endpoints = builder.MapGroup("/serverlog").WithTags("ServerLog").RequireAuthorization();
		endpoints.MapGet("/options", new Func<IResult>(GetLogOptions));
		endpoints.MapGet("/size", new Func<DateTime, DateTime, CancellationToken, Task<IResult>>(GetLogSizes));
		endpoints.MapGet("/export", new Func<DateTime, DateTime, bool, bool, bool, bool, HttpContext, CancellationToken, Task<IResult>>(ExportLogs));
		return builder;
	}

	private static IResult GetLogOptions()
	{
		ILanguageRoot root = LanguageManager.Instance.Root;
		return Results.Ok(new object[4]
		{
			new
			{
				key = "softwareLog",
				name = root["Server:LogExport:SoftwareLog", Array.Empty<object>()],
				description = root["Server:LogExport:SoftwareLogDesc", Array.Empty<object>()],
				defaultChecked = true
			},
			new
			{
				key = "communicationLog",
				name = root["Server:LogExport:CommunicationLog", Array.Empty<object>()],
				description = root["Server:LogExport:CommunicationLogDesc", Array.Empty<object>()],
				defaultChecked = false
			},
			new
			{
				key = "osLog",
				name = root["Server:LogExport:OsLog", Array.Empty<object>()],
				description = root["Server:LogExport:OsLogDesc", Array.Empty<object>()],
				defaultChecked = false
			},
			new
			{
				key = "databaseLog",
				name = root["Server:LogExport:DatabaseLog", Array.Empty<object>()],
				description = root["Server:LogExport:DatabaseLogDesc", Array.Empty<object>()],
				defaultChecked = false
			}
		});
	}

	private static async Task<IResult> GetLogSizes(DateTime startDate, DateTime endDate, CancellationToken ct)
	{
		if (startDate > endDate || (endDate.Date - startDate.Date).Days > 6)
		{
			return Results.BadRequest(LanguageManager.Instance.Root["Server:LogExport:DateRangeTooLong", Array.Empty<object>()]);
		}
		IReadOnlyList<string> logPaths = LogExportService.GetSoftwareLogRootPaths();
		string commLogPath = LogExportService.GetCommunicationLogPath();
		LogExportService svc = CreateService();
		string sw = null;
		string comm = null;
		string os = null;
		string db = null;
		long swSize = 0L;
		long commSize = 0L;
		long osCount = 0L;
		long dbSize = 0L;
		string osFormat = LanguageManager.Instance.Root["Server:LogExport:OsLogEventCount", Array.Empty<object>()];
		Task task = Task.Run(() =>
		{
			try
			{
				swSize = LogExportService.GetSoftwareLogSize(logPaths, startDate, endDate);
				sw = FileUtilHelper.FormatBytes(swSize);
			}
			catch
			{
			}
		}, ct);
		Task task2 = Task.Run(() =>
		{
			try
			{
				commSize = LogExportService.GetCommunicationLogSize(commLogPath, startDate, endDate);
				comm = FileUtilHelper.FormatBytes(commSize);
			}
			catch
			{
			}
		}, ct);
		Task task3 = Task.Run(() =>
		{
			try
			{
				osCount = LogExportService.CountOsLogEvents(startDate, endDate);
				os = string.Format(osFormat, osCount);
			}
			catch
			{
			}
		}, ct);
		Task task4 = Task.Run(async () =>
		{
			try
			{
				dbSize = await svc.GetDatabaseLogSizeAsync(startDate, endDate);
				db = ((dbSize >= 0) ? FileUtilHelper.FormatBytes(dbSize) : null);
			}
			catch
			{
			}
		}, ct);
		await Task.WhenAll(task, task2, task3, task4);
		bool hasData = swSize > 0 || commSize > 0 || osCount > 0 || dbSize > 0;
		return Results.Ok(new
		{
			softwareLog = sw,
			communicationLog = comm,
			osLog = os,
			databaseLog = db,
			hasData = hasData
		});
	}

	private static async Task<IResult> ExportLogs(DateTime startDate, DateTime endDate, bool softwareLog, bool communicationLog, bool osLog, bool databaseLog, HttpContext ctx, CancellationToken ct)
	{
		ILanguageRoot root = LanguageManager.Instance.Root;
		if (startDate > endDate || (endDate.Date - startDate.Date).Days > 6)
		{
			return Results.BadRequest(root["Server:LogExport:DateRangeTooLong", Array.Empty<object>()]);
		}
		if (!softwareLog && !communicationLog && !osLog && !databaseLog)
		{
			return Results.BadRequest(root["Server:LogExport:SelectAtLeastOne", Array.Empty<object>()]);
		}
		LogExportOptions val = new LogExportOptions
		{
			SoftwareLog = softwareLog,
			CommunicationLog = communicationLog,
			OsLog = osLog,
			DatabaseLog = databaseLog
		};
		string text = ctx.Connection.RemoteIpAddress?.ToString();
		LogExportService val2 = CreateService();
		string text2 = $"cms_logs_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.zip";
		ctx.Response.ContentType = "application/zip";
		ctx.Response.Headers.Append("Content-Disposition", "attachment; filename=\"" + text2 + "\"");
		await val2.ExportToStreamAsync(startDate, endDate, val, ctx.Response.Body, text, ct);
		return Results.Empty;
	}

	private static LogExportService CreateService()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		IConfiguration requiredService = ApiService.ServiceProvider.GetRequiredService<IConfiguration>();
		ILoggerFactory requiredService2 = ApiService.ServiceProvider.GetRequiredService<ILoggerFactory>();
		ProjectService requiredService3 = ApiService.ServiceProvider.GetRequiredService<ProjectService>();
		IOptions<AppOptions> requiredService4 = ApiService.ServiceProvider.GetRequiredService<IOptions<AppOptions>>();
		return new LogExportService(ApiService.AppData, requiredService4, requiredService, requiredService2.CreateLogger<LogExportService>(), requiredService3, FrontendLogCollectorRegistry.Current);
	}
}
