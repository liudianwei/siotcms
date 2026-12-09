using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Plugin.LogManagement.Controllers.Base;
using CMS.Plugin.LogManagement.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.LogManagement.Controllers;

[Route("api/v{version:apiVersion}/[controller]/[action]")]
public class ItemController : LogControllerBase
{
	private readonly IItemService _itemService;

	public ItemController(IItemService itemService)
	{
		_itemService = itemService;
	}

	/// <summary>
	/// 获取设备选择列表
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<DeviceItem>), 200)]
	public async Task<IActionResult> DeviceItems()
	{
		return Ok(await _itemService.GetDeviceItems());
	}

	/// <summary>
	/// 获取模块选择列表
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<KeyValuePair<string, string>>), 200)]
	public async Task<IActionResult> ModuleItems()
	{
		return Ok(await _itemService.GetModuleItems());
	}
}
