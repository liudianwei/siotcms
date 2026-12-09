using CMS.Environment;
using CMS.Framework.Diagnostics;
using Diagnostics.Traces.DuckDB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Core.Controllers;

/// <summary>
/// 信息
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class InfoController : ControllerBase
{
	internal static (bool, string?)? serviceResult;

	internal static bool isReady;

	[AllowAnonymous]
	[HttpGet("Ready")]
	public IActionResult IsReady()
	{
		return Ok(new
		{
			Status = isReady,
			ServiceResult = serviceResult?.Item1,
			serviceResultMessage = serviceResult?.Item2
		});
	}

	/// <summary>
	/// Api版本
	/// </summary>
	/// <returns></returns>
	[AllowAnonymous]
	[HttpGet("Version")]
	public IActionResult GetVersion()
	{
		return Ok("v1");
	}

	/// <summary>
	/// 错误报告
	/// </summary>
	/// <returns></returns>
	[AllowAnonymous]
	[HttpGet("ErrorReport")]
	public IActionResult GetErrorReport()
	{
		ThisIsErrorMethod();
		return Ok();
		static void ThisIsErrorMethod()
		{
			((object)null).ToString();
		}
	}

	[Authorize]
	[HttpGet("Authorize")]
	public IActionResult Authorize()
	{
		return Ok("成功");
	}

	[AllowAnonymous]
	[HttpGet("TraceFlush")]
	public IActionResult TraceFlush()
	{
		foreach (DuckDBTraceHandler<string> defaultTrace in GlobalDiagnostic.DefaultTraces)
		{
			defaultTrace.DatabaseSelector.Flush();
		}
		return Ok();
	}

	/// <summary>
	/// 获得应用模式
	/// </summary>
	/// <param name="appEnvironment"></param>
	/// <returns>1-开发版，2-运行版</returns>
	[AllowAnonymous]
	[HttpGet("AppMode")]
	public IActionResult GetAppMode([FromServices] AppEnvironment appEnvironment)
	{
		return Ok(appEnvironment.RunMode);
	}
}
