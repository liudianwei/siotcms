using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiParameters;
using CMS.Unit.Connection.Models.Dtos.Apis.ParameterAttributes;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// API参数控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/apiparameter")]
[ApiVersion("1.0")]
public class ApiParameterController : ControllerBase
{
	private readonly IApiParameterService _apiParameterService;

	private readonly IParameterAttributeService _attributeService;

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="apiParameterService">API参数服务</param>
	/// <param name="attributeService">参数属性服务</param>
	public ApiParameterController(IApiParameterService apiParameterService, IParameterAttributeService attributeService)
	{
		_apiParameterService = apiParameterService;
		_attributeService = attributeService;
	}

	/// <summary>
	/// 根据API ID获取所有参数
	/// </summary>
	/// <param name="apiId">API ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("api/{apiId}")]
	[ProducesResponseType(typeof(ApiParametersAllDto), 200)]
	public async Task<IActionResult> GetAllByApiAsync(Guid apiId)
	{
		return Ok(await _apiParameterService.GetAllByApiAsync(apiId));
	}

	/// <summary>
	/// 创建参数
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(ApiParameterDto), 200)]
	public async Task<IActionResult> CreateAsync(ApiParameterCreateDto dto)
	{
		return Ok(await _apiParameterService.CreateAsync(dto));
	}

	/// <summary>
	/// 更新参数
	/// </summary>
	/// <param name="id">参数ID</param>
	/// <param name="dto">更新DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(ApiParameterDto), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, ApiParameterUpdateDto dto)
	{
		dto.Id = id;
		return Ok(await _apiParameterService.UpdateAsync(dto));
	}

	/// <summary>
	/// 从JSON导入Body参数
	/// </summary>
	/// <param name="dto">JSON导入DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost("import/json")]
	[ProducesResponseType(typeof(IEnumerable<ApiParameterTreeNodeDto>), 200)]
	public async Task<IActionResult> ImportFromJsonAsync(ApiParameterQuickImportDto dto)
	{
		return Ok(await _apiParameterService.ImportFromJsonAsync(dto));
	}

	/// <summary>
	/// 从Xml导入Body参数
	/// </summary>
	/// <param name="dto">JSON导入DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost("import/xml")]
	[ProducesResponseType(typeof(IEnumerable<ApiParameterTreeNodeDto>), 200)]
	public async Task<IActionResult> ImportFromXmlAsync(ApiParameterQuickImportDto dto)
	{
		return Ok(await _apiParameterService.ImportFromXmlAsync(dto));
	}

	/// <summary>
	/// 从JSON解析Body参数，不入库
	/// </summary>
	/// <param name="dto">JSON解析DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("import/json")]
	[ProducesResponseType(typeof(IEnumerable<ApiParameterTreeNodeDto>), 200)]
	public IActionResult DeserializeFromJson(ApiParameterQuickDeserializeDto dto)
	{
		IEnumerable<ApiParameterTreeNodeDto> value = _apiParameterService.DeserializeFromJson(dto);
		return Ok(value);
	}

	/// <summary>
	/// 从JSON解析Body参数，不入库
	/// </summary>
	/// <param name="dto">JSON解析DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("import/xml")]
	[ProducesResponseType(typeof(IEnumerable<ApiParameterTreeNodeDto>), 200)]
	public IActionResult DeserializeFromXml(ApiParameterQuickDeserializeDto dto)
	{
		IEnumerable<ApiParameterTreeNodeDto> value = _apiParameterService.DeserializeFromXml(dto);
		return Ok(value);
	}

	/// <summary>
	/// 移动参数
	/// </summary>
	/// <param name="id">被移动的ID</param>
	/// <param name="dto">移动DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/move")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> MoveAsync(Guid id, MoveTreeSortDto dto)
	{
		if (dto.AsChild)
		{
			await _apiParameterService.MoveAsChildAsync(id, dto.ReferenceId);
		}
		else if (!dto.Upper)
		{
			await _apiParameterService.MoveToLower(id, dto.ReferenceId);
		}
		else
		{
			await _apiParameterService.MoveToUpper(id, dto.ReferenceId);
		}
		return Ok();
	}

	/// <summary>
	/// 删除参数
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _apiParameterService.DeleteAsync(id);
		return Ok();
	}

	/// <summary>
	/// 批量删除
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns>IActionResult</returns>
	[HttpDelete]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteManyAsync([FromQuery] IEnumerable<Guid> ids)
	{
		await _apiParameterService.DeleteManyAsync(ids);
		return Ok();
	}

	/// <summary>
	/// 全量保存一个参数的属性列表
	/// </summary>
	/// <param name="id">参数ID</param>
	/// <param name="dto">保存DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/attributes")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> SaveAttributesAsync(Guid id, ParameterAttributeBatchSaveDto dto)
	{
		dto.ParameterId = id;
		await _attributeService.SaveAllAsync(dto);
		return Ok();
	}
}
