using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Plugin.View.Models;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository;
using CMS.Unit.Peripheral.Respository.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace CMS.Plugin.View.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/view/[controller]")]
[ApiVersion("1.0")]
public class PeripheralController : ControllerBase
{
	public class UpdateListenRequest
	{
		public int PeripheralId { get; set; }

		public string? CapabilityId { get; set; }

		public bool Listen { get; set; }
	}

	internal struct UpdateCapabilitysResult
	{
		public string? Message { get; set; }

		public List<PeripheralCapability> Capabilities { get; set; }
	}

	public class PeripheralAddCapabilityRequest
	{
		public int PeripheralId { get; set; }

		public string CapabilityName { get; set; }

		public string Paramter { get; set; }

		public int Sort { get; set; }
	}

	public class SetEnableRequest
	{
		public int Id { get; set; }

		public bool Enable { get; set; }
	}

	public class SetListenAllRequest
	{
		public int Id { get; set; }

		public bool ListenAll { get; set; }
	}

	private readonly IPeripheralRespository peripheralRespository;

	private readonly IPeripheralCapabilityRespository peripheralCapabilityRespository;

	private readonly IEnumerable<IPeripheralProcesserFactory> peripheralProcesserFactories;

	public PeripheralController(IPeripheralRespository peripheralRespository, IPeripheralCapabilityRespository peripheralCapabilityRespository, IEnumerable<IPeripheralProcesserFactory> peripheralProcesserFactories)
	{
		this.peripheralRespository = peripheralRespository;
		this.peripheralCapabilityRespository = peripheralCapabilityRespository;
		this.peripheralProcesserFactories = peripheralProcesserFactories;
	}

	/// <summary>
	/// 搜索外设
	/// </summary>
	/// <param name="keyword"></param>
	/// <returns></returns>
	[HttpGet("search")]
	public async Task<IActionResult> Search([FromQuery] string? keyword = null)
	{
		return Ok(await peripheralRespository.SearchAsync(keyword));
	}

	/// <summary>
	/// 获取外设状态
	/// </summary>
	/// <param name="keyword"></param>
	/// <returns></returns>
	[HttpGet("status")]
	public async Task<IActionResult> GetStatus([FromServices] ILogger<PeripheralController> logger, [FromQuery] string? keyword = null)
	{
		List<Peripheral> list = await peripheralRespository.SearchAsync(keyword);
		List<PeripheralTreeItem> list2 = new List<PeripheralTreeItem>();
		foreach (Peripheral item in list)
		{
			PeripheralStats? status = null;
			try
			{
				list2.Add(new PeripheralTreeItem
				{
					Peripheral = item,
					Status = status
				});
			}
			catch (Exception ex)
			{
				list2.Add(new PeripheralTreeItem
				{
					Peripheral = item,
					ExceptionMessage = ex.ToString()
				});
				logger.LogError(ex.ToString());
			}
		}
		return Ok(list2);
	}

	/// <summary>
	/// 删除外设
	/// </summary>
	/// <param name="ids"></param>
	/// <returns></returns>
	[HttpDelete("delete")]
	public async Task<IActionResult> Delete(int[] ids)
	{
		List<Peripheral> deletes = await EntityFrameworkQueryableExtensions.ToListAsync(from x in peripheralRespository.AsQueryable()
			where Enumerable.Contains(ids, x.Id)
			select x);
		await peripheralRespository.DeleteRangeAsync(deletes);
		return Ok(deletes.Count);
	}

	/// <summary>
	/// 删除外设
	/// </summary>
	/// <param name="ids"></param>
	/// <returns></returns>
	[HttpDelete("deleteall")]
	public async Task<IActionResult> DeleteAll()
	{
		List<Peripheral> deletes = await EntityFrameworkQueryableExtensions.ToListAsync(peripheralRespository.AsQueryable());
		await peripheralRespository.DeleteRangeAsync(deletes);
		return Ok(deletes.Count);
	}

	/// <summary>
	/// 创建外设
	/// </summary>
	/// <param name="handlerId">处理id</param>
	/// <param name="name">名称</param>
	/// <param name="sort">排序</param>
	/// <returns></returns>
	[HttpPost("create")]
	public async Task<IActionResult> Create(string handlerId, string name, int sort)
	{
		IPeripheralProcesserFactory factory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == handlerId);
		if (factory == null)
		{
			return BadRequest("Not support handler id");
		}
		string content = await new StreamReader(Request.Body).ReadToEndAsync();
		if (await peripheralRespository.AsQueryable().AnyAsync((Peripheral x) => x.Name == name))
		{
			return BadRequest("设备名称重复");
		}
		Peripheral peripheral = new Peripheral
		{
			Name = name,
			Enable = true,
			Sort = sort,
			HandlerId = handlerId,
			Paramters = content
		};
		try
		{
			peripheral = await factory.CreatingAsync(peripheral);
		}
		catch (Exception)
		{
		}
		return Ok(await peripheralRespository.AddAsync(peripheral));
	}

	/// <summary>
	/// 创建外设
	/// </summary>
	/// <param name="handlerId">处理id</param>
	/// <param name="id">外设id</param>
	/// <param name="name">名字</param>
	/// <param name="sort">排序</param>
	/// <returns></returns>
	[HttpPost("update")]
	public async Task<IActionResult> Update(string handlerId, int id, string name)
	{
		IPeripheralProcesserFactory factory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == handlerId);
		if (factory == null)
		{
			return BadRequest("Not support handler id");
		}
		Peripheral entity = await peripheralRespository.GetAsync(id);
		if (entity == null)
		{
			return BadRequest("Peripheral not found");
		}
		if (await peripheralRespository.AsQueryable().AnyAsync((Peripheral x) => x.Name == name && x.Id != id))
		{
			return BadRequest("设备名称重复");
		}
		string paramters = await new StreamReader(Request.Body).ReadToEndAsync();
		entity.Name = name;
		entity.Paramters = paramters;
		entity.HandlerId = handlerId;
		try
		{
			entity = await factory.UpdatingAsync(entity);
		}
		catch (Exception)
		{
		}
		return Ok(await peripheralRespository.UpdateAsync(entity));
	}

	/// <summary>
	/// 获取外设
	/// </summary>
	/// <param name="id">外设id</param>
	/// <returns></returns>
	[HttpGet("get")]
	public async Task<IActionResult> Get([FromQuery] int id, [FromServices] ILogger<PeripheralController> logger)
	{
		return Ok(await peripheralRespository.GetAsync(id));
	}

	/// <summary>
	/// 获取外设能力
	/// </summary>
	/// <param name="id">外设id</param>
	/// <returns></returns>
	[HttpGet("capability")]
	public async Task<IActionResult> GetCapabilitys([FromQuery] int id)
	{
		List<PeripheralCapability> capabilities = await peripheralCapabilityRespository.GetByIdAsync(id);
		Peripheral data = await peripheralRespository.GetAsync(id);
		return Content(JsonConvert.SerializeObject(await peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == data.HandlerId).GetCapabilitiesAsync(capabilities), new JsonSerializerSettings
		{
			ContractResolver = new CamelCasePropertyNamesContractResolver()
		}), "application/json");
	}

	/// <summary>
	/// 获取通道信息
	/// </summary>
	/// <param name="handleId"></param>
	/// <param name="id"></param>
	/// <returns></returns>
	[HttpGet("allchannels")]
	public async Task<IActionResult> AllChannels([FromQuery] string handleId, [FromQuery] int id)
	{
		IPeripheralProcesserFactory factory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == handleId);
		if (factory == null)
		{
			return BadRequest("Not support handler id");
		}
		Peripheral peripheral = await HttpContext.RequestServices.GetRequiredService<IPeripheralRespository>().GetAsync(id);
		if (peripheral == null)
		{
			return BadRequest("Peripheral not found");
		}
		return Ok((await factory.GetChannelInfosAsync(peripheral)).Select(((string id, string name) x) => new { x.name, x.id }).ToList());
	}

	/// <summary>
	/// 更新是否监听
	/// </summary>
	/// <returns></returns>
	[HttpPost("updatelisten")]
	public async Task<IActionResult> Updatelisten([FromBody] UpdateListenRequest request)
	{
		return Ok(await peripheralCapabilityRespository.SetListenAsync(request.PeripheralId, request.CapabilityId, request.Listen));
	}

	internal static async Task<UpdateCapabilitysResult> UpdateCapabilitysCore(IServiceProvider serviceProvider, int id, CancellationToken token)
	{
		IPeripheralRespository peripheralRespository = serviceProvider.GetRequiredService<IPeripheralRespository>();
		IPeripheralCapabilityRespository peripheralCapabilityRespository = serviceProvider.GetRequiredService<IPeripheralCapabilityRespository>();
		IEnumerable<IPeripheralProcesserFactory> peripheralProcesserFactories = serviceProvider.GetServices<IPeripheralProcesserFactory>();
		Peripheral data = await peripheralRespository.FindAsync(id);
		if (data == null)
		{
			return new UpdateCapabilitysResult
			{
				Message = "Peripheral not found"
			};
		}
		IPeripheralProcesserFactory factory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == data.HandlerId);
		if (factory == null)
		{
			return new UpdateCapabilitysResult
			{
				Message = "Not support handler id"
			};
		}
		data = await factory.UpdatingAsync(data);
		data = await peripheralRespository.UpdateAsync(data);
		List<PeripheralCapability> caps = await peripheralCapabilityRespository.GetByIdAsync(id);
		IPeripheralEventProvider peripheralEventProvider = await factory.GetPeripheralEventProviderAsync(serviceProvider);
		UpdateCapabilityContext ctx = new UpdateCapabilityContext(data, caps);
		await peripheralEventProvider.UpdateCapabilityAsync(ctx, token);
		if (ctx.Operators.Count != 0)
		{
			foreach (UpdateCapabilityOperator @operator in ctx.Operators)
			{
				UpdateCapabilityOperator item = @operator;
				switch (item.Type)
				{
				case UpdateCapabilityOperatorTypes.Add:
					await peripheralCapabilityRespository.AddAsync(item.Capability);
					break;
				case UpdateCapabilityOperatorTypes.Update:
					if (await peripheralCapabilityRespository.AsQueryable().AnyAsync((PeripheralCapability x) => x.Id == item.Capability.Id))
					{
						await peripheralCapabilityRespository.UpdateAsync(item.Capability);
					}
					break;
				case UpdateCapabilityOperatorTypes.Delete:
					if (await peripheralCapabilityRespository.AsQueryable().AnyAsync((PeripheralCapability x) => x.Id == item.Capability.Id))
					{
						await peripheralCapabilityRespository.DeleteAsync(item.Capability);
					}
					break;
				}
			}
		}
		caps = await peripheralCapabilityRespository.GetByIdAsync(id);
		return new UpdateCapabilitysResult
		{
			Capabilities = caps
		};
	}

	/// <summary>
	/// 更新外设能力
	/// </summary>
	/// <param name="id">外设id</param>
	/// <returns></returns>
	[HttpGet("updatecapability")]
	public async Task<IActionResult> UpdateCapabilitys([FromQuery] int id)
	{
		UpdateCapabilitysResult updateCapabilitysResult = await UpdateCapabilitysCore(HttpContext.RequestServices, id, HttpContext.RequestAborted);
		if (!string.IsNullOrEmpty(updateCapabilitysResult.Message))
		{
			return BadRequest(updateCapabilitysResult.Message);
		}
		return Ok(updateCapabilitysResult.Capabilities);
	}

	/// <summary>
	/// 增加外设能力
	/// </summary>
	/// <param name="handlerId">处理id</param>
	/// <param name="request">参数</param>
	/// <returns></returns>
	[HttpPost("addcustomcapability")]
	public async Task<IActionResult> AddCustomCapabilitys([FromQuery] string handlerId, [FromBody] PeripheralAddCapabilityRequest[] requests)
	{
		foreach (PeripheralAddCapabilityRequest request in requests)
		{
			PeripheralCapability capability = new PeripheralCapability
			{
				PeripheralId = request.PeripheralId,
				CapabilityId = request.CapabilityName,
				CapabilityName = request.CapabilityName,
				Sort = request.Sort,
				Listen = true
			};
			IPeripheralProcesserFactory peripheralProcesserFactory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == handlerId);
			if (peripheralProcesserFactory == null)
			{
				return BadRequest("Not support handler id");
			}
			Peripheral peripheral = peripheralRespository.AsQueryable().FirstOrDefault((Peripheral x) => x.Id == request.PeripheralId);
			if (peripheral == null)
			{
				return BadRequest("No peripheral");
			}
			capability = await peripheralProcesserFactory.CreatingCapabilityAsync(peripheral, capability, request.Paramter);
			await peripheralCapabilityRespository.AddAsync(capability);
		}
		return Ok(requests.Length);
	}

	/// <summary>
	/// 删除自定义能力
	/// </summary>
	/// <param name="handlerId"></param>
	/// <param name="requests"></param>
	/// <returns></returns>
	[HttpDelete("deletecustomcapability")]
	public async Task<IActionResult> DeleteCustomCapabilitys([FromQuery] string handlerId, [FromBody] int[] capabilityIds)
	{
		int ok = 0;
		int[] array = capabilityIds;
		for (int i = 0; i < array.Length; i++)
		{
			_ = array[i];
			PeripheralCapability peripheralCapability = (from x in peripheralCapabilityRespository.AsQueryable()
				where Enumerable.Contains(capabilityIds, x.Id)
				select x).FirstOrDefault();
			if (peripheralCapability != null)
			{
				await peripheralCapabilityRespository.DeleteAsync(peripheralCapability);
				ok++;
			}
		}
		return Ok(ok);
	}

	/// <summary>
	/// 获取海康摄像头内置事件
	/// </summary>
	/// <returns></returns>
	[HttpGet("hkevents")]
	public async Task<IActionResult> GetHKEvents(int? peripheralId = null)
	{
		if (!peripheralId.HasValue)
		{
			return Ok((from x in ThermalImagingPeripheralEventProvider.AllExportChannelEvents
				group x by x.Classic into x
				orderby x.Key descending
				select x).ToDictionary((IGrouping<ThermalImagingPeripheralClassic.EventTypes, ThermalImagingPeripheralEventProvider.ChannelEvent> x) => x.Key, (IGrouping<ThermalImagingPeripheralClassic.EventTypes, ThermalImagingPeripheralEventProvider.ChannelEvent> x) => x.ToList()));
		}
		List<ThermalImagingPeripheralEventProvider.ChannelEvent> list = new List<ThermalImagingPeripheralEventProvider.ChannelEvent>();
		foreach (PeripheralCapability item in (from x in peripheralCapabilityRespository.AsQueryable()
			where (int?)x.PeripheralId == peripheralId && !string.IsNullOrEmpty(x.Addition)
			select x).ToList())
		{
			try
			{
				ThermalImagingPeripheralCapabilityAddition thermalImagingPeripheralCapabilityAddition = System.Text.Json.JsonSerializer.Deserialize<ThermalImagingPeripheralCapabilityAddition>(item.Addition, ThermalImagingPeripheralCapabilityAddition.JsonOptions);
				list.Add(new ThermalImagingPeripheralEventProvider.ChannelEvent(item.CapabilityId, item.CapabilityName, 0, thermalImagingPeripheralCapabilityAddition.Code, thermalImagingPeripheralCapabilityAddition.SubCode, thermalImagingPeripheralCapabilityAddition.Type));
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		Dictionary<ThermalImagingPeripheralClassic.EventTypes, List<ThermalImagingPeripheralEventProvider.ChannelEvent>> value2 = (from x in list
			group x by x.Classic into x
			orderby x.Key descending
			select x).ToDictionary((IGrouping<ThermalImagingPeripheralClassic.EventTypes, ThermalImagingPeripheralEventProvider.ChannelEvent> x) => x.Key, (IGrouping<ThermalImagingPeripheralClassic.EventTypes, ThermalImagingPeripheralEventProvider.ChannelEvent> x) => x.ToList());
		return Ok(value2);
	}

	/// <summary>
	/// 获取通道树
	/// </summary>
	/// <returns></returns>
	[HttpGet("channeltree")]
	public async Task<IActionResult> GetChannelTree([FromQuery] bool skipDisable = true, [FromQuery] bool skipNoListen = true, [FromQuery] bool onlyRestore = false)
	{
		return Ok(await peripheralCapabilityRespository.GetChannelTreesAsync(skipDisable, skipNoListen, onlyRestore, peripheralProcesserFactories.Select((IPeripheralProcesserFactory x) => (HandlerId: x.HandlerId, x.GetSupportRestoreCapabilitiesIds().ToList()))));
	}

	/// <summary>
	/// 获取通道树
	/// </summary>
	/// <returns></returns>
	[HttpGet("supportrestore")]
	public async Task<IActionResult> GetSupportRestore()
	{
		List<SupportRestoreItem> list = new List<SupportRestoreItem>();
		foreach (IPeripheralProcesserFactory peripheralProcesserFactory in peripheralProcesserFactories)
		{
			list.Add(new SupportRestoreItem
			{
				HandleId = peripheralProcesserFactory.HandlerId,
				Capabilities = peripheralProcesserFactory.GetSupportRestoreCapabilitiesIds().ToList()
			});
		}
		return Ok(list);
	}

	/// <summary>
	/// 测试连接
	/// </summary>
	/// <param name="handlerId">处理id</param>
	/// <returns></returns>
	[HttpPost("testconnect")]
	public async Task<IActionResult> TestConnect([FromQuery] string handlerId)
	{
		IPeripheralProcesserFactory factory = peripheralProcesserFactories.FirstOrDefault((IPeripheralProcesserFactory x) => x.HandlerId == handlerId);
		if (factory == null)
		{
			return BadRequest("Not support handler id");
		}
		string content = await new StreamReader(Request.Body).ReadToEndAsync();
		return Ok(await (await factory.GetPeripheralEventProviderAsync(HttpContext.RequestServices, HttpContext.RequestAborted)).TestConnectAsync(content, HttpContext.RequestAborted));
	}

	/// <summary>
	/// 设置启用和禁用
	/// </summary>
	/// <param name="id">外设id</param>
	/// <param name="enable">是否启用</param>
	/// <returns></returns>
	[HttpPost("setenable")]
	public async Task<IActionResult> SetEnable([FromBody] SetEnableRequest request)
	{
		return Ok(await peripheralRespository.SetEnableAsync(request.Id, request.Enable));
	}

	/// <summary>
	/// 设置启用和禁用
	/// </summary>
	/// <returns></returns>
	[HttpPost("setlistenall")]
	public async Task<IActionResult> SetListenAll([FromBody] SetListenAllRequest request)
	{
		return Ok(await peripheralRespository.SetListenAsync(request.Id, request.ListenAll));
	}

	/// <summary>
	/// 更新排序 {外设id:排序索引}
	/// </summary>
	/// <param name="sortMap">排序图</param>
	/// <returns></returns>
	[HttpPost("updateSort")]
	public async Task<IActionResult> UpdateSort([FromBody] Dictionary<int, int> sortMap)
	{
		await peripheralRespository.UpdateSortAsync(sortMap);
		return Ok();
	}
}
