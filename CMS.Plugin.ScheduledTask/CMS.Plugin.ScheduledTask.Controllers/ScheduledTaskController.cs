using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Unit.ScheduledTask.Abstractions;
using CMS.Unit.ScheduledTask.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CMS.Plugin.ScheduledTask.Controllers;

/// <summary>
/// 计划任务控制器
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ScheduledTaskController : ControllerBase
{
	private readonly IScheduledTaskService _service;

	/// <summary>
	/// 构造函数
	/// </summary>
	/// <param name="service">计划任务配置服务</param>
	public ScheduledTaskController(IScheduledTaskService service)
	{
		_service = service;
	}

	/// <summary>
	/// 获取树
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesResponseType(typeof(IDictionary<int, IList<TreeNodeDto>>), 200)]
	public async Task<IActionResult> GetTreeAsync()
	{
		return Ok(await _service.GetTreeAsync());
	}

	/// <summary>
	/// 获得任务配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns></returns>
	[HttpGet("{id}")]
	[ProducesResponseType(typeof(ScheduledTaskDto), 200)]
	public async Task<IActionResult> GetAsync(Guid id)
	{
		return Ok(await _service.GetAsync(id));
	}

	/// <summary>
	/// 创建空的计划任务
	/// </summary>
	/// <param name="dto">DTO</param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> CreateEmptyAsync(CreateEmptyNodeDto dto)
	{
		return Ok(await _service.CreateEmptyAsync(dto));
	}

	/// <summary>
	/// 创建副本
	/// </summary>
	/// <param name="id">源ID</param>
	/// <returns></returns>
	[HttpPost("{id}/copy")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> CopyAsync(Guid id)
	{
		return Ok(await _service.CopyAsync(id));
	}

	/// <summary>
	/// 删除多个节点
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns></returns>
	[HttpDelete]
	[ProducesResponseType(200)]
	public async Task<IActionResult> DeleteManyAsync([FromQuery] IList<Guid> ids)
	{
		await _service.DeleteManyAsync(ids);
		return Ok();
	}

	/// <summary>
	/// 重命名
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="name">新名称</param>
	/// <returns></returns>
	[HttpPut("{id}/rename")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> RenameAsync(Guid id, [FromBody] string name)
	{
		return Ok(await _service.RenameAsync(id, name));
	}

	/// <summary>
	/// 更新配置
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">DTO</param>
	/// <returns></returns>
	[HttpPut("{id}/config")]
	public async Task<IActionResult> UpdateConfigAsync(Guid id, [FromBody] UpdateConfigDto dto)
	{
		dto.Id = id;
		await _service.UpdateConfigAsync(dto);
		return Ok();
	}

	/// <summary>
	/// 启用
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns></returns>
	[HttpPut("{id}/enable")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> EnableAsync(Guid id)
	{
		return Ok(await _service.UpdateEnabledAsync(id, enabled: true));
	}

	/// <summary>
	/// 禁用
	/// </summary>
	/// <param name="id">ID</param>
	/// <returns></returns>
	[HttpPut("{id}/disable")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> DisableAsync(Guid id)
	{
		return Ok(await _service.UpdateEnabledAsync(id, enabled: false));
	}

	/// <summary>
	/// 拖拉排序
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">DTO</param>
	/// <returns></returns>
	[HttpPut("{id}/sort")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> SortAsync(Guid id, [FromBody] UpdateSortDto dto)
	{
		dto.Id = id;
		return Ok(await _service.UpdateSortAsync(dto));
	}

	/// <summary>
	/// 更新排序号
	/// </summary>
	/// <param name="dtos">DTO列表</param>
	/// <returns></returns>
	[HttpPut("sorts")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> SortsAsync([FromBody] IList<UpdateSortDto> dtos)
	{
		await _service.UpdateSortsAsync(dtos);
		return Ok();
	}

	/// <summary>
	/// 移动任务到另一个触发类型下
	/// </summary>
	/// <param name="id">ID</param>
	/// <param name="dto">移动DTO</param>
	/// <returns></returns>
	[HttpPut("{id}/move")]
	[ProducesResponseType(typeof(TreeNodeDto), 200)]
	public async Task<IActionResult> MoveAsync(Guid id, [FromBody] MoveDto dto)
	{
		dto.Id = id;
		return Ok(await _service.MoveAsync(dto));
	}

	/// <summary>
	/// 导出任务
	/// </summary>
	/// <param name="ids">ID列表</param>
	/// <returns></returns>
	[HttpGet("export")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> ExportAsync([FromQuery] IList<Guid> ids)
	{
		IList<ScheduledTaskDto> list = await _service.GetListAsync(ids);
		if (list.Count == 0)
		{
			return new BadRequestObjectResult("No records found");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
		{
			foreach (ScheduledTaskDto item in list)
			{
				string value = JsonSerializer.Serialize(item, new JsonSerializerOptions
				{
					WriteIndented = true
				});
				ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry(item.Name + ".task", CompressionLevel.Optimal);
				using Stream entryStream = zipArchiveEntry.Open();
				using StreamWriter writer = new StreamWriter(entryStream, Encoding.UTF8);
				await writer.WriteAsync(value);
			}
		}
		memoryStream.Flush();
		return File(memoryStream.ToArray(), "application/zip", "tasks.zip");
	}

	/// <summary>
	/// 导入任务
	/// </summary>
	/// <param name="file">压缩文件</param>
	/// <returns></returns>
	[HttpPost("import")]
	[ProducesResponseType(typeof(IList<TreeNodeDto>), 200)]
	public async Task<IActionResult> ImportAsync(IFormFile? file)
	{
		if (file == null || file.Length == 0L)
		{
			return BadRequest("上传文件不能为空");
		}
		List<ScheduledTaskDto> tasks = new List<ScheduledTaskDto>();
		using (Stream stream = file.OpenReadStream())
		{
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				if (!entry.FullName.EndsWith(".task", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				using Stream entryStream = entry.Open();
				using StreamReader reader = new StreamReader(entryStream, Encoding.UTF8);
				string json = await reader.ReadToEndAsync();
				try
				{
					ScheduledTaskDto scheduledTaskDto = JsonSerializer.Deserialize<ScheduledTaskDto>(json);
					if (scheduledTaskDto != null)
					{
						tasks.Add(scheduledTaskDto);
					}
				}
				catch (JsonException)
				{
					return BadRequest("文件 " + entry.FullName + " 解析失败");
				}
			}
		}
		return Ok(await _service.ImportAsync(tasks));
	}
}
