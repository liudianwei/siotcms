using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Repository;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniExcelLibs;

namespace CMS.Plugin.Variable.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/variable/heartbeat")]
[ApiVersion("1.0")]
public class HeartbeatController : ControllerBase
{
	private const string ExcelHeartbeatSheetName = "心跳管理";

	private const string ExcelHeartbeatConfigSheetName = "心跳配置";

	private readonly IVarHeartbeatRepository _heartbeatRepository;

	private readonly ILogger _logger;

	public HeartbeatController(IVarHeartbeatRepository heartbeatRepository, ILogger<HeartbeatController> logger)
	{
		_heartbeatRepository = heartbeatRepository;
		_logger = logger;
	}

	/// <summary>
	/// 获取所有心跳配置
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	[ProducesDefaultResponseType(typeof(VarHeartbeat[]))]
	public async Task<IActionResult> GetHeartbeats()
	{
		return Ok(await _heartbeatRepository.GetAllAsync());
	}

	/// <summary>
	/// 新增或更新心跳配置
	/// </summary>
	/// <returns></returns>
	[HttpPut]
	[ProducesDefaultResponseType(typeof(VarHeartbeat[]))]
	public async Task<IActionResult> UpdateHeartbeats([FromBody] VarHeartbeatDto[] heartbeats)
	{
		if (heartbeats.Length == 0)
		{
			return Ok();
		}
		List<VarHeartbeat> addEntities = new List<VarHeartbeat>();
		List<VarHeartbeat> updateEntities = new List<VarHeartbeat>();
		List<VarHeartbeat> source = (await _heartbeatRepository.GetAllAsync()).ToList();
		List<IGrouping<string, string>> list = (from x in (from x in source
				where heartbeats.All((VarHeartbeatDto d) => d.Id != x.Id)
				select x.Name).Concat(heartbeats.Select((VarHeartbeatDto x) => x.Name))
			group x by x into x
			where x.Count() > 1
			select x).ToList();
		if (list.Count != 0)
		{
			return BadRequest("心跳名称重复：" + string.Join("，", list.Select((IGrouping<string, string> x) => x.Key)));
		}
		VarHeartbeatDto[] array = heartbeats;
		foreach (VarHeartbeatDto heartbeat in array)
		{
			(bool, string) tuple = heartbeat.Check();
			if (!tuple.Item1)
			{
				return BadRequest(tuple.Item2);
			}
			VarHeartbeat varHeartbeat = source.FirstOrDefault((VarHeartbeat x) => x.Id == heartbeat.Id);
			if (varHeartbeat == null)
			{
				varHeartbeat = heartbeat.GetEntity();
				addEntities.Add(varHeartbeat);
				continue;
			}
			varHeartbeat.Name = heartbeat.Name;
			varHeartbeat.Interval = heartbeat.Interval;
			varHeartbeat.Enabled = heartbeat.Enabled;
			varHeartbeat.Config = heartbeat.Config;
			updateEntities.Add(varHeartbeat);
		}
		List<VarHeartbeat> result = new List<VarHeartbeat>();
		if (addEntities.Count > 0)
		{
			List<VarHeartbeat> list2 = result;
			list2.AddRange(await _heartbeatRepository.AddRangeAsync(addEntities));
		}
		if (updateEntities.Count > 0)
		{
			List<VarHeartbeat> list2 = result;
			list2.AddRange(await _heartbeatRepository.UpdateRangeAsync(updateEntities));
		}
		return Ok(result.OrderBy((VarHeartbeat x) => x.Id));
	}

	/// <summary>
	/// 删除心跳配置
	/// </summary>
	/// <returns></returns>
	[HttpDelete]
	[ProducesDefaultResponseType(typeof(VarHeartbeat[]))]
	public async Task<IActionResult> DeleteHeartbeats([FromBody] int[] ids)
	{
		if (ids.Length == 0)
		{
			return Ok();
		}
		List<object> primaryKeyList = ((IEnumerable<int>)ids).Select((Func<int, object>)((int x) => x)).ToList();
		await _heartbeatRepository.DeleteRangeAsync(primaryKeyList);
		return Ok();
	}

	/// <summary>
	/// 导出心跳配置
	/// </summary>
	/// <returns></returns>
	[HttpGet("export")]
	public async Task<IActionResult> ExportHeartbeats()
	{
		Dictionary<string, object> sheets = new Dictionary<string, object>();
		List<VarHeartbeat> source = (await _heartbeatRepository.GetAllAsync()).ToList();
		IEnumerable<VarHeartbeatExcelDto> value = source.Select((VarHeartbeat x) => new VarHeartbeatExcelDto
		{
			Name = x.Name,
			Interval = x.Interval.ToString(),
			Enabled = (x.Enabled ? "是" : "否")
		});
		sheets["心跳管理"] = value;
		IEnumerable<VarHeartbeatConfigExcelDto> value2 = source.SelectMany((VarHeartbeat x) => x.Config.Select((VarHeartbeatConfig y) => new VarHeartbeatConfigExcelDto
		{
			Name = x.Name,
			Tag = y.Tag,
			Type = ((y.Type == VarHeartbeatType.Expression) ? "表达式" : "变化值"),
			Value = y.Value
		}));
		sheets["心跳配置"] = value2;
		MemoryStream memoryStream = new MemoryStream();
		await memoryStream.SaveAsAsync(sheets);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
		{
			FileDownloadName = $"Heartbeat_{DateTime.Now:yyyyMMddhhmmss}.xlsx"
		};
	}

	/// <summary>
	/// 导入心跳配置
	/// </summary>
	/// <returns></returns>
	[HttpPost("import")]
	public async Task<IActionResult> ImportHeartbeats(IFormFile file)
	{
		using MemoryStream stream = new MemoryStream();
		await file.CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		VarHeartbeatExcelDto[] varHeartbeatExcelDtos;
		VarHeartbeatConfigExcelDto[] varHeartbeatConfigExcelDtos;
		try
		{
			varHeartbeatExcelDtos = (from x in stream.Query<VarHeartbeatExcelDto>("心跳管理").Select((VarHeartbeatExcelDto dto, int index) =>
				{
					dto.RowIndex = index + 1;
					return dto;
				})
				where !x.IsEmpty
				select x).ToArray();
			varHeartbeatConfigExcelDtos = (from x in stream.Query<VarHeartbeatConfigExcelDto>("心跳配置").Select((VarHeartbeatConfigExcelDto dto, int index) =>
				{
					dto.RowIndex = index + 1;
					return dto;
				})
				where !x.IsEmpty
				select x).ToArray();
		}
		catch (Exception)
		{
			return BadRequest("表<心跳管理>或<心跳配置>不存在");
		}
		if (varHeartbeatExcelDtos.Length == 0 && varHeartbeatConfigExcelDtos.Length == 0)
		{
			return Ok();
		}
		List<VarHeartbeat> addEntities = new List<VarHeartbeat>();
		List<VarHeartbeat> updateEntities = new List<VarHeartbeat>();
		List<VarHeartbeat> source = (await _heartbeatRepository.GetAllAsync()).ToList();
		VarHeartbeatExcelDto[] array = varHeartbeatExcelDtos;
		foreach (VarHeartbeatExcelDto heartbeat in array)
		{
			(bool, string) tuple = heartbeat.Check();
			if (!tuple.Item1)
			{
				return BadRequest($"表<{"心跳管理"}>第{heartbeat.RowIndex}行错误：{tuple.Item2}");
			}
			List<VarHeartbeatConfigExcelDto> list = varHeartbeatConfigExcelDtos.Where((VarHeartbeatConfigExcelDto x) => x.Name == heartbeat.Name).ToList();
			if (list.Count == 0)
			{
				return BadRequest("心跳名称<" + heartbeat.Name + ">缺失心跳配置");
			}
			foreach (VarHeartbeatConfigExcelDto item in list)
			{
				(bool, string) tuple2 = item.Check();
				if (!tuple2.Item1)
				{
					return BadRequest($"表<{"心跳配置"}>第{item.RowIndex}行错误：{tuple2.Item2}");
				}
			}
			string name = heartbeat.Name;
			int interval = int.Parse(heartbeat.Interval);
			bool enabled = heartbeat.Enabled == "是";
			VarHeartbeatConfig[] config = list.Select((VarHeartbeatConfigExcelDto p) => new VarHeartbeatConfig
			{
				Tag = p.Tag,
				Type = ((!(p.Type == "表达式")) ? VarHeartbeatType.RangeValue : VarHeartbeatType.Expression),
				Value = p.Value
			}).ToArray();
			VarHeartbeat varHeartbeat = source.FirstOrDefault((VarHeartbeat x) => x.Name == heartbeat.Name);
			if (varHeartbeat == null)
			{
				varHeartbeat = new VarHeartbeat
				{
					Name = name,
					Interval = interval,
					Enabled = enabled,
					Config = config
				};
				addEntities.Add(varHeartbeat);
			}
			else
			{
				varHeartbeat.Interval = interval;
				varHeartbeat.Enabled = enabled;
				varHeartbeat.Config = config;
				updateEntities.Add(varHeartbeat);
			}
		}
		if (addEntities.Count > 0)
		{
			await _heartbeatRepository.AddRangeAsync(addEntities);
		}
		if (updateEntities.Count > 0)
		{
			await _heartbeatRepository.UpdateRangeAsync(updateEntities);
		}
		return Ok();
	}
}
