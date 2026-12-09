using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Plugin.InterconnectionConfig.Dtos;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// API服务配置控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/apiserviceconfig")]
[ApiVersion("1.0")]
public class ApiServiceConfigController : ControllerBase
{
	private readonly IApiServiceConfigService _apiServiceConfigService;

	private readonly ILanguageRoot _language;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="apiServiceConfigService">API服务配置服务</param>
	public ApiServiceConfigController(IApiServiceConfigService apiServiceConfigService, ILanguageRoot language)
	{
		_apiServiceConfigService = apiServiceConfigService;
		_language = language;
	}

	/// <summary>
	/// 获得所有API服务配置
	/// </summary>
	/// <returns>API服务配置DTO列表</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<ApiServiceConfigDto>), 200)]
	public async Task<IActionResult> GetListAsync()
	{
		return Ok(await _apiServiceConfigService.GetListAsync());
	}

	/// <summary>
	/// 获得API服务配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>API服务配置DTO</returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(ApiServiceConfigDto), 200)]
	public async Task<IActionResult> GetAsync(Guid id)
	{
		return Ok(await _apiServiceConfigService.GetOneAsync(id));
	}

	/// <summary>
	/// 创建API服务配置
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>API服务配置DTO</returns>
	[HttpPost]
	[ProducesResponseType(typeof(ApiServiceConfigDto), 200)]
	public async Task<IActionResult> CreateAsync(ApiServiceConfigCreateDto dto)
	{
		return Ok(await _apiServiceConfigService.CreateAsync(dto));
	}

	/// <summary>
	/// 测试API服务配置连接
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost("test")]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> TestConnectionAsync(ApiServiceConfigCreateDto dto)
	{
		await _apiServiceConfigService.TestConnectionAsync(dto);
		return Ok(_language["InterconnectionConfig:ApiServiceConfig:ConnectingSucceed", Array.Empty<object>()]);
	}

	/// <summary>
	/// 更新API服务配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">更新DTO</param>
	/// <returns>API服务配置DTO</returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(DataWrapper<ApiServiceConfigDto>), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, ApiServiceConfigUpdateDto dto)
	{
		dto.Id = id;
		return Ok(new DataWrapper<ApiServiceConfigDto>(await _apiServiceConfigService.UpdateAsync(dto)));
	}

	/// <summary>
	/// 删除API服务配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>Task</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _apiServiceConfigService.DeleteAsync(id);
		return NoContent();
	}
}
