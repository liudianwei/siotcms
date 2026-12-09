using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using CMS.Explorer.Plugin.Project.Models;
using CMS.Project.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Project.Controllers.V1;

/// <summary>
/// 环境控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/enviromment")]
[ApiVersion("1.0")]
public class EnvirommentController : ControllerBase
{
	private readonly IEnvirommentService envirommentService;

	public EnvirommentController(IEnvirommentService envirommentService)
	{
		this.envirommentService = envirommentService;
	}

	/// <summary>
	/// 获取环境信息
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public IActionResult Get()
	{
		return Ok(envirommentService.GetEnvirommentInfos());
	}

	/// <summary>
	/// 保存环境信息
	/// </summary>
	/// <param name="infos"></param>
	/// <returns></returns>
	[HttpPost]
	public IActionResult Set(List<EnvirommentInfo> infos)
	{
		foreach (EnvirommentInfo info in infos)
		{
			string ipAddress = info.IpAddress;
			if (string.IsNullOrEmpty(ipAddress) || ipAddress.Count((char x) => x == '.') != 3 || !IPAddress.TryParse(ipAddress, out IPAddress _))
			{
				return BadRequest("Ip地址不合法");
			}
		}
		envirommentService.SaveEnvirommentInfos(infos);
		return Ok();
	}

	/// <summary>
	/// 下发
	/// </summary>
	/// <param name="info"></param>
	/// <returns></returns>
	[HttpPost("distribute")]
	public async Task<IActionResult> Distribute(DistributeInfo info)
	{
		return Ok(await envirommentService.DistributeAsync(info));
	}

	/// <summary>
	/// 解决冲突
	/// </summary>
	/// <param name="msg"></param>
	/// <returns></returns>
	[HttpPost("resolveconflict")]
	public async Task<IActionResult> ResolveConflict([FromQuery] int envirommentId, [FromBody] Dictionary<string, int> msg, [FromQuery] string? password = null)
	{
		return Ok(await envirommentService.ResolveConflictAsync(envirommentId, msg, password));
	}

	/// <summary>
	/// 测试连接
	/// </summary>
	/// <returns></returns>
	[HttpGet("test")]
	public async Task<IActionResult> Test(int envirommentId)
	{
		await envirommentService.TestAsync(envirommentId);
		return Ok();
	}
}
