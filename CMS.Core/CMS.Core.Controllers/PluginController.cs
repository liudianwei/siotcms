using Microsoft.AspNetCore.Mvc;

namespace CMS.Core.Controllers;

/// <summary>
/// 插件
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class PluginController : ControllerBase
{
	/// <summary>
	/// 获取插件信息
	/// </summary>
	/// <returns>插件信息</returns>
	[HttpGet]
	public IActionResult GetPluginInfo()
	{
		return Ok("Plugin Infos");
	}
}
