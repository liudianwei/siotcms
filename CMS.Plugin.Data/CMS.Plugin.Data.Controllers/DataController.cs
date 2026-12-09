using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Ao.Lang;
using Ao.Stock.Mirror;
using CMS.DataPersistence;
using CMS.DataPersistence.DynamicExpression.GroupMapScene;
using CMS.Framework.DataPipline;
using CMS.Framework.DataPipline.DataProcessingUnitImpl;
using CMS.Framework.DataPipline.Models;
using CMS.Framework.Models;
using CMS.Unit.Data.Abstractions;
using CMS.Unit.Data.Abstractions.DataSetProviders;
using CMS.Unit.Data.Abstractions.DataSetProviders.Models;
using CMS.Unit.Data.Core.Services;
using CMS.Unit.Data.Core.Services.Cache;
using CMS.Unit.Data.Internal;
using CMS.Unit.Data.Models.DataSetProviders;
using CMS.Unit.Data.Services;
using CMS.Unit.DataConfig.Abstractions;
using CMS.Unit.DataConfig.Models;
using Dapper;
using DatabaseSchemaReader;
using DatabaseSchemaReader.DataSchema;
using DatabaseSchemaReader.ProviderSchemaReaders.Builders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SixLabors.ImageSharp;

namespace CMS.Plugin.Data.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class DataController : ControllerBase
{
	private class DuplicateResult
	{
		public string? Col { get; set; }

		public bool Dup { get; set; }
	}

	public class DateTimeConverterUsingDateTimeParse : JsonConverter<DateTime>
	{
		public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			return DateTime.Parse(reader.GetString() ?? string.Empty);
		}

		public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
		{
			writer.WriteStringValue(value.ToString());
		}
	}

	private readonly ILanguageRoot _languageRoot;

	private IDataService _dataService;

	private readonly ILogger<DataController> _logger;

	private static readonly JsonSerializerOptions originalDataJsonOptions;

	private static readonly JsonSerializerOptions originalDataJsonOptionsWithNoCamelCase;

	private static readonly JsonSerializerOptions options;

	static DataController()
	{
		originalDataJsonOptions = new JsonSerializerOptions
		{
			Converters = { (JsonConverter)DateTimeJsonConverter.Instance },
			PropertyNameCaseInsensitive = true,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};
		originalDataJsonOptionsWithNoCamelCase = new JsonSerializerOptions
		{
			Converters = { (JsonConverter)DateTimeJsonConverter.Instance }
		};
		options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			Converters = { (JsonConverter)new DateTimeConverterUsingDateTimeParse() }
		};
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
		}
		catch
		{
		}
	}

	public DataController(IDataService dataService, ILogger<DataController> logger, ILanguageRoot languageRoot)
	{
		_dataService = dataService;
		_logger = logger;
		_languageRoot = languageRoot;
	}

	/// <summary>
	/// 获得所有数据表提供者列表
	/// </summary>
	/// <returns></returns>
	[HttpGet("providers")]
	[ProducesResponseType(typeof(IEnumerable<DataSetProviderDto>), 200)]
	public Task<IActionResult> GetProviders()
	{
		IEnumerable<DataSetProviderDto> providerDtos = _dataService.GetProviderDtos();
		return Task.FromResult((IActionResult)Ok(providerDtos));
	}

	/// <summary>
	/// 获得指定数据表提供者的树形结构
	/// </summary>
	/// <param name="key">数据提供者Key</param>
	/// <returns></returns>
	[HttpGet("{key}/tree")]
	[ProducesResponseType(typeof(IEnumerable<DataSetNode>), 200)]
	public async Task<IActionResult> GetDataTableTreeAsync(string key)
	{
		return Ok(await _dataService.GetDataSetTreeAsync(key));
	}

	/// <summary>
	/// 获得指定数据表的字段信息
	/// </summary>
	/// <param name="key">数据提供者Key</param>
	/// <param name="tableId">数据表ID</param>
	/// <returns></returns>
	[HttpGet("{key}/{tableId}/fields")]
	public async Task<IActionResult> GetDataFieldsAsync(string key, string tableId)
	{
		return Ok(await _dataService.GetDataFieldsAsync(key, tableId));
	}

	/// <summary>
	/// 获取原始数据
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("original")]
	[ProducesResponseType(typeof(List<Dictionary<string, object>>), 200)]
	public async Task<IActionResult> GetOriginalData([FromBody] GetOriginalDataRequest request)
	{
		return new JsonResult(await _dataService.QueryOriginalAsync(request), originalDataJsonOptionsWithNoCamelCase);
	}

	/// <summary>
	/// 获取聚合数据
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("aggregate")]
	[ProducesResponseType(typeof(UnwindGetDataResponse), 200)]
	public async Task GetData([FromBody] GetProviderDataRequest request)
	{
		Utf8JsonWriter writer = new Utf8JsonWriter(Response.BodyWriter, new JsonWriterOptions
		{
			SkipValidation = true
		});
		Response.RegisterForDispose(writer);
		writer.WriteStartObject();
		writer.WriteStartArray("values");
		string language = GetLanguage(Request);
		GetDataResultBack getDataResultBack = await _dataService.QueryDataAsync(request, writer, language);
		writer.WriteEndArray();
		if (getDataResultBack != null)
		{
			Response.RegisterForDispose(getDataResultBack);
		}
		UnwindGetDataResponse rep = UnwindGetDataResponse.Unwind(getDataResultBack, request);
		WriteResultJson(rep, writer);
		await writer.FlushAsync();
		Response.Headers.ContentType = "application/json";
		await Response.BodyWriter.FlushAsync();
		await Response.CompleteAsync();
	}

	[HttpPost]
	[Route("importcsv")]
	public async Task<IActionResult> ImportCsv([FromQuery] string tableName, IFormFileCollection files, [FromServices] DBHelper dbHelper)
	{
		using Activity activity = DataActivity.source.StartActivity("ImportCsv");
		_ = 1;
		try
		{
			files = (await Request.ReadFormAsync()).Files;
			List<IFormFile> list = files.Where((IFormFile x) => x.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)).ToList();
			foreach (IFormFile item in list)
			{
				DataActivity.ImportCsvStart(_logger, item.FileName, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ImportCsv", 176);
				using Stream s = item.OpenReadStream();
				Encoding encoding = DetectEncoding(s);
				s.Seek(0L, SeekOrigin.Begin);
				using StreamReader reader = new StreamReader(s, encoding, true, 1024, false);
				await dbHelper.ImportAsync(tableName, reader);
			}
			return Ok();
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.ImportCsvFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ImportCsv", 193);
			BaseErrorInfo value = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value);
		}
	}

	/// <summary>
	/// 判断是否重复数据
	/// </summary>
	/// <param name="tableName">表ID</param>
	/// <param name="request">数据</param>
	/// <param name="dbHelper"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("isDuplicate")]
	public async Task<IActionResult> IsDuplicate([FromQuery] string tableName, [FromBody] Dictionary<string, List<string?>> request, [FromServices] DBHelper dbHelper)
	{
		if (request == null || request.Count == 0)
		{
			return Ok();
		}
		using (DataActivity.source.StartActivity("IsDuplicate"))
		{
			try
			{
				Dictionary<string, List<DuplicateResult>> res = new Dictionary<string, List<DuplicateResult>>();
				using (DbConnection dbConnection = await dbHelper.GetDbConnectionAsync())
				{
					DatabaseTable databaseTable = new DatabaseReader(dbConnection)
					{
						Owner = dbConnection.Database
					}.Table(tableName, ReadTypes.Columns);
					if (databaseTable == null)
					{
						DataActivity.IsDuplicateTableNotFound(_logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "IsDuplicate", 241);
						return BadRequest(tableName + " not found");
					}
					foreach (KeyValuePair<string, List<string>> item in request)
					{
						DatabaseColumn databaseColumn = databaseTable.Columns.FirstOrDefault((DatabaseColumn x) => x.Name == item.Key);
						if (databaseColumn == null)
						{
							DataActivity.IsDuplicateTableColumnNotFound(_logger, tableName, item.Key, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "IsDuplicate", 250);
							return BadRequest(tableName + "." + item.Key + " not found");
						}
						List<DuplicateResult> list = new List<DuplicateResult>();
						IGrouping<string, string> grouping = (from x in item.Value
							group x by x into x
							where x.Count() > 1
							select x).FirstOrDefault();
						if (grouping != null)
						{
							return BadRequest($"列[{databaseColumn}]有重复值{grouping.FirstOrDefault()}");
						}
						foreach (string item2 in item.Value)
						{
							string text = dbHelper.Wrapper.Quto(item.Key) + " = " + dbHelper.ValueToStringNoWrap(databaseColumn, item2);
							if (item2 == null)
							{
								text = dbHelper.Wrapper.Quto(item.Key) + " IS NULL";
							}
							string sql = "SELECT 1 FROM " + dbHelper.Wrapper.Quto(tableName) + " WHERE " + text;
							DataActivity.IsDuplicateWithSql(_logger, sql, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "IsDuplicate", 271);
							bool flag = dbConnection.Query(sql).Any();
							if (flag)
							{
								return BadRequest($"列[{databaseColumn}]有重复值{item2}");
							}
							DataActivity.IsDuplicateResult(_logger, flag, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "IsDuplicate", 278);
							list.Add(new DuplicateResult
							{
								Col = item2,
								Dup = flag
							});
						}
						res[item.Key] = list;
					}
				}
				return Ok();
			}
			catch (Exception ex)
			{
				DataActivity.IsDuplicateFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "IsDuplicate", 291);
				throw;
			}
		}
	}

	/// <summary>
	/// 事件动作-插入
	/// </summary>
	/// <param name="request">插入的数据</param>
	/// <param name="tableName">表ID</param>
	/// <param name="providerKey">数据集提供者标识</param>
	/// <returns></returns>
	[HttpPost]
	[Route("insert")]
	public async Task<IActionResult> Insert([FromBody] Dictionary<string, string?> request, [FromQuery] string tableName, [FromQuery] string? providerKey)
	{
		try
		{
			int num = await _dataService.InsertAsync(providerKey, tableName, request);
			if (num < 0)
			{
				BaseErrorInfo value = new BaseErrorInfo
				{
					Code = num * -1
				};
				return Ok(value);
			}
			return Ok(num);
		}
		catch (Exception ex)
		{
			BaseErrorInfo value2 = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value2);
		}
	}

	/// <summary>
	/// 事件动作-更新
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("update")]
	public async Task<IActionResult> Update([FromBody] UpdateProviderRequest request)
	{
		using Activity activity = DataActivity.source.StartActivity("Update");
		try
		{
			int num = await _dataService.UpdateAsync(request);
			if (num < 0)
			{
				BaseErrorInfo value = new BaseErrorInfo
				{
					Code = num * -1
				};
				return Ok(value);
			}
			return Ok(num);
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.UpdateTableFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "Update", 363);
			BaseErrorInfo value2 = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value2);
		}
	}

	/// <summary>
	/// 事件动作-删除
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("delete")]
	public async Task<IActionResult> Delete([FromBody] GetProviderDataRequest request)
	{
		using Activity activity = DataActivity.source.StartActivity("Delete");
		try
		{
			return Ok(await _dataService.DeleteAsync(request));
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.DeleteTableFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "Delete", 395);
			BaseErrorInfo value = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value);
		}
	}

	/// <summary>
	/// 事件动作-查询写入
	/// </summary>
	/// <param name="request">请求</param>
	/// <returns></returns>
	[HttpPost]
	[Route("query")]
	public async Task<IActionResult> ExecuteQuery([FromBody] GetProviderDataRequest request)
	{
		using Activity activity = DataActivity.source.StartActivity("Query");
		try
		{
			return Ok(await _dataService.SelectAsync(request));
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.QueryFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteQuery", 427);
			BaseErrorInfo value = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value);
		}
	}

	[HttpGet]
	[Route("exportcsv")]
	public async Task<IActionResult> ExportCsv([FromQuery] string tableName, [FromServices] DBHelper dbHelper, [FromServices] IFilingTableService filingTableService)
	{
		Guid filingTableId = Guid.Parse(tableName);
		List<FilingTableField> fields = (await filingTableService.GetFilingTableFieldsAsync(filingTableId, queryHeader: true)).OrderBy((FilingTableField o) => o.Sort).ToList();
		using Activity activity = DataActivity.source.StartActivity("ExportCsv");
		MemoryStream mem = new MemoryStream();
		Response.RegisterForDispose(mem);
		DataActivity.ExportCsvStart(_logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExportCsv", 452);
		try
		{
			StreamWriter writer = new StreamWriter(mem, Encoding.UTF8);
			await dbHelper.ExportAsync(tableName, fields, writer);
			writer.Flush();
			mem.Seek(0L, SeekOrigin.Begin);
			return File(mem, "text/csv");
		}
		catch (Exception exception)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.ExportCsvFail(_logger, tableName, exception, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExportCsv", 464);
			throw;
		}
	}

	/// <summary>
	/// 事件动作-导出
	/// </summary>
	/// <param name="request">查询请求</param>
	/// <param name="dbHelper"></param>
	/// <returns></returns>
	[HttpPost]
	[Route("export-query")]
	public async Task<IActionResult> ExportQueryCsv([FromBody] GetProviderDataRequest request, [FromServices] DBHelper dbHelper)
	{
		using Activity activity = DataActivity.source.StartActivity("ExportCsv");
		MemoryStream mem = new MemoryStream();
		Response.RegisterForDispose(mem);
		DataActivity.ExportCsvStart(_logger, request.DataSetId, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExportQueryCsv", 485);
		try
		{
			StreamWriter writer = new StreamWriter(mem, Encoding.UTF8);
			await _dataService.ExportQueryAsync(request, writer);
			writer.Flush();
			mem.Seek(0L, SeekOrigin.Begin);
			return File(mem, "text/csv");
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.ExportCsvFail(_logger, request.DataSetId, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExportQueryCsv", 498);
			BaseErrorInfo value = new BaseErrorInfo
			{
				Code = 500,
				Msg = ex.Message
			};
			return Ok(value);
		}
	}

	/// <summary>
	/// 基础数据表CRUD
	/// </summary>
	/// <param name="tableName"></param>
	/// <param name="request"></param>
	/// <param name="dbHelper"></param>
	/// <param name="pubSubClient"></param>
	/// <param name="fillingTableConversion"></param>
	/// <param name="demoLogger"></param>
	/// <returns></returns>
	/// <exception cref="T:System.Exception"></exception>
	[HttpPost]
	[Route("executemodify")]
	public async Task<IActionResult> ExecuteModify([FromQuery] string tableName, [FromBody] ModifyRequest request, [FromServices] DBHelper dbHelper, [FromServices] PubSubClient pubSubClient, [FromServices] IFillingTableConversion fillingTableConversion, [FromServices] ILogger<DemoUnit> demoLogger)
	{
		using Activity activity = DataActivity.source.StartActivity("ExecuteModify");
		_ = 5;
		try
		{
			MigratorTypeInfo migratorTypeInfo = await fillingTableConversion.GetMigratorTypeAsync(tableName);
			if (request.Inserts != null)
			{
				Dictionary<string, string>[] array = new Dictionary<string, string>[request.Inserts.Length];
				for (int i = 0; i < request.Inserts.Length; i++)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					foreach (KeyValuePair<string, string> item2 in request.Inserts[i])
					{
						string name = item2.Key;
						MigratorFieldInfo migratorFieldInfo = migratorTypeInfo.Fields.FirstOrDefault((MigratorFieldInfo x) => x.Id == name);
						if (migratorFieldInfo != null)
						{
							name = migratorFieldInfo.Name;
						}
						dictionary[name] = item2.Value;
					}
					array[i] = dictionary;
				}
				request.Inserts = array;
			}
			if (request.Updates != null)
			{
				Dictionary<string, Dictionary<string, string>> dictionary2 = new Dictionary<string, Dictionary<string, string>>(request.Updates.Count);
				foreach (KeyValuePair<string, Dictionary<string, string>> update in request.Updates)
				{
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					foreach (KeyValuePair<string, string> item3 in update.Value)
					{
						string name2 = item3.Key;
						MigratorFieldInfo migratorFieldInfo2 = migratorTypeInfo.Fields.FirstOrDefault((MigratorFieldInfo x) => x.Id == name2);
						if (migratorFieldInfo2 != null)
						{
							name2 = migratorFieldInfo2.Name;
						}
						dictionary3[name2] = item3.Value;
					}
					dictionary2[update.Key] = dictionary3;
				}
				request.Updates = dictionary2;
			}
			using DbConnection dbc = await dbHelper.GetDbConnectionAsync();
			DatabaseTable ddl = dbHelper.GetDDL(dbc, tableName);
			if (ddl == null)
			{
				DataActivity.ExecuteModifyTableNotFound(_logger, tableName, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 589);
				throw new Exception("表" + tableName + "不存在");
			}
			Dictionary<string, DatabaseColumn> mapColumns = ddl.Columns.ToDictionary((DatabaseColumn x) => x.Name);
			List<DataMessage> msgs = new List<DataMessage>();
			using DbTransaction trans = dbc.BeginTransaction();
			string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			int totalCount = 0;
			if (request.Deletes != null && request.Deletes.Length != 0)
			{
				string sql = $"DELETE FROM {dbHelper.Wrapper.Quto(tableName)} WHERE {dbHelper.Wrapper.Quto("_id")} IN ({string.Join(",", request.Deletes)})";
				DataActivity.ExecuteModifyDeleteSql(_logger, sql, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 603);
				int num = await dbc.ExecuteAsync(sql, null, trans);
				totalCount += num;
				DataActivity.ExecuteModifyDone(_logger, num, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 606);
			}
			if (request.Updates != null && request.Updates.Count != 0)
			{
				foreach (KeyValuePair<string, Dictionary<string, string>> item in request.Updates)
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<string, string> item4 in item.Value)
					{
						if (!mapColumns.TryGetValue(item4.Key, out var value))
						{
							DataActivity.ExecuteModifyTableColumnNotFound(_logger, tableName, item4.Key, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 618);
							throw new Exception($"列{tableName}.{item4.Key}不存在");
						}
						list.Add(dbHelper.Wrapper.Quto(item4.Key) + " = " + dbHelper.ValueToString(value, item4.Value));
					}
					string sql2 = $"UPDATE {dbHelper.Wrapper.Quto(tableName)} SET {string.Join(",", list)},{dbHelper.Wrapper.Quto("更新时间")}={dbHelper.Wrapper.WrapValue(now)} WHERE {dbHelper.Wrapper.Quto("_id")} = {item.Key}";
					DataActivity.ExecuteModifyUpdateSql(_logger, sql2, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 628);
					int res = await dbc.ExecuteAsync(sql2, null, trans);
					dynamic val = await dbc.QueryFirstAsync($"SELECT * FROM {dbHelper.Wrapper.Quto(tableName)} WHERE {dbHelper.Wrapper.Quto("_id")} = {item.Key}", null, trans);
					DataMessage dataMessage = new DataMessage
					{
						ID = Guid.NewGuid().ToString("N")
					};
					DemoUnit processingUnit = new DemoUnit(new DemoUnitConfig(Guid.NewGuid().ToString("N"), new Dictionary<string, object>()), demoLogger);
					dataMessage.AddProcessFlowInfo(processingUnit);
					dataMessage.UpdateProcessFlowInfo(processingUnit, new ProcessFlowPayload
					{
						Data = new Dictionary<string, object>
						{
							{ "IsDataAggregationDataKey", false },
							{
								"DataPoolEffectItem",
								new List<DataPoolEffectItem>
								{
									new DataPoolEffectItem
									{
										New = ((IDictionary<string, object>)val).ToDictionary((KeyValuePair<string, object> x) => x.Key, (KeyValuePair<string, object> x) => x.Value)
									}
								}
							}
						}
					});
					msgs.Add(dataMessage);
					totalCount += res;
					DataActivity.ExecuteModifyDone(_logger, res, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 662);
				}
			}
			if (request.Inserts != null && request.Inserts.Length != 0)
			{
				Dictionary<string, string>[] inserts = request.Inserts;
				foreach (Dictionary<string, string> dictionary4 in inserts)
				{
					List<string> list2 = new List<string>();
					Dictionary<string, object?> effectData = new Dictionary<string, object> { ["记录时间"] = now };
					if (ddl.Columns.Any((DatabaseColumn x) => x.Name == "更新时间"))
					{
						effectData["更新时间"] = now;
					}
					foreach (KeyValuePair<string, string> item5 in dictionary4)
					{
						if (!mapColumns.TryGetValue(item5.Key, out var value2))
						{
							DataActivity.ExecuteModifyTableColumnNotFound(_logger, tableName, item5.Key, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 684);
							throw new Exception($"列{tableName}.{item5.Key}不存在");
						}
						effectData[item5.Key] = dbHelper.ValueToObject(value2, item5.Value);
						list2.Add(dbHelper.ValueToString(value2, item5.Value));
					}
					string text = string.Join(",", dictionary4.Select((KeyValuePair<string, string> x) => dbHelper.Wrapper.Quto(x.Key)));
					string text2 = string.Join(",", list2);
					if (dictionary4.Count != 0)
					{
						text += ",";
						text2 += ",";
					}
					if (ddl.Columns.Any((DatabaseColumn x) => x.Name == "更新时间"))
					{
						text = text + dbHelper.Wrapper.Quto("更新时间") + ",";
						text2 = text2 + dbHelper.Wrapper.WrapValue(now) + ",";
					}
					text += dbHelper.Wrapper.Quto("记录时间");
					text2 += dbHelper.Wrapper.WrapValue(now);
					string sql3 = $"INSERT INTO {dbHelper.Wrapper.Quto(tableName)}({text}) VALUES ({text2})";
					DataActivity.ExecuteModifyInsertSql(_logger, sql3, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 710);
					int num2 = await dbc.ExecuteAsync(sql3, null, trans);
					totalCount += num2;
					DataMessage dataMessage2 = new DataMessage
					{
						ID = Guid.NewGuid().ToString("N")
					};
					DemoUnit processingUnit2 = new DemoUnit(new DemoUnitConfig(Guid.NewGuid().ToString("N"), new Dictionary<string, object>()), demoLogger);
					dataMessage2.AddProcessFlowInfo(processingUnit2);
					dataMessage2.UpdateProcessFlowInfo(processingUnit2, new ProcessFlowPayload
					{
						Data = new Dictionary<string, object>
						{
							{ "IsDataAggregationDataKey", false },
							{
								"DataPoolEffectItem",
								new List<DataPoolEffectItem>
								{
									new DataPoolEffectItem
									{
										New = effectData
									}
								}
							}
						}
					});
					msgs.Add(dataMessage2);
					DataActivity.ExecuteModifyDone(_logger, num2, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 734);
				}
			}
			trans.Commit();
			pubSubClient.Publish(new DataPipelineEvent(pubSubClient.GetTableCompleteTopic(tableName), msgs));
			pubSubClient.Publish(new DataPipelineEvent(pubSubClient.GetTableChangedTopic(tableName), msgs));
			return Ok(totalCount);
		}
		catch (Exception ex)
		{
			activity?.SetStatus(ActivityStatusCode.Error);
			DataActivity.ExecuteModifyFail(_logger, ex, default, null, "C:\\SYC\\Code\\Develop\\cms\\src\\Plugins\\CMS.Plugin.Data\\Controllers\\DataController.cs", "ExecuteModify", 749);
			throw;
		}
	}

	private void WriteResultJson(UnwindGetDataResponse rep, Utf8JsonWriter writer)
	{
		writer.WriteStartArray("mapping");
		if (rep.Mapping != null)
		{
			for (int i = 0; i < rep.Mapping.Count; i++)
			{
				writer.WriteStartObject();
				DataFieldInfo dataFieldInfo = rep.Mapping[i];
				writer.WriteString("id", dataFieldInfo.Id);
				writer.WriteString("name", dataFieldInfo.Name);
				writer.WriteString("aliasName", dataFieldInfo.AliasName);
				writer.WriteString("fieldName", dataFieldInfo.FieldName);
				if (!dataFieldInfo.Method.HasValue)
				{
					writer.WriteNull("method");
				}
				else
				{
					writer.WriteNumber("method", dataFieldInfo.Method.Value);
				}
				writer.WriteEndObject();
			}
		}
		writer.WriteEndArray();
		if (rep.QueryTranslateResults != null && rep.QueryTranslateResults.Count != 0)
		{
			writer.WriteStartArray("queryTranslateResult");
			foreach (IQueryTranslateResult queryTranslateResult in rep.QueryTranslateResults)
			{
				writer.WriteStartObject();
				writer.WriteString("queryString", queryTranslateResult.QueryString);
				if (queryTranslateResult.Args != null)
				{
					writer.WriteStartObject("args");
					foreach (KeyValuePair<string, object> arg in queryTranslateResult.Args)
					{
						writer.WriteString(arg.Key, arg.Value?.ToString());
					}
					writer.WriteEndObject();
				}
				writer.WriteEndObject();
			}
			writer.WriteEndArray();
		}
		if (rep.ExplainResults != null)
		{
			writer.WriteStartArray("explainResults");
			JsonSerializer.Serialize(writer, rep.ExplainResults, rep.ExplainResults.GetType());
			writer.WriteEndArray();
		}
		writer.WriteStartObject("consuming");
		if (rep.QC != null)
		{
			writer.WriteStartArray("qcs");
			for (int j = 0; j < rep.QC.Count; j++)
			{
				writer.WriteNumberValue(rep.QC[j]);
			}
			writer.WriteEndArray();
		}
		if (rep.CC.HasValue)
		{
			writer.WriteNumber("cc", rep.CC.Value);
		}
		writer.WriteEndObject();
		if (rep.MergeData != null && rep.MergeData.Count != 0)
		{
			writer.WriteStartObject("mergeResults");
			foreach (KeyValuePair<string, Dictionary<string, object>> mergeDatum in rep.MergeData)
			{
				writer.WriteStartObject(mergeDatum.Key);
				foreach (KeyValuePair<string, object> item in mergeDatum.Value)
				{
					if (item.Value is long value)
					{
						writer.WriteNumber(item.Key, value);
					}
					else if (item.Value is decimal value2)
					{
						writer.WriteNumber(item.Key, value2);
					}
					else if (item.Value is double value3)
					{
						writer.WriteNumber(item.Key, value3);
					}
					else if (item.Value is int value4)
					{
						writer.WriteNumber(item.Key, value4);
					}
					else if (item.Value is string value5)
					{
						writer.WriteString(item.Key, value5);
					}
					else if (item.Value is DateTime dateTime)
					{
						writer.WriteString(item.Key, dateTime.ToString("yyyy-MM-dd HH:mm:ss"));
					}
					else
					{
						writer.WriteString(item.Key, item.Value?.ToString());
					}
				}
				writer.WriteEndObject();
			}
			writer.WriteEndObject();
		}
		if (rep.Total.HasValue)
		{
			writer.WriteNumber("total", rep.Total.Value);
		}
		else
		{
			writer.WriteNull("total");
		}
		writer.WriteEndObject();
	}

	private async Task WriteToFileAsync(string path, string fileName, Stream stream)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		using FileStream fs = System.IO.File.Open(Path.Combine(path, fileName), FileMode.Create);
		await stream.CopyToAsync(fs);
	}

	[HttpPost]
	[Consumes("multipart/form-data", new string[] { })]
	[Route("excel")]
	[ProducesResponseType(typeof(UnwindGetDataResponse), 200)]
	public async Task<IActionResult> Excel(IFormCollection form, [FromServices] CacheUnitCacheManager cacheUnitCacheManager, [FromServices] IFillingTableConversion fillingTableConversion)
	{
		string lang = GetLanguage(Request);
		string text = (Request.Query.TryGetValue("name", out var value) ? value.ToString() : string.Empty);
		string path = (Request.Query.TryGetValue("path", out var value2) ? value2.ToString() : null);
		form.Files.GetFile("request");
		if (!form.TryGetValue("request", out var value3))
		{
			return BadRequest("request");
		}
		GetProviderDataRequest[] request = JsonSerializer.Deserialize<GetProviderDataRequest[]>(value3, options);
		if (request == null)
		{
			return NoContent();
		}
		GetProviderDataRequest[] array = request;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].IsExport = true;
		}
		for (int j = 0; j < request.Length; j++)
		{
			request[j].UpdateRange();
			request[j].ReturnWithRepl = false;
			if (request[j].NoDimensions && request[j].NoAggregation)
			{
				request[j].ExportControl = true;
			}
		}
		string fn = text + $"_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
		if (request.Any((GetProviderDataRequest x) => x.Csv))
		{
			fn = text + $"_{DateTime.Now:yyyyMMddHHmmss}.csv";
			DataSet ds = new DataSet();
			foreach (GetProviderDataRequest item in request.Where((GetProviderDataRequest x) => x.IsCache))
			{
				if (!cacheUnitCacheManager.TryGetCacheInstance(item.DataSetId, out ShareCache<KeyValuePair<string, object>[]> cacheInstance))
				{
					continue;
				}
				DataTable tb = new DataTable(item.SheetName);
				IEnumerable<KeyValuePair<string, object>[]> temp = from p in cacheInstance.GetCacheBases()
					orderby p.Time
					select p.CacheItem;
				if (item.Limit.HasValue)
				{
					temp = temp.Take(item.Limit.Value);
				}
				item.ReplaceNames(await _dataService.GetMigratorTypeInfoAsync(item), item.NoAggregation);
				List<FieldSettings> fieldSettings = item.GetFieldSettings();
				for (int num = 0; num < fieldSettings.Count; num++)
				{
					FieldSettings fieldSettings2 = fieldSettings[num];
					tb.Columns.Add(new DataColumn(fieldSettings2.Name, typeof(string)));
				}
				foreach (KeyValuePair<string, object>[] item3 in temp)
				{
					DataRow dataRow = tb.NewRow();
					for (int num2 = 0; num2 < fieldSettings.Count; num2++)
					{
						FieldSettings s = fieldSettings[num2];
						KeyValuePair<string, object> keyValuePair = item3.FirstOrDefault((KeyValuePair<string, object> x) => x.Key == s.Name);
						if (keyValuePair.Key == null)
						{
							dataRow[s.Name] = null;
							continue;
						}
						object obj = ((keyValuePair.Key == null) ? null : keyValuePair.Value);
						if (obj is bool flag)
						{
							dataRow[s.Name] = (flag ? "1" : "0");
							continue;
						}
						string value4 = QueryJsonConverter.AsString(obj, s.GetDataFormats(), (DateTime dt) => s.TimeFormatFetcher(s.Name, dt));
						dataRow[s.Name] = value4;
					}
					tb.Rows.Add(dataRow);
				}
				ds.Tables.Add(tb);
			}
			QueryExcelResultBase queryExcelResultBase = await _dataService.QueryExcelAsync(ds, request.Where((GetProviderDataRequest x) => x.ExcelData == null && !x.IsCache).ToArray(), ToExcelMode.Csv, lang);
			if (string.IsNullOrEmpty(path))
			{
				return File(queryExcelResultBase.ToExcel(), "text/csv", fn);
			}
			await WriteToFileAsync(path, fn, queryExcelResultBase.ToExcel());
			return Ok();
		}
		if (request.All((GetProviderDataRequest x) => !x.ExportControl && !x.ExportImage && x.ExportTable && x.TableConfig == null))
		{
			DataSet ds = new DataSet();
			foreach (GetProviderDataRequest item in request.Where((GetProviderDataRequest x) => x.IsCache))
			{
				if (!cacheUnitCacheManager.TryGetCacheInstance(item.DataSetId, out ShareCache<KeyValuePair<string, object>[]> cacheInstance2))
				{
					continue;
				}
				DataTable tb = new DataTable(item.SheetName);
				IEnumerable<KeyValuePair<string, object>[]> temp = from p in cacheInstance2.GetCacheBases()
					orderby p.Time
					select p.CacheItem;
				if (item.Limit.HasValue)
				{
					temp = temp.Take(item.Limit.Value);
				}
				item.ReplaceNames(await _dataService.GetMigratorTypeInfoAsync(item), item.NoAggregation);
				List<FieldSettings> fieldSettings3 = item.GetFieldSettings();
				for (int num3 = 0; num3 < fieldSettings3.Count; num3++)
				{
					FieldSettings fieldSettings4 = fieldSettings3[num3];
					tb.Columns.Add(new DataColumn(fieldSettings4.Name, typeof(string)));
				}
				foreach (KeyValuePair<string, object>[] item4 in temp)
				{
					DataRow dataRow2 = tb.NewRow();
					for (int num4 = 0; num4 < fieldSettings3.Count; num4++)
					{
						FieldSettings s2 = fieldSettings3[num4];
						KeyValuePair<string, object> keyValuePair2 = item4.FirstOrDefault((KeyValuePair<string, object> x) => x.Key == s2.Name);
						if (keyValuePair2.Key == null)
						{
							dataRow2[s2.Name] = null;
							continue;
						}
						object obj2 = ((keyValuePair2.Key == null) ? null : keyValuePair2.Value);
						if (obj2 is bool flag2)
						{
							dataRow2[s2.Name] = (flag2 ? "1" : "0");
							continue;
						}
						string value5 = QueryJsonConverter.AsString(obj2, s2.GetDataFormats(), (DateTime dt) => s2.TimeFormatFetcher(s2.Name, dt));
						dataRow2[s2.Name] = value5;
					}
					tb.Rows.Add(dataRow2);
				}
				ds.Tables.Add(tb);
			}
			QueryExcelResultBase queryExcelResultBase2 = await _dataService.QueryExcelAsync(ds, request.Where((GetProviderDataRequest x) => x.ExcelData == null && !x.IsCache).ToArray(), ToExcelMode.MiniExcel, lang);
			List<GetProviderDataRequest> list = request.Where((GetProviderDataRequest x) => x.ExcelData != null).ToList();
			if (queryExcelResultBase2 is QueryExcelResult queryExcelResult)
			{
				foreach (GetProviderDataRequest item2 in list)
				{
					DataTable dataTable = queryExcelResult.DataSet.Tables.OfType<DataTable>().FirstOrDefault((DataTable x) => x.TableName == item2.SheetName);
					if (dataTable == null)
					{
						dataTable = new DataTable(item2.SheetName);
						queryExcelResult.DataSet.Tables.Add(dataTable);
					}
					dataTable.Columns.AddRange(item2.ExcelData.Headers.Select((string x) => new DataColumn
					{
						ColumnName = x
					}).ToArray());
					foreach (Dictionary<string, object> row5 in item2.ExcelData.Rows)
					{
						DataRow dataRow3 = dataTable.NewRow();
						foreach (string header in item2.ExcelData.Headers)
						{
							if (row5.TryGetValue(header, out var value6))
							{
								dataRow3[header] = value6?.ToString();
							}
							else
							{
								dataRow3[header] = string.Empty;
							}
						}
						dataTable.Rows.Add(dataRow3);
					}
				}
			}
			Stream stream = queryExcelResultBase2.ToExcel();
			ds.Dispose();
			if (stream != null)
			{
				Response.RegisterForDispose(stream);
			}
			if (string.IsNullOrEmpty(path))
			{
				return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fn);
			}
			await WriteToFileAsync(path, fn, stream);
			return Ok();
		}
		request.Any((GetProviderDataRequest x) => x.InsertImages != null && x.InsertImages.Length != 0);
		XSSFWorkbook input = new XSSFWorkbook();
		ToExcelMode mode = ToExcelMode.NPOI;
		Dictionary<string, int> startRowMap = new Dictionary<string, int>();
		Dictionary<string, MigratorTypeInfo> map = new Dictionary<string, MigratorTypeInfo>();
		List<GetProviderDataRequest> tableRequests = new List<GetProviderDataRequest>();
		Dictionary<string, int> imgRowMap = new Dictionary<string, int>();
		GetProviderDataRequest[] array2 = request;
		foreach (GetProviderDataRequest item in array2)
		{
			if (!item.ExportControl)
			{
				item.Filters = null;
			}
			ISheet sheet = input.CreateSheet(item.SheetName);
			int lowRow = 0;
			if (item.ExportControl && item.ControlStrings != null)
			{
				for (int i2 = 0; i2 < item.ControlStrings.Count; i2++)
				{
					List<string> arr = item.ControlStrings[i2];
					IRow row = sheet.CreateRow(lowRow);
					for (int j2 = 0; j2 < arr.Count; j2++)
					{
						if (j2 == 0)
						{
							if (!map.TryGetValue(item.DataSetId, out MigratorTypeInfo value7))
							{
								value7 = await _dataService.GetMigratorTypeInfoAsync(item);
							}
							string cellValue = (value7.IdNameMap.TryGetValue(arr[j2], out string value8) ? value8 : arr[j2]);
							row.CreateCell(j2).SetCellValue(cellValue);
						}
						else
						{
							row.CreateCell(j2).SetCellValue(arr[j2]);
						}
					}
					lowRow++;
				}
			}
			if (item.ExportImage && item.InsertImages != null && item.InsertImages.Length != 0)
			{
				for (int num6 = 0; num6 < item.InsertImages.Length; num6++)
				{
					string img = item.InsertImages[num6];
					IFormFile formFile = form.Files.FirstOrDefault((IFormFile x) => x.FileName == img || x.Name == img);
					if (formFile == null)
					{
						return BadRequest("Img not found! " + img);
					}
					string text2 = Path.GetExtension(img).ToLower();
					int format;
					switch (text2)
					{
					case ".jpg":
					case ".jepg":
						format = 5;
						break;
					case ".png":
						format = 6;
						break;
					case ".gif":
						format = 8;
						break;
					case ".bmp":
						format = 11;
						break;
					case ".tiff":
						format = 9;
						break;
					default:
						return BadRequest("No support " + text2);
					}
					sheet.CreateRow(lowRow);
					Stream stream2 = formFile.OpenReadStream();
					byte[] array3 = new byte[stream2.Length];
					stream2.Read(array3, 0, array3.Length);
					IImageInfo imageInfo = Image.Identify(array3);
					int num7 = (int)Math.Ceiling((double)imageInfo.Height / 25.5517);
					int col = (int)Math.Ceiling((double)imageInfo.Width / 100.0);
					int pictureIndex = input.AddPicture(array3, format);
					IDrawing drawing = sheet.CreateDrawingPatriarch();
					IClientAnchor anchor = drawing.CreateAnchor(0, 0, 10, 10, 0, lowRow, col, lowRow + num7);
					drawing.CreatePicture(anchor, pictureIndex);
					lowRow += num7;
				}
			}
			imgRowMap[item.SheetName] = lowRow;
			if (item.IsCache && cacheUnitCacheManager.TryGetCacheInstance(item.DataSetId, out ShareCache<KeyValuePair<string, object>[]> cacheInstance3))
			{
				IEnumerable<KeyValuePair<string, object>[]> temp = from p in cacheInstance3.GetCacheBases()
					orderby p.Time
					select p.CacheItem;
				if (item.Limit.HasValue)
				{
					temp = temp.Take(item.Limit.Value);
				}
				item.ReplaceNames(await fillingTableConversion.GetMigratorTypeAsync(item.DataSetId), item.NoAggregation);
				List<FieldSettings> fieldSettings5 = item.GetFieldSettings();
				IRow row2 = sheet.CreateRow(lowRow++);
				ICellStyle cellStyle = input.CreateCellStyle();
				cellStyle.FillForegroundColor = IndexedColors.Grey40Percent.Index;
				cellStyle.FillPattern = FillPattern.SolidForeground;
				cellStyle.IsLocked = true;
				IFont font = input.CreateFont();
				font.IsBold = true;
				cellStyle.SetFont(font);
				for (int num8 = 0; num8 < fieldSettings5.Count; num8++)
				{
					FieldSettings fieldSettings6 = fieldSettings5[num8];
					ICell cell = row2.CreateCell(num8);
					cell.CellStyle = cellStyle;
					cell.SetCellValue(fieldSettings6.Name);
				}
				foreach (KeyValuePair<string, object>[] item5 in temp)
				{
					IRow row3 = sheet.CreateRow(lowRow++);
					for (int num9 = 0; num9 < fieldSettings5.Count; num9++)
					{
						FieldSettings s3 = fieldSettings5[num9];
						KeyValuePair<string, object> keyValuePair3 = item5.FirstOrDefault((KeyValuePair<string, object> x) => x.Key == s3.Name);
						if (keyValuePair3.Key != null)
						{
							string cellValue2 = QueryJsonConverter.AsString((keyValuePair3.Key == null) ? null : keyValuePair3.Value, s3.GetDataFormats(), (DateTime dt) => s3.TimeFormatFetcher(s3.Name, dt));
							row3.CreateCell(num9).SetCellValue(cellValue2);
						}
					}
				}
			}
			startRowMap[item.SheetName] = lowRow;
			if (!item.IsCache && item.ExportTable)
			{
				tableRequests.Add(item);
			}
		}
		QueryExcelInput input2 = new QueryExcelInput
		{
			StartRowMap = startRowMap,
			Workbook = input
		};
		foreach (GetProviderDataRequest item6 in tableRequests.Where((GetProviderDataRequest x) => x.ExcelData != null).ToList())
		{
			ISheet sheet2 = input.GetSheet(item6.SheetName);
			int num10 = sheet2.LastRowNum + 1;
			if (imgRowMap.TryGetValue(item6.SheetName, out var value9))
			{
				num10 = value9 + 1;
			}
			IRow row4 = sheet2.CreateRow(num10++);
			int num11 = 0;
			foreach (string header2 in item6.ExcelData.Headers)
			{
				row4.CreateCell(num11++).SetCellValue(header2);
			}
			foreach (Dictionary<string, object> row6 in item6.ExcelData.Rows)
			{
				row4 = sheet2.CreateRow(num10++);
				num11 = 0;
				foreach (string header3 in item6.ExcelData.Headers)
				{
					if (row6.TryGetValue(header3, out var value10))
					{
						row4.CreateCell(num11++).SetCellValue(value10?.ToString());
					}
					else
					{
						row4.CreateCell(num11++).SetCellValue(string.Empty);
					}
				}
			}
		}
		QueryExcelResultBase queryExcelResultBase3 = await _dataService.QueryExcelAsync(input2, tableRequests.Where((GetProviderDataRequest x) => x.ExcelData == null).ToArray(), mode, lang);
		if (queryExcelResultBase3 == null)
		{
			return new EmptyResult();
		}
		Stream stream3 = queryExcelResultBase3.ToExcel();
		Response.RegisterForDispose(queryExcelResultBase3);
		if (string.IsNullOrEmpty(path))
		{
			return File(stream3, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fn);
		}
		await WriteToFileAsync(path, fn, stream3);
		return Ok();
	}

	[HttpGet]
	[Route("gcnow")]
	public IActionResult GCNow(int? gen = null)
	{
		if (!gen.HasValue)
		{
			GC.Collect();
		}
		else
		{
			GC.Collect(gen.Value);
		}
		return Ok();
	}

	[HttpGet]
	[Route("columndatas")]
	[ProducesResponseType(typeof(QueryColumnResult), 200)]
	public async Task<IActionResult> GetColumnData(string? providerKey, string dataSetId, string fieldName, int? limit = null, bool? distint = true)
	{
		return new JsonResult(await _dataService.QueryColumnAsync(providerKey, dataSetId, fieldName, limit, distint ?? true), originalDataJsonOptions);
	}

	[HttpPost("querymuliple")]
	public async Task<IActionResult> QueryMultiple([FromBody] ProviderMultipleQueryRequest request, [FromServices] ILanguageRoot lang)
	{
		request.Fill(request.FieldList.Any((MultipleQueryField x) => SpecialDatasetName.IsHistory(x.DataSet?.SpecialId) || SpecialDatasetName.IsRealTime(x.DataSet?.SpecialId)));
		WebQueryMulityResult webQueryMulityResult = await _dataService.QueryMulityAsync(request);
		if (webQueryMulityResult.Type == QueryMulityResultTypes.FieldNotFound)
		{
			return BadRequest(new BaseErrorInfo
			{
				Code = 400,
				Msg = lang["Data:FieldsNotFound", new object[1] { string.Join(",", webQueryMulityResult.NotFoundFields.Select((string x) => request.ReplaceName(x))) }]
			});
		}
		return new JsonResult(webQueryMulityResult, originalDataJsonOptions);
	}

	[HttpPost("getcache")]
	public async Task GetCache([FromBody] GetDataRequest request, [FromServices] CacheUnitCacheManager cacheUnitCacheManager, [FromServices] IFillingTableConversion fillingTableConversion)
	{
		request.ReturnWithRepl = false;
		request.UpdateRange();
		request.Filters = null;
		if (cacheUnitCacheManager.TryGetCacheInstance(request.DataSetId, out ShareCache<KeyValuePair<string, object>[]> cacheInstance))
		{
			IEnumerable<KeyValuePair<string, object>[]> temp = from p in cacheInstance.GetCacheBases()
				orderby p.Time
				select p.CacheItem;
			if (request.Limit.HasValue)
			{
				temp = temp.TakeLast(request.Limit.Value);
			}
			if (temp.FirstOrDefault() != null)
			{
				MigratorTypeInfo migratorTypeInfo = await fillingTableConversion.GetMigratorTypeAsync(request.DataSetId);
				request.ReplaceNames(migratorTypeInfo, request.NoAggregation);
				Dictionary<DataFieldIdentity, DataFieldInfo> dataFieldInfoMap = request.GetDataFieldInfoMap(migratorTypeInfo?.IdNameMap, request.IsRealTimeOrHistory);
				QueryTranslateResult queryTranslateResult = new QueryTranslateResult(string.Empty);
				Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(Response.BodyWriter, new JsonWriterOptions
				{
					SkipValidation = true
				});
				Response.RegisterForDispose(utf8JsonWriter);
				UnwindGetDataResponse unwindGetDataResponse = new UnwindGetDataResponse();
				unwindGetDataResponse.QueryTranslateResults = new IQueryTranslateResult[1] { queryTranslateResult };
				unwindGetDataResponse.Mapping = dataFieldInfoMap.Values.ToList();
				unwindGetDataResponse.Total = null;
				UnwindGetDataResponse rep = unwindGetDataResponse;
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteStartArray("values");
				List<FieldSettings> fieldSettings = request.GetFieldSettings();
				fieldSettings.ToDictionary((FieldSettings x) => x.Name, (FieldSettings x) => FieldSettings.GetDateTimeFormatter(x.HandleType));
				foreach (KeyValuePair<string, object>[] item in temp)
				{
					utf8JsonWriter.WriteStartObject();
					for (int num = 0; num < fieldSettings.Count; num++)
					{
						FieldSettings s = fieldSettings[num];
						KeyValuePair<string, object> keyValuePair = item.FirstOrDefault((KeyValuePair<string, object> x) => x.Key == s.Name);
						object val = ((keyValuePair.Key == null) ? null : keyValuePair.Value);
						QueryJsonConverter.WriteValue(utf8JsonWriter, val, new PreWriteInfo(s.Name, s.Name, s.GetDataFormats(), s.DateTimeFormat, s.TimeFormatFetcher, s.IsDateTime, s.HandleType)
						{
							TimeFormatter = s.TimeFormat
						}, isHistory: false);
					}
					utf8JsonWriter.WriteEndObject();
				}
				utf8JsonWriter.WriteEndArray();
				WriteResultJson(rep, utf8JsonWriter);
				await utf8JsonWriter.FlushAsync();
				Response.Headers.ContentType = "application/json";
				await Response.BodyWriter.FlushAsync();
				await Response.CompleteAsync();
				return;
			}
		}
		Response.StatusCode = 204;
		await Response.CompleteAsync();
	}

	private static string GetLanguage(HttpRequest httpRequest)
	{
		if (httpRequest.Headers.TryGetValue("Accept-Language", out var value))
		{
			string text = value[0];
			if (text.Contains(';'))
			{
				text = text.Split(';')[0];
			}
			if (text.Contains(','))
			{
				text = text.Split(',')[0];
			}
			return text;
		}
		return "zh-Hans";
	}

	private static Encoding DetectEncoding(Stream stream)
	{
		long offset = (stream.CanSeek ? stream.Position : 0);
		try
		{
			if (stream.CanSeek)
			{
				stream.Seek(0L, SeekOrigin.Begin);
			}
			Span<byte> buffer = stackalloc byte[4];
			int num = stream.Read(buffer);
			if (num >= 3 && buffer[0] == 239 && buffer[1] == 187 && buffer[2] == 191)
			{
				return new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
			}
			if (num >= 2 && buffer[0] == byte.MaxValue && buffer[1] == 254)
			{
				return Encoding.Unicode;
			}
			if (num >= 2 && buffer[0] == 254 && buffer[1] == byte.MaxValue)
			{
				return Encoding.BigEndianUnicode;
			}
			if (num >= 4 && buffer[0] == byte.MaxValue && buffer[1] == 254 && buffer[2] == 0 && buffer[3] == 0)
			{
				return Encoding.UTF32;
			}
			if (num >= 4 && buffer[0] == 0 && buffer[1] == 0 && buffer[2] == 254 && buffer[3] == byte.MaxValue)
			{
				return new UTF32Encoding(bigEndian: true, byteOrderMark: true);
			}
			byte[] array = new byte[4096];
			if (stream.CanSeek)
			{
				stream.Seek(0L, SeekOrigin.Begin);
			}
			int length = stream.Read(array, 0, array.Length);
			if (LooksLikeUtf8(array.AsSpan(0, length)))
			{
				return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			}
			return Encoding.GetEncoding("GB18030");
		}
		finally
		{
			if (stream.CanSeek)
			{
				stream.Seek(offset, SeekOrigin.Begin);
			}
		}
	}

	private static bool LooksLikeUtf8(ReadOnlySpan<byte> data)
	{
		int num = 0;
		while (num < data.Length)
		{
			byte b = data[num];
			if (b <= 127)
			{
				num++;
				continue;
			}
			int num2;
			if ((b & 0xE0) == 192)
			{
				num2 = 1;
			}
			else if ((b & 0xF0) == 224)
			{
				num2 = 2;
			}
			else
			{
				if ((b & 0xF8) != 240)
				{
					return false;
				}
				num2 = 3;
			}
			if (num + num2 >= data.Length)
			{
				return false;
			}
			for (int i = 1; i <= num2; i++)
			{
				if ((data[num + i] & 0xC0) != 128)
				{
					return false;
				}
			}
			num += num2 + 1;
		}
		return true;
	}
}
