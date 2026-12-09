using System.Threading.Tasks;
using CMS.Explorer.Plugin.View.Models;
using CMS.Unit.View.Abstractions;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Explorer.Plugin.View.Controllers.V1;

/// <summary>
/// 画面首页控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[ApiVersion("1.0")]
public class HomeController : ControllerBase
{
	private readonly IViewNodeService _nodeService;

	private readonly IViewInfoService _infoService;

	public HomeController(IViewNodeService nodeService, IViewInfoService infoService)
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
		ViewNode viewNode = await _nodeService.GetHomeAsync();
		if (viewNode == null)
		{
			return Ok();
		}
		return Ok(viewNode.Id);
	}

	/// <summary>
	/// 获取首页
	/// </summary>
	/// <returns></returns>
	[HttpGet("content")]
	public async Task<IActionResult> GetHomeContent()
	{
		ViewNode viewNode = await _nodeService.GetHomeAsync();
		if (viewNode == null)
		{
			return NotFound(new
			{
				code = 404,
				msg = "首页不存在"
			});
		}
		return Ok(await _infoService.FindViewAsync(viewNode.Id));
	}

	/// <summary>
	/// 设置首页Id
	/// </summary>
	/// <returns></returns>
	[HttpPut]
	public async Task<IActionResult> SetHome(ViewHomeDTO viewHome)
	{
		if (viewHome == null)
		{
			return BadRequest();
		}
		return Ok((await _nodeService.SetHomeAsync(viewHome.HomeNodeId))?.Id);
	}
}
