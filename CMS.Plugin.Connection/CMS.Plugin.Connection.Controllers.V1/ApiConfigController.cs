using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// API接口配置控制器
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/apiconfig")]
[ApiVersion("1.0")]
public class ApiConfigController : ControllerBase
{
	private readonly IApiConfigService _apiConfigService;

	private static readonly string ExcelTemplatePath = "Templates/Api接口.xlsx";

	/// <summary>
	/// 构造器
	/// </summary>
	/// <param name="apiConfigService">API接口配置服务</param>
	public ApiConfigController(IApiConfigService apiConfigService)
	{
		_apiConfigService = apiConfigService;
	}

	/// <summary>
	/// 查询API接口配置
	/// </summary>
	/// <param name="queryDto">查询DTO</param>
	/// <returns>IActionResult</returns>
	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<ApiConfigDto>), 200)]
	public async Task<IActionResult> GetListAsync([FromQuery] ApiConfigQueryDto queryDto)
	{
		return Ok(await _apiConfigService.GetListAsync(queryDto));
	}

	/// <summary>
	/// 创建API接口配置
	/// </summary>
	/// <param name="dto">创建DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPost]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> CreateAsync(ApiConfigCreateDto dto)
	{
		return Ok(await _apiConfigService.CreateAsync(dto));
	}

	/// <summary>
	/// 创建空的API接口配置
	/// </summary>
	/// <param name="apiServiceId">API服务ID</param>
	/// <returns>IActionResult</returns>
	[HttpPost("empty/{apiServiceId}")]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> CreateEmptyAsync(Guid apiServiceId)
	{
		return Ok(await _apiConfigService.CreateEmptyAsync(apiServiceId));
	}

	/// <summary>
	/// 从指定API接口配置复制新的API接口配置
	/// </summary>
	/// <param name="id">源API接口配置ID</param>
	/// <returns>IActionResult</returns>
	[HttpPost("{id}/copy")]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> CopyAsync(Guid id)
	{
		return Ok(await _apiConfigService.CopyAsync(id));
	}

	/// <summary>
	/// 根据ID获得一个API接口配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("id")]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> GetAsync(Guid id)
	{
		return Ok(await _apiConfigService.GetOneAsync(id));
	}

	/// <summary>
	/// 更新API接口配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">更新DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}")]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> UpdateAsync(Guid id, ApiConfigUpdateDto dto)
	{
		dto.Id = id;
		return Ok(await _apiConfigService.UpdateAsync(dto));
	}

	/// <summary>
	/// 更新API接口配置及请求参数，用于调试窗口的保存
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">DTO</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/request")]
	[ProducesResponseType(typeof(ApiConfigDto), 200)]
	public async Task<IActionResult> UpdateRequestAsync(Guid id, ApiConfigRequestSaveDto dto)
	{
		dto.Id = id;
		return Ok(await _apiConfigService.SaveRequestAsync(dto));
	}

	/// <summary>
	/// 删除API接口配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns>IActionResult</returns>
	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteAsync(Guid id)
	{
		await _apiConfigService.DeleteAsync(id);
		return Ok();
	}

	/// <summary>
	/// 批量删除API接口配置
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns>IActionResult</returns>
	[HttpDelete]
	public async Task<IActionResult> DeleteManyAsync([FromQuery] IEnumerable<Guid> ids)
	{
		await _apiConfigService.DeleteManyAsync(ids);
		return Ok();
	}

	/// <summary>
	/// 在指定的API中启用指定的全局参数
	/// </summary>
	/// <param name="id">API配置的ID</param>
	/// <param name="globalParameterId">全局参数ID</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/enable-global/{globalParameterId}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> EnableGlobalParameterAsync(Guid id, Guid globalParameterId)
	{
		await _apiConfigService.AdjustGlobalParameterEnabledAsync(id, globalParameterId, enabled: true);
		return Ok();
	}

	/// <summary>
	/// 在指定的API中停用指定的全局参数
	/// </summary>
	/// <param name="id">API配置的ID</param>
	/// <param name="globalParameterId">全局参数ID</param>
	/// <returns>IActionResult</returns>
	[HttpPut("{id}/disable-global/{globalParameterId}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DisableGlobalParameterAsync(Guid id, Guid globalParameterId)
	{
		await _apiConfigService.AdjustGlobalParameterEnabledAsync(id, globalParameterId, enabled: false);
		return Ok();
	}

	/// <summary>
	/// 导出API接口配置
	/// </summary>
	/// <param name="ids">API配置ID列表</param>
	/// <returns>IActionResult</returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportAsync([FromQuery] IEnumerable<Guid> ids)
	{
		return await ExportAsync(await _apiConfigService.GetExcelListAsync(ids));
	}

	/// <summary>
	/// 导出指定API服务的API接口配置
	/// </summary>
	/// <param name="apiServiceId">API服务配置ID</param>
	/// <returns>IActionResult</returns>
	[HttpGet("export/{apiServiceId}")]
	public async Task<IActionResult> ExportAsync(Guid apiServiceId)
	{
		return await ExportAsync(await _apiConfigService.GetExcelListByApiServiceAsync(apiServiceId));
	}

	/// <summary>
	/// 从Excel导入API接口配置
	/// </summary>
	/// <param name="apiServiceId">API服务ID</param>
	/// <param name="file">Excel文件</param>
	/// <returns>IActionResult</returns>
	[HttpPost("import")]
	[ProducesResponseType(typeof(IEnumerable<ApiConfigDto>), 200)]
	public async Task<IActionResult> ImportAsync([FromQuery] Guid apiServiceId, [FromForm] IFormFile file)
	{
		using MemoryStream stream = new MemoryStream();
		await file.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		IEnumerable<ApiConfigImportDto> dtos = (from IDictionary<string, object> t in (await stream.QueryAsync()).Skip(2)
			where !IsEmptyRow(t)
			select t).Select(FromDictionary);
		return Ok(await _apiConfigService.UpdateFromExcelAsync(apiServiceId, dtos));
	}

	private async Task<IActionResult> ExportAsync(IEnumerable<ApiConfigImportDto> dtos)
	{
		Dictionary<string, object> value = new Dictionary<string, object> { { "apis", dtos } };
		string templatePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), ExcelTemplatePath);
		MemoryStream stream = new MemoryStream();
		await stream.SaveAsByTemplateAsync(templatePath, value);
		stream.Seek(0L, SeekOrigin.Begin);
		Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "apis.xlsx");
	}

	private ApiConfigImportDto FromDictionary(IDictionary<string, object?> dict)
	{
		return new ApiConfigImportDto
		{
			Name = dict["A"]?.ToString(),
			Description = dict["B"]?.ToString(),
			Method = dict["C"]?.ToString(),
			Url = dict["D"]?.ToString(),
			QueryParameters = dict["E"]?.ToString(),
			PathVariables = dict["F"]?.ToString(),
			RequestHeaders = dict["G"]?.ToString(),
			RequestContentType = dict["H"]?.ToString(),
			RequestBody = dict["I"]?.ToString(),
			ResponseContentType = dict["J"]?.ToString(),
			ResponseBody = dict["K"]?.ToString()
		};
	}

	private bool IsEmptyRow(IDictionary<string, object?> dict)
	{
		return dict.Values.All((object v) => string.IsNullOrWhiteSpace(v?.ToString()));
	}
}
