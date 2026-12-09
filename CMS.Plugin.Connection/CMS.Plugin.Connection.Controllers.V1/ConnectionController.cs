using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CMS.ConfigDb;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.Repository;
using CMS.Framework.Variable;
using CMS.Plugin.Connection.Models;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Models;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Abstractions.Apis;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiConfigs;
using CMS.Unit.Connection.Models.Dtos.Apis.ApiServiceConfigs;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Dtos.OpcUa;
using CMS.Unit.Connection.Models.Entities;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using CMS.Unit.Variable.Repository.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using Newtonsoft.Json;

namespace CMS.Plugin.Connection.Controllers.V1;

/// <summary>
/// 互联模块
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class ConnectionController : ControllerBase
{
	private readonly IConnectionService _connectionService;

	private readonly IAlarmPointService _alarmPointService;

	private readonly IVariableQueryService _queryVariableService;

	private readonly IProjectServiceRunner _runner;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly IConnectMqttService _connectMqttService;

	private readonly IApiServiceConfigService _apiServiceConfigService;

	private readonly IApiConfigService _apiConfigService;

	private readonly IDBConnectionItemService _dbConnectionItemService;

	private readonly ConfigDbContext _configDbContext;

	private static readonly JsonSerializerOptions previewDataJsonOptions = new JsonSerializerOptions
	{
		Converters = { (System.Text.Json.Serialization.JsonConverter)DateTimeJsonConverter.Instance },
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	/// <summary>
	/// 获取云变量列表
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <returns></returns>
	[HttpGet("{connectionItemId:long}/cloudvariable")]
	[ProducesResponseType(typeof(List<CloudVariableItemDTO>), 200)]
	public async Task<ActionResult<List<CloudVariableItemDTO>>> GetCloudVariables([FromRoute] long connectionItemId)
	{
		VarTag[] allTags = await _queryVariableService.FindTagListAsync();
		List<CloudVariableItem> source = await _connectMqttService.GetItemsByConnectionItemAsync(new long[1] { connectionItemId });
		List<CloudVariableItemDTO> list = new List<CloudVariableItemDTO>();
		foreach (CloudVariableItem cloudVariableItem in source.OrderBy((CloudVariableItem p) => p.AddTime).ToList())
		{
			VarTag tag = allTags?.FirstOrDefault((VarTag p) => p.Name == cloudVariableItem.VariableName);
			list.Add(Cast(cloudVariableItem, tag));
		}
		return Ok(list);
	}

	/// <summary>
	/// 新增/修改云变量
	/// </summary>
	/// <param name="connectionItemId"></param>
	/// <param name="cloudVariableItems"></param>
	/// <returns></returns>
	[HttpPost("{connectionItemId:long}/cloudvariable")]
	[ProducesResponseType(typeof(CloudVariableItemDTO), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddOrUpdateVariableItems([FromRoute] long connectionItemId, [FromBody] List<CloudVariableItemDTO> cloudVariableItems)
	{
		IGrouping<string, CloudVariableItemDTO> grouping = (from p in cloudVariableItems
			group p by p.CouldName).FirstOrDefault((IGrouping<string, CloudVariableItemDTO> p) => p.Count() > 1);
		if (grouping != null && grouping.Count() > 0)
		{
			return BadRequest(grouping.FirstOrDefault().CouldName + "云变量存在相同值");
		}
		List<CloudVariableItem> updateCloudVariableItems = new List<CloudVariableItem>();
		VarTag[] allTags = await _queryVariableService.FindTagListAsync();
		foreach (CloudVariableItemDTO cloudVariableItem in cloudVariableItems)
		{
			(bool, string) tuple = cloudVariableItem.Check();
			if (!tuple.Item1)
			{
				return BadRequest("[" + cloudVariableItem.CouldName + "]" + tuple.Item2);
			}
			List<CloudVariableItem> list = await _connectMqttService.GetItemsByConnectionItemAsync(new long[1] { connectionItemId });
			if (list != null && list.FirstOrDefault((CloudVariableItem p) =>
			{
				if (p.CouldName == cloudVariableItem.CouldName)
				{
					Guid? id = p.Id;
					Guid? id2 = cloudVariableItem.Id;
					if (id.HasValue != id2.HasValue)
					{
						return true;
					}
					if (!id.HasValue)
					{
						return false;
					}
					return id.GetValueOrDefault() != id2.GetValueOrDefault();
				}
				return false;
			}) != null)
			{
				return BadRequest("[" + cloudVariableItem.CouldName + "]在系统中已存在");
			}
			if (allTags.FirstOrDefault((VarTag p) => p.Name == cloudVariableItem.VariableName) == null)
			{
				return BadRequest("[" + cloudVariableItem.CouldName + "]关联变量不存在");
			}
			updateCloudVariableItems.Add(Cast(cloudVariableItem));
		}
		IEnumerable<CloudVariableItem> enumerable = await _connectMqttService.AddOrUpdateCloudVariableItemAsync(updateCloudVariableItems);
		cloudVariableItems.Clear();
		foreach (CloudVariableItem item in enumerable)
		{
			VarTag tag = allTags?.FirstOrDefault((VarTag p) => p.Name == item.VariableName);
			cloudVariableItems.Add(Cast(item, tag));
		}
		return Ok(cloudVariableItems);
	}

	/// <summary>
	/// 删除云变量
	/// </summary>
	/// <param name="connectionItemId"></param>
	/// <param name="ids">云变量ID（可选）</param>
	/// <returns></returns>
	[HttpDelete("{connectionItemId:long}/cloudvariable")]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Delete([FromRoute] long connectionItemId, IEnumerable<Guid?> ids)
	{
		if (ids == null)
		{
			return BadRequest("删除云变量列表为空");
		}
		await _connectMqttService.DeleteAsync(ids);
		return Ok("Delete Success");
	}

	/// <summary>
	/// 导入云变量
	/// </summary>
	/// <param name="files"></param>
	/// <param name="connectionItemId">互联项ID</param>
	/// <returns></returns>
	[HttpPost("cloudvariable")]
	[ProducesResponseType(typeof(string), 200)]
	public async Task<IActionResult> Import([FromForm] long connectionItemId, [FromForm] List<IFormFile> files, [FromServices] IVarTagRepository tagRepository)
	{
		new List<Guid>();
		_ = string.Empty;
		if (files == null || files.Count == 0)
		{
			return BadRequest("文件不能为空");
		}
		if (_connectionService.GetConnectionItemAsync(connectionItemId) == null)
		{
			return BadRequest($"不存在ID为 {connectionItemId} 的互联项");
		}
		List<CloudVariableItem> cloudVariableItems = await _connectMqttService.GetItemsByConnectionItemAsync(new long[1] { connectionItemId });
		using MemoryStream stream = new MemoryStream();
		await files[0].CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		List<CloudVariableItemDTO> list = stream.Query<CloudVariableItemDTO>().ToList();
		if (Enumerable.Count(list) == 0)
		{
			return BadRequest("数据行数为零");
		}
		IGrouping<string, CloudVariableItemDTO> grouping = (from p in list
			group p by p.CouldName).FirstOrDefault((IGrouping<string, CloudVariableItemDTO> p) => p.Count() > 1);
		if (grouping != null && grouping.Count() > 0)
		{
			return BadRequest(grouping.FirstOrDefault().CouldName + "云变量存在相同值");
		}
		List<CloudVariableItem> list2 = new List<CloudVariableItem>();
		int num = 1;
		IQueryable<VarTag> source = tagRepository.AsQueryable();
		foreach (CloudVariableItemDTO d in list)
		{
			num++;
			d.VariableType = VariableTypeConverter.FromString(d.VariableTypeStr);
			(bool, string) tuple = d.Check();
			if (!tuple.Item1)
			{
				return BadRequest($"第{num}行{tuple.Item2}");
			}
			if (source.FirstOrDefault((VarTag o) => o.Name == d.VariableName) == null)
			{
				return BadRequest($"第{num}行[{d.CouldName}]关联变量不存在");
			}
			CloudVariableItem cloudVariableItem = cloudVariableItems.FirstOrDefault((CloudVariableItem p) => p.CouldName == d.CouldName);
			if (cloudVariableItem != null)
			{
				d.Id = cloudVariableItem.Id;
			}
			d.ConnectionItemId = connectionItemId;
			list2.Add(Cast(d));
		}
		await _connectMqttService.AddOrUpdateCloudVariableItemAsync(list2);
		return Ok("导入成功");
	}

	/// <summary>
	/// 导出云变量（指定设备下所有云变量）
	/// </summary>
	/// <param name="connectionItemId">互联项ID</param>
	/// <returns></returns>
	[HttpGet("cloudvariable")]
	[ProducesResponseType(typeof(FileStream), 200)]
	public async Task<IActionResult> Export(long connectionItemId)
	{
		Stream stream = await _connectMqttService.ExportAsync(connectionItemId);
		HttpContext.Response.RegisterForDisposeAsync(stream);
		return File(stream, "application/octet-stream", "上云变量.xlsx");
	}

	private CloudVariableItemDTO Cast(CloudVariableItem cloudVariableItem, VarTag? tag)
	{
		return new CloudVariableItemDTO
		{
			ConnectionItemId = cloudVariableItem.ConnectionItemId,
			CouldName = cloudVariableItem.CouldName,
			DataType = ((tag == null) ? "" : VariableDataTypeConverter.ToTypeString(tag.DataType)),
			Desc = tag?.Description,
			Id = cloudVariableItem.Id,
			VariableName = cloudVariableItem.VariableName,
			VariableType = tag?.Type
		};
	}

	private CloudVariableItem Cast(CloudVariableItemDTO cloudVariableItem)
	{
		return new CloudVariableItem
		{
			Id = cloudVariableItem.Id,
			ConnectionItemId = cloudVariableItem.ConnectionItemId,
			CouldName = cloudVariableItem.CouldName,
			VariableName = cloudVariableItem.VariableName
		};
	}

	public ConnectionController(IConnectionService connectionService, IAlarmPointService alarmPointService, IVariableQueryService queryVariableService, IProjectServiceRunner runner, IVariableTypeDeterminer variableTypeDeterminer, IConnectMqttService connectMqttService, IApiServiceConfigService apiServiceConfigService, IApiConfigService apiConfigService, IDBConnectionItemService dbConnectionItemService, ConfigDbContext configDbContext)
	{
		_variableTypeDeterminer = variableTypeDeterminer;
		_connectMqttService = connectMqttService;
		_apiServiceConfigService = apiServiceConfigService;
		_apiConfigService = apiConfigService;
		_connectionService = connectionService;
		_alarmPointService = alarmPointService;
		_queryVariableService = queryVariableService;
		_runner = runner;
		_dbConnectionItemService = dbConnectionItemService;
		_configDbContext = configDbContext;
	}

	/// <summary>
	/// 获取互联项树
	/// </summary>
	/// <returns></returns>
	[HttpGet("tree")]
	[ProducesResponseType(typeof(List<ConnectionNode>), 200)]
	public async Task<IActionResult> GetConnectionTree()
	{
		return Ok(await GetConnectionItemTreeAsync());
	}

	/// <summary>
	/// 启用/禁用
	/// </summary>
	/// <param name="type">节点类型:1=互联项,2=数据表,3=Mqtt</param>
	/// <param name="id">节点id</param>
	/// <param name="operation">操作类型(忽略大小写):on=启用,off=禁用</param>
	/// <returns></returns>
	[HttpPut("switch/{type}/{id:long}/{operation}")]
	[ProducesResponseType(typeof(List<ConnectionNode>), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SwitchStatus(int type, long id, string operation)
	{
		switch (type)
		{
		case 5:
		case 50:
		case 51:
			return Ok(await DBConnectionItemSwitchStatus(type, id, operation));
		case 1:
		{
			string text = operation;
			List<TableItem> source;
			if (!(text == "on"))
			{
				if (!(text == "off"))
				{
					break;
				}
				source = await _connectionService.GetTableItemsAsync(new long[1] { id });
				await _connectionService.ChangeStatusTableItemsAsync(isBackground: false, isTest: false, source.Select((TableItem o) => o.Id).ToArray(), StatusType.Disabled);
				await _runner.ReloadConnectionPipelineServiceAsync();
				return Ok(await GetConnectionItemTreeAsync(id));
			}
			source = await _connectionService.GetTableItemsAsync(new long[1] { id });
			await _connectionService.ChangeStatusTableItemsAsync(isBackground: false, isTest: false, source.Select((TableItem o) => o.Id).ToArray(), StatusType.Active);
			await _runner.ReloadConnectionPipelineServiceAsync();
			return Ok(await GetConnectionItemTreeAsync(id));
		}
		case 2:
		{
			string text = operation;
			if (!(text == "on"))
			{
				if (!(text == "off"))
				{
					break;
				}
				await _connectionService.ChangeStatusTableItemsAsync(isBackground: false, isTest: false, new long[1] { id }, StatusType.Disabled);
				await _runner.ReloadConnectionPipelineServiceAsync();
				return Ok(await GetTableItemTreeAsync(id));
			}
			await _connectionService.ChangeStatusTableItemsAsync(isBackground: false, isTest: false, new long[1] { id }, StatusType.Active);
			await _runner.ReloadConnectionPipelineServiceAsync();
			return Ok(await GetTableItemTreeAsync(id));
		}
		case 3:
		{
			string text = operation;
			if (!(text == "on"))
			{
				if (!(text == "off"))
				{
					break;
				}
				await _connectionService.UpdateConnectionItemAsync(id, (ConnectionItem connectionItem) =>
				{
					connectionItem.Status = StatusType.Disabled;
					return Task.FromResult(result: true);
				});
				await _runner.ReloadConnectionUpCloudServiceAsync();
				return Ok(await GetConnectionItemTreeAsync(id));
			}
			await _connectionService.UpdateConnectionItemAsync(id, (ConnectionItem connectionItem) =>
			{
				connectionItem.Status = StatusType.Active;
				return Task.FromResult(result: true);
			});
			await _runner.ReloadConnectionUpCloudServiceAsync();
			return Ok(await GetConnectionItemTreeAsync(id));
		}
		case 6:
		{
			string text = operation;
			if (!(text == "on"))
			{
				if (!(text == "off"))
				{
					break;
				}
				await _connectionService.UpdateConnectionItemAsync(id, (ConnectionItem connectionItem) =>
				{
					connectionItem.Status = StatusType.Disabled;
					return Task.FromResult(result: true);
				});
				return Ok(await GetConnectionItemTreeAsync(id));
			}
			await _connectionService.UpdateConnectionItemAsync(id, (ConnectionItem connectionItem) =>
			{
				connectionItem.Status = StatusType.Active;
				return Task.FromResult(result: true);
			});
			return Ok(await GetConnectionItemTreeAsync(id));
		}
		}
		return BadRequest("Request content is illegal!");
	}

	/// <summary>
	/// 修改名称
	/// </summary>
	/// <param name="type">节点类型:1=互联项,2=数据表,3=Mqtt</param>
	/// <param name="id">节点id</param>
	/// <param name="name">命名</param>
	/// <returns></returns>
	[HttpPut("rename/{type}/{id:long}/{name}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> Rename(int type, long id, string name)
	{
		switch (type)
		{
		case 50:
		case 51:
		{
			ItemNameUpdateIDto inDto = new ItemNameUpdateIDto
			{
				ItemId = id,
				ItemName = name
			};
			await _dbConnectionItemService.ItemNameUpdate(inDto);
			break;
		}
		case 1:
		case 3:
		case 5:
		case 6:
			if (await _connectionService.AnyConnectionItemAsync((ConnectionItem o) => o.Name.Equals(name) && o.Id != id))
			{
				return BadRequest("互联名称已存在, 请重新输入");
			}
			await _connectionService.UpdateConnectionItemAsync(id, (ConnectionItem connectionItem) =>
			{
				connectionItem.Name = name;
				return Task.FromResult(result: true);
			});
			break;
		case 2:
			if (await _connectionService.AnyTableItemAsync((TableItem o) => o.Name.Equals(name) && o.Id != id))
			{
				return BadRequest("数据表名称重复, 请重新输入");
			}
			await _connectionService.RenameTableItemAsync(id, name);
			break;
		}
		return Ok();
	}

	/// <summary>
	/// 查看配置(互联项)
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <returns></returns>
	[HttpGet("{connectionItemId:long}/config")]
	[ProducesResponseType(typeof(ConnectionItemConfigurationDTO), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> ConnectionItemConfiguration(long connectionItemId)
	{
		ConnectionItem connectionItem = await _connectionService.GetConnectionItemAsync(connectionItemId);
		if (connectionItem == null)
		{
			return BadRequest($"互联项ID:{connectionItemId}不存在, 请刷新页面重试");
		}
		return BuildReturn(connectionItem);
	}

	private IActionResult BuildReturn(ConnectionItem? connectionItem)
	{
		dynamic val = BuilderConnectionItem(connectionItem);
		if (val == null)
		{
			return BadRequest($"互联项ID:{connectionItem.Id}不存在mqtt配置, 请刷新页面重试");
		}
		return Ok(val);
	}

	/// <summary>
	/// 保存配置(互联项)
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="connectionItemConfigurationDTO"></param>
	/// <returns></returns>
	[HttpPut("{connectionItemId:long}/config")]
	[ProducesResponseType(typeof(ConnectionItemConfigurationDTO), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SaveConnectionItemConfiguration(long connectionItemId, ConnectionItemConfigurationDTO connectionItemConfigurationDTO)
	{
		(bool, string?) result = (true, null);
		string tip = "";
		await _connectionService.UpdateConnectionItemAsync(connectionItemId, async (ConnectionItem connectionItem2) =>
		{
			switch (connectionItem2.ConnectionType)
			{
			case ConnectionType.Database:
			case ConnectionType.DBConnection:
				result = connectionItemConfigurationDTO.Check(connectionItem2.DatabaseType);
				if (!result.Item1)
				{
					return result.Item1;
				}
				connectionItemConfigurationDTO.Update(connectionItem2);
				result = await _connectionService.ConnectionTestAsync(connectionItem2.DatabaseType, connectionItem2.AuthenticationType, connectionItem2.Server, connectionItem2.Port, connectionItem2.Database, connectionItem2.DatabasePath, connectionItem2.UserName, connectionItem2.Password);
				break;
			case ConnectionType.Mqtt:
				switch (connectionItemConfigurationDTO.MqttType)
				{
				case MqttType.Slm:
					result = connectionItemConfigurationDTO.CheckSlm();
					if (!result.Item1)
					{
						return result.Item1;
					}
					connectionItemConfigurationDTO.Update(connectionItem2);
					tip = (_connectMqttService.IsManaged() ? "" : "请在主页-授权-SLM平台对接完成获取授权操作，否则数据无法上传至SLM");
					break;
				case MqttType.Mqtt_V5:
					result = connectionItemConfigurationDTO.CheckMqtt();
					if (!result.Item1)
					{
						return result.Item1;
					}
					connectionItemConfigurationDTO.Update(connectionItem2);
					break;
				}
				break;
			case ConnectionType.OpcUa:
				result = connectionItemConfigurationDTO.CheckOpcUa();
				if (!result.Item1)
				{
					return result.Item1;
				}
				connectionItemConfigurationDTO.Update(connectionItem2);
				break;
			}
			if (!result.Item1)
			{
				result.Item2 = "保存失败: " + result.Item2;
				return result.Item1;
			}
			if (await _connectionService.AnyConnectionItemAsync((ConnectionItem o) => o.Name.Equals(connectionItem2.Name) && o.Id != connectionItem2.Id))
			{
				result.Item1 = false;
				result.Item2 = "互联名称已存在, 请重新输入";
				return result.Item1;
			}
			return result.Item1;
		});
		if (!result.Item1)
		{
			return BadRequest(result.Item2);
		}
		ConnectionItem connectionItem = await _connectionService.GetConnectionItemAsync(connectionItemId);
		dynamic val = BuilderConnectionItem(connectionItem);
		if (val == null)
		{
			return BadRequest($"互联项ID:{connectionItem.Id}不存在mqtt配置, 请刷新页面重试");
		}
		return Ok(new
		{
			data = (object)val,
			message = tip
		});
	}

	/// <summary>
	/// 查看配置(数据表)
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}/config")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> TableItemConfiguration(long tableItemId)
	{
		TableItem tableItem = await _connectionService.GetTableItemAsync(tableItemId);
		if (tableItem == null)
		{
			return BadRequest($"数据表ID:{tableItemId}不存在, 请刷新页面重试");
		}
		List<string> databaseTableNames = await _connectionService.GetDatabaseTableNamesAsync(tableItem.ConnectionItemId);
		List<string> list = ((databaseTableNames == null || !databaseTableNames.Any()) ? new List<string>() : (await _connectionService.GetDatabaseTableFieldNamesAsync(tableItem.ConnectionItemId, databaseTableNames.First())));
		List<string> databaseTableFieldNames = list;
		return Ok(new
		{
			IsBasic = tableItem.IsBasic,
			DatabaseTableNames = databaseTableNames,
			DatabaseTableFieldNames = databaseTableFieldNames,
			QuerySql = tableItem.QuerySql
		});
	}

	/// <summary>
	/// 删除
	/// </summary>
	/// <param name="type">节点类型:1=互联项,2=数据表,3=Mqtt</param>
	/// <param name="id">节点id</param>
	/// <returns></returns>
	[HttpDelete("{type}/{id:long}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> Delete(int type, long id)
	{
		switch (type)
		{
		case 5:
		case 50:
		case 51:
		{
			bool isParentNode = type == 5;
			await _dbConnectionItemService.Delete(id, isParentNode);
			break;
		}
		case 1:
			await _connectionService.DeleteConnectionItemAsync(id);
			await _runner.ReloadConnectionPipelineServiceAsync();
			break;
		case 2:
			await _connectionService.DeleteTableItemAsync(id);
			await _runner.ReloadConnectionPipelineServiceAsync();
			break;
		case 3:
			await _connectionService.DeleteConnectionItemAsync(id);
			await _runner.ReloadConnectionUpCloudServiceAsync();
			break;
		}
		return Ok();
	}

	/// <summary>
	/// 创建副本
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <param name="createReplicasDTO"></param>
	/// <returns></returns>
	[HttpPost("table/{tableItemId:long}/copy")]
	[ProducesResponseType(typeof(TableItem), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> CreateReplicas([FromRoute] long tableItemId, [FromBody] CreateReplicasDTO createReplicasDTO)
	{
		if (string.IsNullOrWhiteSpace(createReplicasDTO.Name))
		{
			return BadRequest("请填写副本表名称");
		}
		TableItem replicas = await _connectionService.CreateReplicasAsync(tableItemId, createReplicasDTO.Name);
		await _runner.ReloadConnectionPipelineServiceAsync();
		return Ok(replicas);
	}

	/// <summary>
	/// 测试连接
	/// </summary>
	/// <param name="connectionItemDTO"></param>
	/// <returns></returns>
	[HttpPost("test")]
	[ProducesResponseType(typeof(string), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> TestConnectionItem([FromBody] ConnectionItemDTO connectionItemDTO)
	{
		(bool, string) tuple = connectionItemDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		switch (connectionItemDTO.ConnectionType)
		{
		case ConnectionType.Database:
		case ConnectionType.DBConnection:
		{
			(bool, string) tuple2 = await _connectionService.ConnectionTestAsync(connectionItemDTO.DatabaseType.GetValueOrDefault(), connectionItemDTO.AuthenticationType, connectionItemDTO.Server, connectionItemDTO.Port, connectionItemDTO.Database, connectionItemDTO.DatabasePath, connectionItemDTO.UserName, connectionItemDTO.Password);
			if (!tuple2.Item1)
			{
				return BadRequest("连接失败: " + tuple2.Item2);
			}
			break;
		}
		case ConnectionType.Mqtt:
		{
			string serverName = connectionItemDTO.ServerName;
			int port = connectionItemDTO.Port.Value;
			string cloudDeviceId = connectionItemDTO.CloudDeviceId;
			string originalSecret = connectionItemDTO.OriginalSecret;
			if (connectionItemDTO.MqttType == MqttType.Slm)
			{
				UpCloudServiceOptions upCloudServiceOptions = _connectMqttService.GetUpCloudServiceOptions();
				cloudDeviceId = upCloudServiceOptions.CloudDeviceId;
				originalSecret = upCloudServiceOptions.OriginalSecret;
				serverName = upCloudServiceOptions.ServerName;
				int.TryParse(upCloudServiceOptions.Port, out var result);
				port = result;
			}
			MqttClientHelper mqttClientHelper = new MqttClientHelper();
			bool flag = mqttClientHelper.ConnectResult(serverName, port, cloudDeviceId, originalSecret);
			mqttClientHelper.Close();
			if (!flag)
			{
				return BadRequest("测试连接失败");
			}
			break;
		}
		}
		return Ok("测试连接成功");
	}

	/// <summary>
	/// 测试连接(编辑界面)
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="connectionItemConfigurationDTO"></param>
	/// <returns></returns>
	[HttpPost("test/{connectionItemId:long}")]
	[ProducesResponseType(typeof(string), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> TestConnectionItem(long connectionItemId, ConnectionItemConfigurationDTO connectionItemConfigurationDTO)
	{
		ConnectionItem connectionItem = await _connectionService.GetConnectionItemAsync(connectionItemId);
		if (connectionItem == null)
		{
			return BadRequest($"互联项ID:{connectionItemId}不存在, 请刷新页面重试");
		}
		_ = (true, "");
		switch (connectionItem.ConnectionType)
		{
		case ConnectionType.Database:
		case ConnectionType.DBConnection:
		{
			(bool, string) tuple = connectionItemConfigurationDTO.Check(connectionItem.DatabaseType);
			if (!tuple.Item1)
			{
				return BadRequest(tuple.Item2);
			}
			connectionItemConfigurationDTO.Update(connectionItem);
			tuple = await _connectionService.ConnectionTestAsync(connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName, connectionItem.Password);
			if (!tuple.Item1)
			{
				return BadRequest("连接失败: " + tuple.Item2);
			}
			break;
		}
		case ConnectionType.Mqtt:
		{
			string serverName = connectionItemConfigurationDTO.ServerName;
			int port = connectionItemConfigurationDTO.Port.Value;
			string cloudDeviceId = connectionItemConfigurationDTO.CloudDeviceId;
			string originalSecret = connectionItemConfigurationDTO.OriginalSecret;
			switch (connectionItemConfigurationDTO.MqttType)
			{
			case MqttType.Slm:
			{
				(bool, string) tuple = connectionItemConfigurationDTO.CheckSlm();
				if (!tuple.Item1)
				{
					return BadRequest(tuple.Item2);
				}
				UpCloudServiceOptions upCloudServiceOptions = _connectMqttService.GetUpCloudServiceOptions();
				cloudDeviceId = upCloudServiceOptions.CloudDeviceId;
				originalSecret = upCloudServiceOptions.OriginalSecret;
				serverName = upCloudServiceOptions.ServerName;
				int.TryParse(upCloudServiceOptions.Port, out var result);
				port = result;
				break;
			}
			case MqttType.Mqtt_V5:
			{
				(bool, string) tuple = connectionItemConfigurationDTO.CheckMqtt();
				if (!tuple.Item1)
				{
					return BadRequest(tuple.Item2);
				}
				break;
			}
			}
			MqttClientHelper mqttClientHelper = new MqttClientHelper();
			bool flag = mqttClientHelper.ConnectResult(serverName, port, cloudDeviceId, originalSecret);
			mqttClientHelper.Close();
			if (!flag)
			{
				return BadRequest("测试连接失败");
			}
			break;
		}
		}
		return Ok("测试连接成功");
	}

	/// <summary>
	/// 新增互联项
	/// </summary>
	/// <param name="connectionItemDTO"></param>
	/// <returns></returns>
	[HttpPost]
	[ProducesResponseType(typeof(ConnectionItem), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddConnectionItem([FromBody] ConnectionItemDTO connectionItemDTO)
	{
		(bool, string) tuple = connectionItemDTO.Check();
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		string tip = "";
		if (connectionItemDTO.ConnectionType == ConnectionType.Mqtt && connectionItemDTO.MqttType == MqttType.Slm)
		{
			if (await _connectionService.GetSlmConnectionItem() != null)
			{
				return BadRequest("只允许添加一个SLM平台互联项");
			}
			tip = (_connectMqttService.IsManaged() ? "" : "请在主页-授权-SLM平台对接完成获取授权操作，否则数据无法上传至SLM");
		}
		string configParams = null;
		if (connectionItemDTO.ConnectionType.HasValue && connectionItemDTO.ConnectionType == ConnectionType.Database)
		{
			(bool, string) tuple2 = await _connectionService.ConnectionTestAsync(connectionItemDTO.DatabaseType.GetValueOrDefault(), connectionItemDTO.AuthenticationType, connectionItemDTO.Server, connectionItemDTO.Port, connectionItemDTO.Database, connectionItemDTO.DatabasePath, connectionItemDTO.UserName, connectionItemDTO.Password);
			if (!tuple2.Item1)
			{
				return BadRequest("连接失败: " + tuple2.Item2);
			}
		}
		else
		{
			configParams = JsonConvert.SerializeObject(new { connectionItemDTO.ServerName, connectionItemDTO.Port, connectionItemDTO.MqttType, connectionItemDTO.CloudDeviceId, connectionItemDTO.OriginalSecret, connectionItemDTO.PushType, connectionItemDTO.TimingPeriod, connectionItemDTO.ChangingPeriod });
		}
		if (await _connectionService.AnyConnectionItemAsync((ConnectionItem o) => o.Name.Equals(connectionItemDTO.Name)))
		{
			return BadRequest("互联名称已存在, 请重新输入");
		}
		return Ok(new
		{
			data = (object)BuilderConnectionItem(await _connectionService.AddConnectionItemAsync(connectionItemDTO.Name ?? string.Empty, connectionItemDTO.ConnectionType.GetValueOrDefault(), connectionItemDTO.DatabaseType.GetValueOrDefault(), connectionItemDTO.AuthenticationType, connectionItemDTO.Server, connectionItemDTO.Port, connectionItemDTO.Database, connectionItemDTO.DatabasePath, connectionItemDTO.UserName, connectionItemDTO.Password, configParams)),
			message = tip
		});
	}

	/// <summary>
	/// 获取数据库表
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <returns></returns>
	[HttpGet("{connectionItemId:long}/databasetable")]
	[ProducesResponseType(typeof(List<string>), 200)]
	public async Task<ActionResult<List<string>>> GetDatabaseTableNames([FromRoute] long connectionItemId)
	{
		return Ok(await _connectionService.GetDatabaseTableNamesAsync(connectionItemId));
	}

	/// <summary>
	/// 获取数据库表字段
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="name">数据库表名</param>
	/// <returns></returns>
	[HttpGet("{connectionItemId:long}/databasetable/{name}/field")]
	[ProducesResponseType(typeof(List<string>), 200)]
	public async Task<ActionResult<List<string>>> GetDatabaseTableFieldNames([FromRoute] long connectionItemId, [FromRoute] string name)
	{
		return Ok(await _connectionService.GetDatabaseTableFieldNamesAsync(connectionItemId, name));
	}

	/// <summary>
	/// 预览
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="previewDTO"></param>
	/// <returns></returns>
	[HttpPost("{connectionItemId:long}/preview")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> Preview([FromRoute] long connectionItemId, [FromBody] PreviewDTO previewDTO)
	{
		if (previewDTO.Limited < 1)
		{
			return BadRequest("预览行数必须为正整数");
		}
		if (previewDTO.IsBasic)
		{
			if (string.IsNullOrWhiteSpace(previewDTO.DatabaseTableName))
			{
				return BadRequest("请选择表名");
			}
			(List<string>, List<object>) tuple = await _connectionService.PreviewAsync(previewDTO.DatabaseTableName, connectionItemId, previewDTO.Limited);
			return new JsonResult(new
			{
				headers = tuple.Item1,
				data = tuple.Item2
			}, previewDataJsonOptions);
		}
		if (string.IsNullOrWhiteSpace(previewDTO.QuerySql))
		{
			return BadRequest("请填写查询sql语句");
		}
		(bool, string, List<string>, List<object>) tuple2 = await _connectionService.PreviewAsync(connectionItemId, previewDTO.QuerySql, previewDTO.Limited);
		if (!tuple2.Item1)
		{
			return BadRequest(tuple2.Item2);
		}
		return new JsonResult(new
		{
			headers = tuple2.Item3,
			data = tuple2.Item4
		}, previewDataJsonOptions);
	}

	/// <summary>
	/// 检查sql语句
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="checkSqlDTO"></param>
	/// <returns></returns>
	[HttpPost("{connectionItemId:long}/checksql")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> CheckQuerySql([FromRoute] long connectionItemId, [FromBody] CheckSqlDTO checkSqlDTO)
	{
		if (string.IsNullOrWhiteSpace(checkSqlDTO.QuerySql))
		{
			return BadRequest("请填写查询sql语句");
		}
		(bool, string) tuple = await _connectionService.CheckSqlAsync(connectionItemId, checkSqlDTO.QuerySql);
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		return Ok();
	}

	/// <summary>
	/// 新增数据表
	/// </summary>
	/// <param name="connectionItemId">互联项主键id</param>
	/// <param name="addTableItemDTO"></param>
	/// <returns></returns>
	[HttpPost("{connectionItemId}/table")]
	[ProducesResponseType(typeof(TableItem), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> AddTableItem([FromRoute] long connectionItemId, [FromBody] AddTableItemDTO addTableItemDTO)
	{
		if (string.IsNullOrWhiteSpace(addTableItemDTO.Name))
		{
			return BadRequest("请填写数据表名称");
		}
		if (await _connectionService.AnyTableItemAsync((TableItem o) => o.Name.Equals(addTableItemDTO.Name)))
		{
			return BadRequest("数据表名称重复, 请重新输入");
		}
		(bool, string, TableItem) tuple;
		if (addTableItemDTO.IsBasic)
		{
			if (string.IsNullOrWhiteSpace(addTableItemDTO.DatabaseTableName))
			{
				return BadRequest("请选择表名");
			}
			tuple = await _connectionService.AddTableItemAsync(connectionItemId, addTableItemDTO.Name, addTableItemDTO.DatabaseTableName);
		}
		else
		{
			if (string.IsNullOrWhiteSpace(addTableItemDTO.QuerySql))
			{
				return BadRequest("请填写SQL");
			}
			tuple = await _connectionService.AddTableItemAsync(addTableItemDTO.Name, connectionItemId, addTableItemDTO.QuerySql);
		}
		if (!tuple.Item1)
		{
			return BadRequest(tuple.Item2);
		}
		return Ok(tuple.Item3);
	}

	/// <summary>
	/// 获取数据表字段
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}/field")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> GetTableItemFields([FromRoute] long tableItemId)
	{
		return Ok((await _connectionService.GetTableItemAsync(tableItemId))?.Fields?.Select((TableItemField o) => new
		{
			DisplayName = o.DisplayName,
			DatabaseTypeName = o.DatabaseTypeName,
			IsValueType = (o.isValueType || o.DataTypeName.Equals("datetime", StringComparison.CurrentCultureIgnoreCase) || o.DataTypeName.Equals("date", StringComparison.CurrentCultureIgnoreCase) || o.DataTypeName.Equals("time", StringComparison.CurrentCultureIgnoreCase))
		}));
	}

	/// <summary>
	/// 删除数据表映射关系
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <param name="tableItemMappingDTO"></param>
	/// <returns></returns>
	[HttpDelete("table/{tableItemId:long}/map")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> DeleteTableItemMappings([FromRoute] long tableItemId, [FromBody] TableItemMappingDTO tableItemMappingDTO)
	{
		if (tableItemMappingDTO.Fields == null || !tableItemMappingDTO.Fields.Any())
		{
			return BadRequest("请选择删除项");
		}
		await _connectionService.DeleteTableItemMappingsAsync(tableItemId, tableItemMappingDTO.Fields);
		await _runner.ReloadConnectionPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 数据表触发设置保存
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <param name="tableItemTriggerDTO"></param>
	/// <returns></returns>
	[HttpPut("table/{tableItemId:long}/trigger/save")]
	public async Task<IActionResult> SaveTableItemTriggers([FromRoute] long tableItemId, [FromBody] List<TableItemTriggerDTO> tableItemTriggerDTOs)
	{
		List<TableItemTrigger> list = new List<TableItemTrigger>();
		foreach (TableItemTriggerDTO tableItemTriggerDTO in tableItemTriggerDTOs)
		{
			TriggerType result = (Enum.TryParse<TriggerType>(tableItemTriggerDTO.TriggerType.ToString(), out result) ? result : TriggerType.None);
			switch (result)
			{
			case TriggerType.定时触发:
			{
				if (!DateTime.TryParse(tableItemTriggerDTO.EffectiveDateTime, out var result4))
				{
					return BadRequest("请填写触发时间");
				}
				if (tableItemTriggerDTO.FrequencyValue < 1)
				{
					return BadRequest("重复频率不能少于1");
				}
				if (tableItemTriggerDTO.FrequencyValue > 9999)
				{
					return BadRequest("重复频率不能大于9999");
				}
				if (tableItemTriggerDTO.MatchAll && string.IsNullOrWhiteSpace(tableItemTriggerDTO.Condition))
				{
					return BadRequest("触发动作不能为空");
				}
				list.Add(new TableItemTrigger
				{
					TableItemId = tableItemId,
					TriggerType = result,
					EffectiveDateTime = result4,
					FrequencyValue = tableItemTriggerDTO.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(tableItemTriggerDTO.FrequencyUnit.ToString(), out var result5) ? result5 : TimeUnit.Unknow),
					MatchAll = tableItemTriggerDTO.MatchAll,
					Condition = tableItemTriggerDTO.Condition
				});
				break;
			}
			case TriggerType.变量触发:
			{
				if (string.IsNullOrWhiteSpace(tableItemTriggerDTO.Condition))
				{
					return BadRequest("触发动作不能为空");
				}
				if (tableItemTriggerDTO.FrequencyCheck)
				{
					if (tableItemTriggerDTO.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (tableItemTriggerDTO.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new TableItemTrigger
				{
					TableItemId = tableItemId,
					TriggerType = result,
					Condition = tableItemTriggerDTO.Condition,
					ConditionDetail = (Enum.TryParse<ConditionDetail>(tableItemTriggerDTO.ConditionDetail.ToString(), out var result6) ? result6 : ConditionDetail.Unknow),
					MatchAll = tableItemTriggerDTO.MatchAll,
					FrequencyCheck = tableItemTriggerDTO.FrequencyCheck,
					FrequencyValue = tableItemTriggerDTO.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(tableItemTriggerDTO.FrequencyUnit.ToString(), out var result7) ? result7 : TimeUnit.Unknow)
				});
				break;
			}
			case TriggerType.报警触发:
			{
				if (tableItemTriggerDTO.AlarmPointIds == null || !tableItemTriggerDTO.AlarmPointIds.Any())
				{
					return BadRequest("请选择报警点");
				}
				if (tableItemTriggerDTO.FrequencyCheck)
				{
					if (tableItemTriggerDTO.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (tableItemTriggerDTO.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new TableItemTrigger
				{
					TableItemId = tableItemId,
					TriggerType = result,
					AlarmPointIds = tableItemTriggerDTO.AlarmPointIds.Distinct().ToArray(),
					FrequencyCheck = tableItemTriggerDTO.FrequencyCheck,
					FrequencyValue = tableItemTriggerDTO.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(tableItemTriggerDTO.FrequencyUnit.ToString(), out var result3) ? result3 : TimeUnit.Unknow)
				});
				break;
			}
			case TriggerType.外设触发:
			{
				if (tableItemTriggerDTO.DeviceData == null || tableItemTriggerDTO.DeviceData.Count == 0)
				{
					return BadRequest("请选择外设");
				}
				if (tableItemTriggerDTO.FrequencyCheck)
				{
					if (tableItemTriggerDTO.FrequencyValue < 1)
					{
						return BadRequest("重复频率不能少于1");
					}
					if (tableItemTriggerDTO.FrequencyValue > 9999)
					{
						return BadRequest("重复频率不能大于9999");
					}
				}
				list.Add(new TableItemTrigger
				{
					TableItemId = tableItemId,
					TriggerType = result,
					AlarmPointIds = tableItemTriggerDTO.AlarmPointIds.Distinct().ToArray(),
					FrequencyCheck = tableItemTriggerDTO.FrequencyCheck,
					FrequencyValue = tableItemTriggerDTO.FrequencyValue,
					FrequencyUnit = (Enum.TryParse<TimeUnit>(tableItemTriggerDTO.FrequencyUnit.ToString(), out var result2) ? result2 : TimeUnit.Unknow),
					DeviceData = tableItemTriggerDTO.DeviceData
				});
				break;
			}
			}
		}
		await _connectionService.SetTableItemTriggersAsync(tableItemId, list);
		await _runner.ReloadConnectionPipelineServiceAsync();
		return Ok();
	}

	/// <summary>
	/// 数据表明细保存
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <param name="saveTableItemDTO"></param>
	/// <returns></returns>
	[HttpPut("table/{tableItemId:long}/save")]
	[ProducesResponseType(typeof(TableItem), 200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> SaveTableItem([FromRoute] long tableItemId, [FromBody] SaveTableItemDTO saveTableItemDTO)
	{
		IConnectionService connectionService = _connectionService;
		TableItemDetail tableItemDetail = new TableItemDetail
		{
			ActionType = saveTableItemDTO.ActionType
		};
		Filter[][]? filters = saveTableItemDTO.Filters;
		tableItemDetail.Filters = ((filters != null) ? ((IEnumerable<Filter[]>)filters).Select((Func<Filter[], ICollection<TableItemDetailFilter>>)((Filter[] o) => o.Select((Filter p) => new TableItemDetailFilter
		{
			DisplayName = p.Field,
			LogicalOperatorType = p.OperatorType,
			Operand = p.Operand,
			IsVariable = p.IsVariable
		}).ToList())).ToList() : null);
		tableItemDetail.Sorts = saveTableItemDTO.Sorts?.Select((Sort o) => new TableItemDetailSort
		{
			DisplayName = o.Field,
			SortType = o.SortType
		}).ToList();
		tableItemDetail.Mapping = new TableItemDetailMapping
		{
			PendingDisplayNameRelativeVariable = saveTableItemDTO.Mappings?.Select((Mapping o) => (Field: o.Field, RelativeVariable: o.RelativeVariable)).ToList()
		};
		(bool, string?, TableItem?) result = await connectionService.SetTableItemAsync(tableItemId, tableItemDetail);
		if (!result.Item1)
		{
			return BadRequest(result.Item2);
		}
		await _runner.ReloadConnectionPipelineServiceAsync();
		return Ok(result.Item3);
	}

	/// <summary>
	/// 获取数据表
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> GetTableItem([FromRoute] long tableItemId)
	{
		(bool, string, TableItem) tuple = await _connectionService.SaveAndCheckTableItemAsync(tableItemId);
		TableItem item = tuple.Item3;
		var enumerable = item?.Detail?.Mapping?.IoMappings?.Select((TableItemDetailIOMapping o) => new
		{
			Field = o.DisplayName,
			RelativeVariable = o.RelativeVariable,
			DataType = VariableDataTypeConverter.ToTypeString(o.DataType),
			Order = o.Order
		});
		var enumerable2 = item?.Detail?.Mapping?.InnerMappings?.Select((TableItemDetailInnerMapping o) => new
		{
			Field = o.DisplayName,
			RelativeVariable = o.RelativeVariable,
			DataType = VariableDataTypeConverter.ToTypeString(o.DataType),
			Order = o.Order
		});
		var enumerable3 = item?.Detail?.Mapping?.SystemMappings?.Select((TableItemDetailSystemMapping o) => new
		{
			Field = o.DisplayName,
			RelativeVariable = o.RelativeVariable,
			DataType = VariableDataTypeConverter.ToTypeString(o.DataType),
			Order = o.Order
		});
		ConnectionController connectionController = this;
		string name = item?.Name;
		object detail;
		if (item?.Detail != null)
		{
			ActionType actionType = item.Detail.ActionType;
			ICollection<ICollection<TableItemDetailFilter>>? filters = item.Detail.Filters;
			IEnumerable<IEnumerable<Filter>> filters2 = ((filters != null) ? filters.Select((ICollection<TableItemDetailFilter> o) => o.Select((TableItemDetailFilter p) => new Filter(p.DisplayName, p.LogicalOperatorType, p.Operand, p.IsVariable))) : null);
			IEnumerable<Sort> sorts = item.Detail.Sorts?.Select((TableItemDetailSort o) => new Sort(o.DisplayName, o.SortType));
			object obj;
			if (enumerable != null)
			{
				if (enumerable2 != null)
				{
					obj = ((enumerable3 == null) ? enumerable.Concat(enumerable2) : enumerable.Concat(enumerable2).Concat(enumerable3));
				}
				else
				{
					obj = ((enumerable3 == null) ? enumerable : enumerable.Concat(enumerable3));
				}
			}
			else if (enumerable2 != null)
			{
				obj = ((enumerable3 == null) ? enumerable2 : enumerable2.Concat(enumerable3));
			}
			else
			{
				obj = ((enumerable3 == null) ? null : enumerable3);
			}
			detail = new
			{
				ActionType = actionType,
				Filters = filters2,
				Sorts = sorts,
				Mappings = ((obj != null) ? ((IEnumerable<dynamic>)obj).OrderBy((Func<dynamic, object>)(o => o.Order)) : null)
			};
		}
		else
		{
			detail = null;
		}
		return connectionController.Ok(new
		{
			Name = name,
			Detail = detail,
			Status = item?.Status,
			ErrorMsg = item?.LastErrorMsg,
			IsSucceed = tuple.Item1,
			Tips = tuple.Item2
		});
	}

	/// <summary>
	/// 获取数据表触发设置
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}/trigger")]
	public async Task<IActionResult> GetTableItemTriggers([FromRoute] long tableItemId)
	{
		List<TableItemTrigger> tableItemTriggers = await _connectionService.GetTableItemTriggersAsync(tableItemId);
		IEnumerable<Guid> source = tableItemTriggers.Where((TableItemTrigger o) => o.TriggerType == TriggerType.报警触发 && o.AlarmPointIds != null).SelectMany((TableItemTrigger o) => o.AlarmPointIds);
		IEnumerable<AlarmPoint> alarmPoints = await _alarmPointService.GetListAsync(source.ToList());
		tableItemTriggers?.ForEach((TableItemTrigger item) =>
		{
			if (item.TriggerType == TriggerType.报警触发 && item.AlarmPointIds != null)
			{
				IEnumerable<AlarmPoint> source2 = alarmPoints.Where((AlarmPoint o) => item.AlarmPointIds.Contains(o.Id));
				item.Condition = string.Join('、', source2.Select((AlarmPoint o) => o.Name));
			}
		});
		return Ok(tableItemTriggers);
	}

	/// <summary>
	/// 数据表预览
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}/preview")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> TableItemPreview([FromRoute] long tableItemId)
	{
		(long, List<string>, List<object>, TableItem) tuple = await _connectionService.TableItemPreviewAsync(tableItemId, 100);
		return new JsonResult(new
		{
			Status = tuple.Item4.Status,
			LastErrorMsg = tuple.Item4.LastErrorMsg,
			Total = tuple.Item1,
			Headers = tuple.Item2,
			Data = tuple.Item3
		}, previewDataJsonOptions);
	}

	/// <summary>
	/// 执行测试
	/// </summary>
	/// <param name="tableItemId">数据表主键id</param>
	/// <returns></returns>
	[HttpGet("table/{tableItemId:long}/executetest")]
	[ProducesResponseType(200)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> ExecuteTest([FromRoute] long tableItemId)
	{
		(bool, string?) actionResult = await _connectionService.ActionAsync(tableItemId, isBackground: false, isTest: true);
		Dictionary<string, string?> dicVarValues = new Dictionary<string, string>();
		TableItem tableItem = await _connectionService.GetTableItemAsync(tableItemId);
		if (!(tableItem?.Detail?.IsNullMapping() ?? true))
		{
			await Task.Delay(500);
			IEnumerable<string> enumerable = tableItem?.Detail?.Mapping?.IoMappings?.Select((TableItemDetailIOMapping o) => o.RelativeVariable);
			IEnumerable<string> enumerable2 = tableItem?.Detail?.Mapping?.InnerMappings?.Select((TableItemDetailInnerMapping o) => o.RelativeVariable);
			IEnumerable<string> enumerable3 = tableItem?.Detail?.Mapping?.SystemMappings?.Select((TableItemDetailSystemMapping o) => o.RelativeVariable);
			IEnumerable<string> enumerable4 = Enumerable.Empty<string>();
			IEnumerable<string> enumerable5 = ((enumerable4 == null) ? null : enumerable4.Concat(enumerable ?? enumerable4)?.Concat(enumerable2 ?? enumerable4)?.Concat(enumerable3 ?? enumerable4));
			if (enumerable5 != null)
			{
				foreach (string item in enumerable5)
				{
					if (_variableTypeDeterminer.Cache.Raws.TryGetValue(item, out IVariableValue value))
					{
						dicVarValues[item] = value.Value?.ToString() ?? string.Empty;
					}
					else
					{
						dicVarValues[item] = string.Empty;
					}
				}
			}
		}
		string action = "未知";
		int num;
		if (tableItem == null)
		{
			num = 0;
		}
		else
		{
			TableItemDetail? detail = tableItem.Detail;
			if (detail == null)
			{
				num = 0;
			}
			else
			{
				_ = detail.ActionType;
				num = 1;
			}
		}
		if (num != 0)
		{
			action = tableItem.Detail.ActionType switch
			{
				ActionType.Query => "查询", 
				ActionType.Modify => "修改", 
				ActionType.Insert => "插入", 
				ActionType.Delete => "删除", 
				_ => "未知", 
			};
		}
		return Ok(new
		{
			Record = new
			{
				DateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
				Action = action,
				Status = (actionResult.Item1 ? "成功" : "失败"),
				Data = dicVarValues
			},
			Info = actionResult.Item2,
			Status = tableItem?.Status,
			LastErrorMsg = tableItem?.LastErrorMsg
		});
	}

	/// <summary>
	/// 获得OpcUa结构树
	/// </summary>
	/// <param name="itemId">主键id</param>
	/// <returns></returns>
	[HttpGet("opcua/{itemId:long}")]
	[ProducesResponseType(typeof(OpcUaNodeTree), 200)]
	public async Task<IActionResult> GetOpcUaTree([FromRoute] long itemId)
	{
		return Ok(await _connectionService.GetOpcUaNodeTreeAsync(itemId));
	}

	/// <summary>
	/// 更新OpcUa结构树的选中节点
	/// </summary>
	/// <param name="itemId">主键id</param>
	/// <param name="checkedIds">选中的节点ID列表</param>
	/// <returns></returns>
	[HttpPut("opcua/{itemId:long}")]
	[ProducesResponseType(200)]
	public async Task<IActionResult> UpdateOpcUaTree([FromRoute] long itemId, [FromBody] List<string> checkedIds)
	{
		await _connectionService.UpdateOpcUaNodeTreeAsync(itemId, checkedIds);
		return Ok();
	}

	private async Task<List<ConnectionNode>> GetConnectionItemTreeAsync(long? connectionItemId = null)
	{
		IEnumerable<ConnectionItem> connectionItems = Enumerable.Empty<ConnectionItem>();
		if (connectionItemId.HasValue)
		{
			ConnectionItem connectionItem = await _connectionService.GetConnectionItemAsync(connectionItemId.Value);
			if (connectionItem != null)
			{
				connectionItems = new List<ConnectionItem> { connectionItem };
			}
		}
		else
		{
			connectionItems = await _connectionService.GetConnectionItemsAsync();
		}
		List<TableItem> source = await _connectionService.GetTableItemsAsync(connectionItems.Select((ConnectionItem o) => o.Id).ToArray());
		List<ConnectionNode> nodes = new List<ConnectionNode>();
		foreach (ConnectionItem connectionItem2 in connectionItems)
		{
			if (connectionItem2.ConnectionType == ConnectionType.DBConnection)
			{
				continue;
			}
			ConnectionNode connectionNode = new ConnectionNode
			{
				Id = connectionItem2.Id,
				Name = connectionItem2.Name,
				Type = ((connectionItem2.ConnectionType == ConnectionType.Database) ? 1 : 3)
			};
			switch (connectionItem2.ConnectionType)
			{
			case ConnectionType.Database:
			{
				ConnectionNode[] children = (from o in source
					where o.ConnectionItemId == connectionItem2.Id
					select new ConnectionNode
					{
						Id = o.Id,
						Name = o.Name,
						Children = new ConnectionNode[0],
						Type = 2,
						Status = (int)o.Status,
						ErrorMsg = o.LastErrorMsg
					}).ToArray();
				connectionNode.Children = children;
				break;
			}
			case ConnectionType.Mqtt:
				connectionNode.Status = (int)connectionItem2.Status;
				break;
			case ConnectionType.OpcUa:
				connectionNode.Type = 6;
				connectionNode.Status = (int)connectionItem2.Status;
				break;
			}
			nodes.Add(connectionNode);
		}
		List<ConnectionNode> list = nodes;
		list.AddRange(await GetDBConnectionNodes(connectionItems.ToList()));
		list = nodes;
		list.AddRange(await GetApiServiceNodes());
		return nodes;
	}

	private async Task<List<ConnectionNode>> GetApiServiceNodes()
	{
		List<ConnectionNode> nodes = new List<ConnectionNode>();
		IEnumerable<ApiServiceConfigDto> apiServices = await _apiServiceConfigService.GetListAsync();
		IEnumerable<ApiConfigDto> apis = await _apiConfigService.GetListAsync();
		foreach (ApiServiceConfigDto item in apiServices)
		{
			ConnectionNode connectionNode = new ConnectionNode
			{
				Id = BitConverter.ToInt64(item.Id.ToByteArray()),
				Name = item.Name,
				Type = 4,
				SubType = -1,
				Status = (item.Enabled ? 1 : 2),
				NodeGuid = item.Id
			};
			connectionNode.Children = GetApiNodes(item.Id, apis);
			nodes.Add(connectionNode);
		}
		return nodes;
	}

	private async Task<List<ConnectionNode>> GetDBConnectionNodes(List<ConnectionItem> connectionItems)
	{
		List<ConnectionNode> nodes = new List<ConnectionNode>();
		List<DBConnectionItemDto> source = await _dbConnectionItemService.GetAll();
		foreach (ConnectionItem item in connectionItems.Where((ConnectionItem a) => a.ConnectionType == ConnectionType.DBConnection).ToList())
		{
			ConnectionNode connectionNode = new ConnectionNode();
			connectionNode.Id = item.Id;
			connectionNode.Name = item.Name;
			connectionNode.Type = (int)item.ConnectionType;
			List<ConnectionNode> list = new List<ConnectionNode>();
			foreach (DBConnectionItemDto item2 in source.Where((DBConnectionItemDto a) => a.ConnectionItemId == item.Id).ToList())
			{
				ConnectionNode connectionNode2 = new ConnectionNode();
				connectionNode2.Id = item2.Id;
				connectionNode2.Name = item2.Name;
				connectionNode2.Type = ((item2.ItemType == DBConnectionItemType.DataTable) ? 50 : 51);
				connectionNode2.Status = (int)item2.Status;
				list.Add(connectionNode2);
			}
			connectionNode.Children = list.ToArray();
			nodes.Add(connectionNode);
		}
		return nodes;
	}

	private ConnectionNode[] GetApiNodes(Guid apiServiceId, IEnumerable<ApiConfigDto> apis)
	{
		List<ConnectionNode> list = new List<ConnectionNode>();
		foreach (ApiConfigDto item2 in apis.Where((ApiConfigDto o) => o.ApiServiceId == apiServiceId).ToList())
		{
			ConnectionNode item = new ConnectionNode
			{
				Id = BitConverter.ToInt64(item2.Id.ToByteArray()),
				Name = item2.Name,
				Type = 4,
				SubType = (int)item2.Method,
				Status = (item2.Valid ? 1 : 2),
				NodeGuid = item2.Id
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	private async Task<List<ConnectionNode>> GetTableItemTreeAsync(long tableItemId)
	{
		List<ConnectionNode> nodes = new List<ConnectionNode>();
		TableItem tableItem = await _connectionService.GetTableItemAsync(tableItemId);
		if (tableItem != null)
		{
			nodes.Add(new ConnectionNode
			{
				Id = tableItemId,
				Name = tableItem.Name,
				Children = new ConnectionNode[0],
				Type = 2,
				Status = (int)tableItem.Status,
				ErrorMsg = tableItem.LastErrorMsg
			});
		}
		return nodes;
	}

	private dynamic? BuilderConnectionItem(ConnectionItem? connectionItem)
	{
		switch (connectionItem?.ConnectionType)
		{
		case ConnectionType.Mqtt:
		{
			MqttConfigDto mqttConfigDto = JsonConvert.DeserializeObject<MqttConfigDto>(connectionItem.ConfigParams ?? "");
			if (mqttConfigDto == null)
			{
				return null;
			}
			return new
			{
				connectionItem.Id, connectionItem.Name, connectionItem.ConnectionType, mqttConfigDto.MqttType, mqttConfigDto.ServerName, mqttConfigDto.Port, mqttConfigDto.CloudDeviceId, mqttConfigDto.OriginalSecret, mqttConfigDto.PushType, mqttConfigDto.TimingPeriod,
				mqttConfigDto.ChangingPeriod
			};
		}
		case ConnectionType.OpcUa:
		{
			OpcUaConfigDto opcUaConfigDto = JsonConvert.DeserializeObject<OpcUaConfigDto>(connectionItem.ConfigParams ?? "");
			if (opcUaConfigDto == null)
			{
				return null;
			}
			IEnumerable<string> ips = GetIps();
			return new
			{
				connectionItem.Id, connectionItem.Name, connectionItem.ConnectionType, connectionItem.Port, connectionItem.UserName, connectionItem.Password, opcUaConfigDto.None, opcUaConfigDto.Basic128Rsa15, opcUaConfigDto.Basic128Rsa15Mode, opcUaConfigDto.Basic256,
				opcUaConfigDto.Basic256Mode, opcUaConfigDto.Basic256Sha256, opcUaConfigDto.Basic256Sha256Mode, opcUaConfigDto.AnonymousIsEnable, ips
			};
		}
		default:
			return new { connectionItem.Id, connectionItem.Name, connectionItem.ConnectionType, connectionItem.DatabaseType, connectionItem.AuthenticationType, connectionItem.Server, connectionItem.Port, connectionItem.Database, connectionItem.DatabasePath, connectionItem.UserName };
		}
	}

	private IEnumerable<string> GetIps()
	{
		List<string> list = new List<string>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface networkInterface in allNetworkInterfaces)
		{
			if (networkInterface.OperationalStatus != OperationalStatus.Up)
			{
				continue;
			}
			foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses)
			{
				if (unicastAddress.Address.AddressFamily == AddressFamily.InterNetwork)
				{
					string text = unicastAddress.Address.ToString();
					if (text != "127.0.0.1")
					{
						list.Add(text);
					}
				}
			}
		}
		return list;
	}

	private async Task<List<ConnectionNode>> DBConnectionItemSwitchStatus(int type, long id, string operation)
	{
		List<ConnectionNode> nodes = new List<ConnectionNode>();
		StatusType statusType = ((operation == "on") ? StatusType.Active : StatusType.Disabled);
		bool isParentNode = type == 5;
		(bool IsSucceed, string ErrMsg) result = await DBConnectionItemSwitchStatus(id, statusType, isParentNode);
		if (isParentNode)
		{
			nodes = await GetDBConnectionNodes(await QueryableExtensions.ToListAsync(_configDbContext.ConnectionItems.Where((ConnectionItem a) => a.Id == id)));
		}
		else
		{
			DBConnectionItem dBConnectionItem = await _configDbContext.DBConnectionItems.FindAsync(id);
			ConnectionNode connectionNode = new ConnectionNode();
			connectionNode.Id = dBConnectionItem.Id;
			connectionNode.Name = dBConnectionItem.Name;
			connectionNode.Type = ((dBConnectionItem.ItemType == DBConnectionItemType.DataTable) ? 50 : 51);
			connectionNode.Status = (int)dBConnectionItem.Status;
			nodes.Add(connectionNode);
		}
		if (!result.IsSucceed)
		{
			for (int num = 0; num < nodes.Count; num++)
			{
				nodes[num].Status = 3;
				nodes[num].ErrorMsg = result.ErrMsg;
			}
		}
		return nodes;
	}

	private async Task<(bool IsSucceed, string ErrMsg)> DBConnectionItemSwitchStatus(long id, StatusType statusType, bool isParentNode)
	{
		try
		{
			await _dbConnectionItemService.StatusSet(id, statusType, isParentNode: true);
			return (IsSucceed: true, ErrMsg: string.Empty);
		}
		catch (Exception ex)
		{
			return (IsSucceed: false, ErrMsg: ex.Message);
		}
	}
}
