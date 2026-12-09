using System.Threading.Tasks;
using CMS.Plugin.Scripts.Models;
using CMS.Unit.Scripts.Abstractions;
using CMS.Unit.Scripts.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Scripts.Controllers.V1;

/// <summary>
/// 画面首页控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/scripts/[controller]")]
[ApiVersion("1.0")]
public class HomeController : ControllerBase
{
	private readonly IScriptsNodeService _nodeService;

	private readonly IScriptsInfoService _infoService;

	public HomeController(IScriptsNodeService nodeService, IScriptsInfoService infoService)
	{
		_nodeService = nodeService;
		_infoService = infoService;
	}

	/// <summary>
	/// 获取首页Id
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public async Task<IActionResult> GetHome()
	{
		ScriptsNode scriptsNode = await _nodeService.GetHomeAsync();
		if (scriptsNode == null)
		{
			return Ok();
		}
		return Ok(scriptsNode.Id);
	}

	/// <summary>
	/// 获取首页
	/// </summary>
	/// <returns></returns>
	[HttpGet("content")]
	public async Task<IActionResult> GetHomeContent()
	{
		ScriptsNode scriptsNode = await _nodeService.GetHomeAsync();
		if (scriptsNode == null)
		{
			return NotFound(new
			{
				code = 404,
				msg = "首页不存在"
			});
		}
		return Ok(await _infoService.FindViewAsync(scriptsNode.Id));
	}

	/// <summary>
	/// 设置首页Id
	/// </summary>
	/// <returns></returns>
	[HttpPut]
	public async Task<IActionResult> SetHome(ScriptsHomeDTO viewHome)
	{
		if (viewHome == null)
		{
			return BadRequest();
		}
		return Ok((await _nodeService.SetHomeAsync(viewHome.HomeNodeId))?.Id);
	}
}
