using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.AspNetCore;
using CMS.Framework.Exceptions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.RuntimeValue;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using MiniExcelLibs.OpenXml;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace CMS.Plugin.RuntimeVariable.Controllers.V1;

/// <summary>
/// 变量控制器
/// </summary>
/// <summary>
/// 变量持久化控制器
/// </summary>
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class VariableController : ControllerBase
{
	private readonly IVariableTypeDeterminer typeDeterminer;

	private readonly IVariableDataCache variableDataCache;

	private static readonly Channel<string> _messageChannel = Channel.CreateUnbounded<string>();

	private static readonly JsonSerializerOptions options = new JsonSerializerOptions
	{
		IncludeFields = true,
		PropertyNameCaseInsensitive = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public VariableController(IVariableTypeDeterminer typeDeterminer, IVariableDataCache variableDataCache)
	{
		this.variableDataCache = variableDataCache;
		this.typeDeterminer = typeDeterminer;
	}

	/// <summary>
	/// 触发变量
	/// </summary>
	/// <returns></returns>
	[HttpPost("[action]")]
	public async Task<IActionResult> TriggerValues([FromBody] TriggerConfig triggerConfig, [FromServices] IVariableSessionService variableSessionService)
	{
		if (triggerConfig.TunnelId <= 0)
		{
			return BadRequest();
		}
		return Ok(await variableSessionService.HeartbeatAsync(new SessionIdentity(SessionType.Debug, triggerConfig.TunnelId, triggerConfig.GroupId)));
	}

	/// <summary>
	/// 读变量
	/// </summary>
	/// <param name="variableNames"></param>
	/// <returns></returns>
	[HttpPost("[action]")]
	[ProducesResponseType(typeof(Dictionary<string, string>), 200)]
	public IActionResult GetValues([FromBody] string[] variableNames)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (string key in variableNames)
		{
			if (variableDataCache.Raws.TryGetValue(key, out IVariableValue value))
			{
				dictionary[key] = value.Tag?.ToDisplayObject(value.Value);
			}
		}
		return Ok(dictionary);
	}

	/// <summary>
	/// 读变量（直连）
	/// </summary>
	/// <param name="variableNames"></param>
	/// <param name="traceId"></param>
	/// <returns></returns>
	[HttpPost("[action]")]
	[ProducesResponseType(typeof(Dictionary<string, string>), 200)]
	public async Task<IActionResult> GetValuesRaw([FromBody] string[] variableNames, [FromQuery] string? traceId = null)
	{
		Dictionary<string, object> value = (await typeDeterminer.ReadVariableAsync(variableNames, Guid.TryParse(traceId, out var result) ? result : Guid.NewGuid()))?.Content.ToDictionary((KeyValuePair<string, IVariableValue> x) => x.Key, (KeyValuePair<string, IVariableValue> x) => x.Value?.Tag?.ToDisplayObject(x.Value?.Value));
		return Ok(value);
	}

	/// <summary>
	/// 读变量（流）
	/// </summary>
	/// <returns></returns>
	[HttpPost("[action]")]
	[ProducesResponseType(typeof(Dictionary<string, string>), 200)]
	public async Task GetValuesStream([FromQuery] string traceId, [FromBody] string[] variableNames, [FromServices] SendVariableChangedSseClientService sendVariableChangedSseClientService)
	{
		Response.ContentType = "text/event-stream";
		if (variableNames.Length == 0)
		{
			await Response.CompleteAsync();
			return;
		}
		if (sendVariableChangedSseClientService.TryGetClient(traceId, out SseGetValuesClient client) && client.Connected)
		{
			client.Disconnect();
		}
		client = new SseGetValuesClient(traceId);
		client.Connect(variableNames, Response.BodyWriter, HttpContext.RequestAborted);
		sendVariableChangedSseClientService.AddClient(client);
		TaskCompletionSource ts = new TaskCompletionSource();
		HttpContext.RequestAborted.Register(() =>
		{
			client.Disconnect();
			sendVariableChangedSseClientService.RemoveClient(client);
			ts.SetResult();
		});
		await ts.Task;
	}

	/// <summary>
	/// 写变量
	/// </summary>
	/// <param name="variableNames"></param>
	/// <param name="event"></param>
	/// <param name="storage"></param>
	/// <param name="langRoot"></param>
	/// <param name="keyedLockService"></param>
	/// <param name="page"></param>
	/// <param name="component"></param>
	/// <returns></returns>
	[HttpPost("[action]")]
	[ProducesResponseType(typeof(WriteVariableResult), 200)]
	public async Task<IActionResult> SetValues([FromBody] Dictionary<string, string?> variableNames, [FromQuery] string? page, [FromQuery] string? component, [FromQuery(Name = "event")] string? @event, [FromQuery] bool? log, [FromServices] SetVariableLogStorage storage, [FromServices] ILanguageRoot langRoot, [FromServices] IKeyedLockService keyedLockService)
	{
		if (variableNames.Count == 0)
		{
			return Ok();
		}
		if (!log.HasValue)
		{
			log = true;
		}
		return Content(JsonSerializer.Serialize(await DoSetValues(variableNames, page, component, @event, storage, langRoot, keyedLockService, log.Value), options), "application/json", Encoding.UTF8);
	}

	private async Task<WriteVariableResult> DoSetValues(Dictionary<string, string?> variableNames, string? page, string? component, string? @event, SetVariableLogStorage storage, ILanguageRoot langRoot, IKeyedLockService keyedLockService, bool log)
	{
		if (typeDeterminer.LoadParams == null)
		{
			return new WriteVariableResult(allSuccess: false, new Dictionary<string, WriteVariableResultItem> { [variableNames.Keys.First()] = new WriteVariableResultItem
			{
				ErrorMsg = langRoot["RuntimeVariable:Errors:ServiceNoStart", Array.Empty<object>()],
				Quality = DataQuality.NotExist
			} });
		}
		if (variableNames.Count == 1 && !typeDeterminer.IsSupports(variableNames.Keys.First()))
		{
			return new WriteVariableResult(allSuccess: false, new Dictionary<string, WriteVariableResultItem> { [variableNames.Keys.First()] = new WriteVariableResultItem
			{
				ErrorMsg = SiotWriterError.GetErrorString(langRoot, typeDeterminer.GetTag(variableNames.Keys.First())?.DataType ?? VariableDataType.None, null, null),
				Quality = DataQuality.NotExist
			} });
		}
		IVariableValue value;
		if (variableNames.Count == 1 && typeDeterminer.GetReadWriteMode(variableNames.Keys.First()) == ReadWriteMode.Read)
		{
			return new WriteVariableResult(allSuccess: false, new Dictionary<string, WriteVariableResultItem> { [variableNames.Keys.First()] = new WriteVariableResultItem
			{
				ErrorMsg = langRoot["RuntimeVariable:Errors:ReadonlyVariableCantWrite", Array.Empty<object>()],
				Quality = DataQuality.NotFormat,
				Value = ((!typeDeterminer.Cache.Raws.TryGetValue(variableNames.Keys.First(), out value) || value == null) ? null : typeDeterminer.GetTag(variableNames.Keys.First())?.ToDisplayString(value.Value))
			} });
		}
		IDictionary<string, string?> currentValues = GetCurrentValues(variableNames.Keys.ToArray());
		string key2 = GenerateLockKeyForVariables(variableNames.Keys.ToArray());
		using (await keyedLockService.AcquireLockAsync(key2, HttpContext.RequestAborted))
		{
			ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> readWriteResult = await typeDeterminer.WriteVariableAsync(((IEnumerable<KeyValuePair<string, string>>)variableNames).ToDictionary((Func<KeyValuePair<string, string>, string>)((KeyValuePair<string, string> x) => x.Key), (Func<KeyValuePair<string, string>, object>)((KeyValuePair<string, string> x) => x.Value)), HttpContext.RequestAborted);
			Dictionary<string, WriteVariableResultItem> dictionary = new Dictionary<string, WriteVariableResultItem>();
			foreach (KeyValuePair<string, DataQuality?> item in readWriteResult.Content)
			{
				WriteVariableResultItem value2 = new WriteVariableResultItem
				{
					Quality = item.Value
				};
				VariableInfo tag = typeDeterminer.GetTag(item.Key);
				if (item.Value != DataQuality.Good && item.Value.HasValue)
				{
					switch (item.Value.Value)
					{
					case DataQuality.NotInited:
						value2.ErrorMsg = langRoot["RuntimeVariable:Errors:NotInited", Array.Empty<object>()];
						break;
					case DataQuality.NotExist:
						value2.ErrorMsg = langRoot["RuntimeVariable:Errors:NotExist", Array.Empty<object>()];
						break;
					case DataQuality.NotFormat:
					{
						object obj = null;
						object obj2 = null;
						if (readWriteResult.CheckResults != null && readWriteResult.CheckResults.TryGetValue(item.Key, out var value3))
						{
							obj = value3.Min;
							obj2 = value3.Max;
						}
						value2.ErrorMsg = SiotWriterError.GetErrorString(langRoot, typeDeterminer.GetTag(item.Key).DataType, obj?.ToString(), obj2?.ToString());
						break;
					}
					case DataQuality.DeviceDisconnect:
						value2.ErrorMsg = langRoot["RuntimeVariable:Errors:DeviceDisconnect", Array.Empty<object>()];
						break;
					default:
						value2.ErrorMsg = langRoot["RuntimeVariable:Errors:WriteVariable", Array.Empty<object>()];
						break;
					}
					value2.Value = ((readWriteResult.CheckResults == null || !readWriteResult.CheckResults.TryGetValue(item.Key, out var value4)) ? typeDeterminer.GetTag(item.Key).ToDisplayObject(typeDeterminer.Cache.Raws.TryGetValue(item.Key, out IVariableValue value5) ? value5.Value : null) : (((tag != null) ? tag.ToDisplayObject(value4.Value) : null) ?? value4.Value));
					dictionary[item.Key] = value2;
				}
				else
				{
					value2.Value = ((readWriteResult.CheckResults == null || !readWriteResult.CheckResults.TryGetValue(item.Key, out var value6)) ? tag.ToDisplayObject(VarValueConverter.ToValue(variableNames[item.Key]?.ToString(), typeDeterminer.GetTag(item.Key).DataType)) : (((tag != null) ? tag.ToDisplayObject(value6.Value) : null) ?? value6.Value));
					dictionary[item.Key] = value2;
				}
			}
			if (log)
			{
				string userName = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
				storage.Enqueue(new SetVariableLogPair
				{
					Result = readWriteResult.Content.Select((KeyValuePair<string, DataQuality?> x) => new SetVariableLogItem
					{
						Variable = x.Key,
						Quality = x.Value,
						Value = variableNames[x.Key],
						PreValue = (currentValues[x.Key] ?? string.Empty)
					}).ToList(),
					UserName = userName,
					Page = (page ?? string.Empty),
					Component = (component ?? string.Empty),
					Event = (@event ?? string.Empty),
					TimeStamp = DateTime.Now
				});
			}
			bool allSuccess = readWriteResult.Content.All((KeyValuePair<string, DataQuality?> x) => x.Value == DataQuality.Good);
			return new WriteVariableResult(allSuccess, dictionary, readWriteResult.TraceId);
		}
	}

	/// <summary>
	/// 根据变量名数组计算一个稳定的哈希键。
	/// </summary>
	/// <param name="variableNames">变量名数组。</param>
	/// <returns>Base64编码的SHA256哈希字符串作为锁键。</returns>
	private static string GenerateLockKeyForVariables(string[] variableNames)
	{
		string s = string.Join("||", variableNames);
		return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
	}

	private IDictionary<string, string?> GetCurrentValues(string[] variableNames)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in variableNames)
		{
			if (variableDataCache.Raws.TryGetValue(key, out IVariableValue value))
			{
				dictionary[key] = value.Tag?.ToDisplayString(value.Value) ?? string.Empty;
			}
			else
			{
				dictionary[key] = string.Empty;
			}
		}
		return dictionary;
	}

	/// <summary>
	/// 备份变量值
	/// </summary>
	/// <param name="variableNames">变量名数组</param>
	/// <param name="language">多语言</param>
	/// <param name="variableQueryService">变量查询服务</param>
	/// <returns></returns>
	[HttpPost("backup")]
	public async Task<IActionResult> Backup([FromBody] List<string> variableNames, [FromServices] ILanguageRoot language, [FromServices] IVariableQueryService variableQueryService)
	{
		List<Dictionary<byte, string>> value = await GenerateBackupDatas(variableNames, language, variableQueryService);
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.SaveAs(value, printHeader: false, "Sheet1", ExcelType.XLSX, new OpenXmlConfiguration
		{
			TableStyles = TableStyles.None,
			AutoFilter = false
		});
		memoryStream.Seek(0L, SeekOrigin.Begin);
		HttpContext.Response.RegisterForDisposeAsync(memoryStream);
		return File(memoryStream, "application/octet-stream", "tags.xlsx");
	}

	/// <summary>
	/// 还原变量值
	/// </summary>
	/// <param name="file">Excel文件</param>
	/// <param name="validateOnly">是否仅校验</param>
	/// <param name="page">操作页面</param>
	/// <param name="component">操作组件</param>
	/// <param name="event">触发事件</param>
	/// <param name="storage">变量下发日志存储</param>
	/// <param name="variableQueryService">变量查询服务</param>
	/// <param name="langRoot">多语言</param>
	/// <param name="keyedLockService"></param>
	/// <returns>IActionResult</returns>
	[HttpPost("restore")]
	[ProducesResponseType(typeof(WriteVariableResult), 200)]
	public async Task<IActionResult> ImportAsync(IFormFile file, [FromQuery] bool validateOnly, [FromQuery] string? page, [FromQuery] string? component, [FromQuery(Name = "event")] string? @event, [FromServices] SetVariableLogStorage storage, [FromServices] IVariableQueryService variableQueryService, [FromServices] ILanguageRoot langRoot, [FromServices] IKeyedLockService keyedLockService)
	{
		using Stream stream = file.OpenReadStream();
		Dictionary<string, string> variablePairs = GetVariablePairs(stream, langRoot, variableQueryService, out List<string> notExistVariables);
		if (validateOnly)
		{
			return Ok();
		}
		WriteVariableResult value = default;
		if (variablePairs.Count > 0)
		{
			value = await DoSetValues(variablePairs, page, component, @event, storage, langRoot, keyedLockService, log: true);
		}
		if (notExistVariables.Count > 0)
		{
			value.AllSuccess = false;
			if (value.Items == null)
			{
				value.Items = new Dictionary<string, WriteVariableResultItem>();
			}
			foreach (string item in notExistVariables)
			{
				value.Items[item] = new WriteVariableResultItem
				{
					Quality = DataQuality.NotExist,
					ErrorMsg = langRoot["RuntimeVariable:Errors:NotExist", Array.Empty<object>()]
				};
			}
		}
		return Content(JsonSerializer.Serialize(value, options), "application/json", Encoding.UTF8);
	}

	private async Task<List<Dictionary<byte, string>>> GenerateBackupDatas(List<string> variableNames, ILanguageRoot language, IVariableQueryService variableQueryService)
	{
		List<Dictionary<byte, string>> datas = new List<Dictionary<byte, string>>
		{
			new Dictionary<byte, string>
			{
				{
					0,
					language["RuntimeVariable:Fields:Tunnel", Array.Empty<object>()]
				},
				{
					1,
					language["RuntimeVariable:Fields:Group", Array.Empty<object>()]
				},
				{
					2,
					language["RuntimeVariable:Fields:Name", Array.Empty<object>()]
				},
				{
					3,
					language["RuntimeVariable:Fields:Description", Array.Empty<object>()]
				},
				{
					4,
					language["RuntimeVariable:Fields:DataType", Array.Empty<object>()]
				},
				{
					5,
					language["RuntimeVariable:Fields:Address", Array.Empty<object>()]
				},
				{
					6,
					language["RuntimeVariable:Fields:Value", Array.Empty<object>()]
				}
			}
		};
		List<VarTag> tags = await variableQueryService.FindTagByNamesAsync(variableNames);
		if (tags == null || tags.Count == 0)
		{
			return datas;
		}
		VarTunnel[] tunnels = await variableQueryService.FindTunnelListAsync();
		VarGroup[] source = await variableQueryService.FindGroupListAsync();
		foreach (VarTag tag in tags)
		{
			string text = tunnels.FirstOrDefault((VarTunnel t) => t.Id == tag.TunnelId)?.Name ?? string.Empty;
			if (text == "系统变量")
			{
				text = language["SystemVariable", Array.Empty<object>()];
			}
			string value = source.FirstOrDefault((VarGroup g) => g.Id == tag.GroupId)?.Name ?? string.Empty;
			string value2 = tag.Description ?? string.Empty;
			if (tag.Type == VariableType.System)
			{
				string value3 = "State_";
				value2 = ((!tag.Name.StartsWith(value3)) ? language[tag.Description, Array.Empty<object>()] : language[VariableConsts.GetTunnelStateSystemVariableDescriptionLanguageKey(), new object[1] { text }]);
			}
			string value4 = string.Empty;
			int? num = ((tag.DataType == VariableDataType.Object) ? tag.DataTypeRefId : VariableDataTypeConverter.ToTypeIndex(tag.DataType));
			if (num <= 21)
			{
				value4 = language[$"LogManagement:TagDataType{num}", Array.Empty<object>()] ?? string.Empty;
			}
			string value5 = string.Empty;
			if (tag.Config.HasValue && tag.Config.Value.TryGetProperty("address", out var value6))
			{
				value5 = value6.GetString() ?? string.Empty;
			}
			string value7 = string.Empty;
			if (variableDataCache.Raws.TryGetValue(tag.Name, out IVariableValue value8))
			{
				value7 = value8.Tag?.ToDisplayString(value8.Value) ?? string.Empty;
			}
			Dictionary<byte, string> item = new Dictionary<byte, string>
			{
				{ 0, text },
				{ 1, value },
				{ 2, tag.Name },
				{ 3, value2 },
				{ 4, value4 },
				{ 5, value5 },
				{ 6, value7 }
			};
			datas.Add(item);
		}
		return datas;
	}

	private Dictionary<string, string?> GetVariablePairs(Stream stream, ILanguageRoot language, IVariableQueryService variableQueryService, out List<string> notExistVariables)
	{
		notExistVariables = new List<string>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ISheet sheetAt = new XSSFWorkbook(stream).GetSheetAt(0);
		for (int i = 1; i < sheetAt.LastRowNum + 1; i++)
		{
			string text = language["LineNumber", new object[1] { i + 1 }];
			IRow row = sheetAt.GetRow(i);
			string text2 = row.GetCell(2)?.ToString();
			if (string.IsNullOrEmpty(text2))
			{
				throw new CMSArgumentException(text + language["RuntimeVariable:Errors:NameMustNotBeEmpty", Array.Empty<object>()]);
			}
			ICell cell = row.GetCell(6);
			string value = cell?.ToString();
			if (string.IsNullOrEmpty(value))
			{
				throw new CMSArgumentException(text + language["RuntimeVariable:Errors:ValueMustNotBeEmpty", Array.Empty<object>()]);
			}
			List<VarTag> result = variableQueryService.FindTagByNamesAsync(new List<string> { text2 }).GetAwaiter().GetResult();
			if (result == null || result.Count == 0)
			{
				notExistVariables.Add(text2);
				continue;
			}
			VarTag varTag = result[0];
			if (varTag.DataType == VariableDataType.Date)
			{
				string text3 = ResolveDateString(cell, "yyyy-MM-dd");
				if (text3 != null)
				{
					value = text3;
				}
			}
			else if (varTag.DataType == VariableDataType.Time)
			{
				string text4 = ResolveDateString(cell, "HH:mm:ss");
				if (text4 != null)
				{
					value = text4;
				}
			}
			else if (varTag.DataType == VariableDataType.DateTime || varTag.DataType == VariableDataType.DateAndTime)
			{
				string text5 = ResolveDateString(cell, "yyyy-MM-dd HH:mm:ss");
				if (text5 != null)
				{
					value = text5;
				}
			}
			dictionary[text2] = value;
		}
		return dictionary;
	}

	private string? ResolveDateString(ICell? cell, string dateFormat)
	{
		if (cell == null || cell.CellType != CellType.Numeric)
		{
			return null;
		}
		DateTime dateCellValue;
		try
		{
			dateCellValue = cell.DateCellValue;
		}
		catch (Exception)
		{
			return null;
		}
		return dateCellValue.ToString(dateFormat);
	}
}
