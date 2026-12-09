using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.SiotSdk.Core;
using CMS.SiotSdk.UpCloud.Models;
using CMS.Unit.Connection.Abstractions;
using CMS.Unit.Connection.Models;
using CMS.Unit.Connection.Models.Enums;
using CMS.Unit.Connection.Repository.Abstractions;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using CMS.Unit.Variable.Abstractions;
using CMS.Unit.Variable.Models.Entities;
using Microsoft.Extensions.Options;
using MiniExcelLibs;
using MiniExcelLibs.OpenXml;
using Newtonsoft.Json;
using SYC.SIOT.Client.Http.Dtos;
using SYC.SIOT.Client.Model;

namespace CMS.Unit.Connection;

public class ConnectMqttService : IConnectMqttService
{
	private readonly CppSdkConfig _cppOptions;

	private readonly IConnectionService _connectionService;

	private readonly IVariableQueryService _queryVariableService;

	private readonly ICloudVariableItemRepository _cloudVariableItemRepository;

	private readonly IVariableTypeDeterminer _variableTypeDeterminer;

	private readonly UpCloudServiceOptions _options;

	private static List<UpCloudProvider> Instances = new List<UpCloudProvider>();

	public ConnectMqttService(IOptions<UpCloudServiceOptions> options, IOptions<CppSdkConfig> cppOptions, IConnectionService connectionService, IVariableQueryService queryVariableService, IVariableTypeDeterminer variableTypeDeterminer, ICloudVariableItemRepository cloudVariableItemRepository)
	{
		_options = options.Value;
		_cppOptions = cppOptions.Value;
		_connectionService = connectionService;
		_queryVariableService = queryVariableService;
		_variableTypeDeterminer = variableTypeDeterminer;
		_cloudVariableItemRepository = cloudVariableItemRepository;
		variableTypeDeterminer.Cache.TagChanged += Cache_TagChanged;
	}

	public bool IsManaged()
	{
		return !string.IsNullOrEmpty(_options?.CloudDeviceId);
	}

	public UpCloudServiceOptions GetUpCloudServiceOptions()
	{
		return _options;
	}

	public async Task DeleteAsync(IEnumerable<Guid?> ids)
	{
		List<CloudVariableItem> entities = await _cloudVariableItemRepository.GetItemsAsync(ids.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		await _cloudVariableItemRepository.DeleteRangeAsync(entities).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<List<CloudVariableItem>> GetItemsByConnectionItemAsync(long[] connectionItemIds)
	{
		return await _cloudVariableItemRepository.GetItemsByConnectionItemIdsAsync(connectionItemIds).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<CloudVariableItem>> GetItemsAsync(Guid?[] ids)
	{
		return await _cloudVariableItemRepository.GetItemsAsync(ids).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<CloudVariableItem>> GetAllAsync()
	{
		return _cloudVariableItemRepository.AsQueryable().ToList();
	}

	public async Task<IEnumerable<CloudVariableItem>> GetItemsByCloudVariableNameAsync(string[] names)
	{
		return await _cloudVariableItemRepository.GetItemsByNamesAsync(names).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<Stream> ExportAsync(long connectionItemId)
	{
		string value = "序号";
		string value2 = "云变量名称";
		string value3 = "关联变量";
		string value4 = "描述";
		string value5 = "数据类型";
		string value6 = "变量类型";
		List<Dictionary<byte, string>> datas = new List<Dictionary<byte, string>>
		{
			new Dictionary<byte, string>
			{
				{ 0, value },
				{ 1, value2 },
				{ 2, value3 },
				{ 3, value4 },
				{ 4, value5 },
				{ 5, value6 }
			}
		};
		List<CloudVariableItem> data = await _cloudVariableItemRepository.GetItemsByConnectionItemIdsAsync(new long[1] { connectionItemId }).ConfigureAwait(continueOnCapturedContext: false);
		VarTag[] array = await _queryVariableService.FindTagListAsync().ConfigureAwait(continueOnCapturedContext: false);
		data = data.OrderBy((CloudVariableItem p) => p.AddTime).ToList();
		if (data.Any())
		{
			int num = 1;
			foreach (CloudVariableItem item in data)
			{
				VarTag varTag = array?.FirstOrDefault((VarTag p) => p.Name == item.VariableName);
				Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
				dictionary[0] = num++.ToString();
				dictionary[1] = item.CouldName;
				dictionary[2] = item.VariableName;
				dictionary[3] = varTag?.Description;
				dictionary[4] = ((varTag == null) ? "" : VariableDataTypeConverter.ToTypeString(varTag.DataType));
				dictionary[5] = ((varTag == null) ? "" : VariableTypeConverter.ToString(varTag.Type));
				datas.Add(dictionary);
			}
		}
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.SaveAs(datas, printHeader: false, "Sheet1", ExcelType.XLSX, new OpenXmlConfiguration
		{
			TableStyles = TableStyles.None,
			AutoFilter = false
		});
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	public async Task<IEnumerable<CloudVariableItem>> AddOrUpdateCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems)
	{
		List<CloudVariableItem> excuteEntities = new List<CloudVariableItem>();
		List<CloudVariableItem> source = cloudVariableItems.Where((CloudVariableItem p) => p.Id.HasValue).ToList();
		List<CloudVariableItem> list = await _cloudVariableItemRepository.GetItemsAsync(source.Select((CloudVariableItem p) => p.Id).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		foreach (CloudVariableItem old in list)
		{
			CloudVariableItem cloudVariableItem = cloudVariableItems.FirstOrDefault((CloudVariableItem p) =>
			{
				Guid? id = p.Id;
				Guid? id2 = old.Id;
				if (id.HasValue != id2.HasValue)
				{
					return false;
				}
				return !id.HasValue || id.GetValueOrDefault() == id2.GetValueOrDefault();
			});
			if (cloudVariableItem != null)
			{
				old.CouldName = cloudVariableItem.CouldName;
				old.VariableName = cloudVariableItem.VariableName;
			}
		}
		if (list.Any())
		{
			excuteEntities.AddRange(await _cloudVariableItemRepository.UpdateRangeAsync(list).ConfigureAwait(continueOnCapturedContext: false));
		}
		List<CloudVariableItem> list2 = cloudVariableItems.Where((CloudVariableItem p) => !p.Id.HasValue).ToList();
		foreach (CloudVariableItem item in list2)
		{
			item.Id = Guid.NewGuid();
			item.AddTime = DateTime.Now.Ticks;
		}
		if (list2.Any())
		{
			excuteEntities.AddRange(await _cloudVariableItemRepository.AddRangeAsync(list2).ConfigureAwait(continueOnCapturedContext: false));
		}
		return excuteEntities;
	}

	public async Task<IEnumerable<CloudVariableItem>> AddCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems)
	{
		return await _cloudVariableItemRepository.AddRangeAsync(cloudVariableItems).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IEnumerable<CloudVariableItem>> UpdateCloudVariableItemAsync(List<CloudVariableItem> cloudVariableItems)
	{
		return await _cloudVariableItemRepository.UpdateRangeAsync(cloudVariableItems).ConfigureAwait(continueOnCapturedContext: false);
	}

	public void Start()
	{
		Instances.Clear();
		int num = _cppOptions?.UpCloudLogLevel ?? 0;
		if (num < 0 || num > 7)
		{
			num = 0;
		}
		CloudSdk.SYC_CLOUD_SDK_Init(num);
		foreach (ConnectionItem item in from p in _connectionService.GetConnectionItemsAsync().Result
			where p.ConnectionType == ConnectionType.Mqtt
			where p.Status == StatusType.Active
			select p)
		{
			List<CloudVariableItem> list = _cloudVariableItemRepository.GetItemsByConnectionItemIdsAsync(new long[1] { item.Id }).Result.ToList();
			MqttConfig mqttConfig = JsonConvert.DeserializeObject<MqttConfig>(item.ConfigParams);
			int.TryParse(_options?.Port ?? "", out var result);
			CloudDevice cloudDevice = new CloudDevice
			{
				ServerAddr = ((mqttConfig.MqttType == MqttType.Slm) ? _options.ServerName : mqttConfig.ServerName),
				ServerPort = ((mqttConfig.MqttType == MqttType.Slm) ? result : item.Port.Value),
				DeviceId = ((mqttConfig.MqttType == MqttType.Slm) ? _options.CloudDeviceId : mqttConfig.CloudDeviceId),
				ClientId = "",
				OriSecKey = ((mqttConfig.MqttType == MqttType.Slm) ? _options.OriginalSecret : mqttConfig.OriginalSecret),
				PushType = (int)mqttConfig.PushType.Value,
				TimerPeriod = mqttConfig.TimingPeriod.Value,
				ChangePeriod = mqttConfig.ChangingPeriod.Value,
				ApiType = 1,
				CloudVariables = new List<CloudVariables>()
			};
			if (list.Any())
			{
				VarTag[] result2 = _queryVariableService.FindTagListAsync().Result;
				foreach (CloudVariableItem variable in list)
				{
					VarTag varTag = result2?.FirstOrDefault((VarTag p) => p.Name == variable.VariableName);
					cloudDevice.CloudVariables.Add(new CloudVariables
					{
						address = ((varTag != null) ? varTag.Config.Value.Deserialize<IOVariableConfig>(VariableConsts.VariableConfigSerializerOptions)?.Address : null),
						cloudVariableName = variable.CouldName,
						desc = varTag?.Description,
						mode = 0,
						variableName = variable.VariableName,
						variableType = ((varTag == null) ? ((int?)null) : new int?(UpCloudProvider.VariableTypeToInt(VariableDataTypeConverter.ToTypeString(varTag.DataType))))
					});
				}
			}
			AddInstace(cloudDevice, MSG_CALLBACK);
		}
	}

	private void AddInstace(CloudDevice cloudDevice, SYC_MSG_CALLBACK SYC_MSG_CALLBACK)
	{
		Instances.Add(new UpCloudProvider(cloudDevice, SYC_MSG_CALLBACK, (List<string> names) =>
		{
			string result = "";
			try
			{
				ReadWriteResult<IReadOnlyDictionary<string, IVariableValue?>>? result2 = _variableTypeDeterminer.ReadVariableAsync(names).Result;
				Dictionary<string, ResponseData> dictionary = new Dictionary<string, ResponseData>();
				foreach (KeyValuePair<string, IVariableValue> item in result2.Content)
				{
					if (!string.IsNullOrEmpty(item.Key) && !dictionary.ContainsKey(item.Key))
					{
						dictionary.Add(item.Key, new ResponseData
						{
							Data = item.Value?.Value?.ToString(),
							Quality = (int)(item.Value?.DataQuality).Value
						});
					}
				}
				result = JsonConvert.SerializeObject(new
				{
					body = new
					{
						tagDatas = dictionary
					}
				});
			}
			catch (Exception)
			{
			}
			return result;
		}));
	}

	private void MSG_CALLBACK(IntPtr handle, int type, IntPtr msgdata, uint len, IntPtr context)
	{
		try
		{
			MsgCallbackModel msgCallbackModel = JsonConvert.DeserializeObject<MsgCallbackModel>(Marshal.PtrToStringUTF8(msgdata, (int)len));
			FullLinkReadTagsResponseExtend fullLinkReadTagsResponseExtend = null;
			try
			{
				if (msgCallbackModel?.cmd == "write")
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					foreach (KeyValuePair<string, string> tagData in msgCallbackModel.tagDatas)
					{
						if (!dictionary.ContainsKey(tagData.Key))
						{
							dictionary.Add(tagData.Key, tagData.Value);
						}
					}
					ReadWriteResult<IReadOnlyDictionary<string, DataQuality?>> result = _variableTypeDeterminer.WriteVariableAsync(dictionary).Result;
					fullLinkReadTagsResponseExtend = new FullLinkReadTagsResponseExtend();
					fullLinkReadTagsResponseExtend.cmd = "write-rsp";
					fullLinkReadTagsResponseExtend.requestId = msgCallbackModel.requestId;
					fullLinkReadTagsResponseExtend.traceId = msgCallbackModel.traceId;
					Dictionary<string, SiotTagDataQuality> dictionary2 = new Dictionary<string, SiotTagDataQuality>();
					if (result?.Content != null)
					{
						foreach (KeyValuePair<string, DataQuality?> item in result.Content)
						{
							dictionary2.Add(item.Key, ToSiotTagDataQuality(item.Value));
						}
					}
					fullLinkReadTagsResponseExtend.body = new WriteTagsResponse
					{
						TagResults = dictionary2
					};
				}
			}
			catch (Exception)
			{
			}
			if (fullLinkReadTagsResponseExtend != null)
			{
				string s = JsonConvert.SerializeObject(fullLinkReadTagsResponseExtend);
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length + 1);
				try
				{
					Marshal.Copy(bytes, 0, intPtr, bytes.Length);
					Marshal.WriteByte(intPtr, bytes.Length, 0);
					CloudSdk.SYC_CLOUD_SDK_Result(handle, intPtr, bytes.Length);
					return;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void ExitService()
	{
		Instances.ForEach((UpCloudProvider instance) =>
		{
			instance.Dispose();
		});
	}

	private void Cache_TagChanged(object? sender, TagChangedEventArgs e)
	{
		if (Instances.Count == 0 || e?.Changeds == null || (e != null && e.Changeds.Count == 0))
		{
			return;
		}
		Dictionary<string, ResponseData> dictionary = new Dictionary<string, ResponseData>();
		foreach (TagValueChanged changed in e.Changeds)
		{
			if (changed.New != null && !string.IsNullOrEmpty(changed.Name) && !dictionary.ContainsKey(changed.Name))
			{
				dictionary.Add(changed.Name, new ResponseData
				{
					Data = changed.New.Value?.ToString(),
					Quality = (int)changed.New.DataQuality.Value
				});
			}
		}
		string json = JsonConvert.SerializeObject(new
		{
			body = new
			{
				tagDatas = dictionary
			}
		});
		Instances.ForEach((UpCloudProvider instance) =>
		{
			instance.SYC_CLOUD_SDK_Update(json);
		});
	}

	private IDictionary<string, ResponseData> ToResponseData(IVariableValue? @new)
	{
		return new Dictionary<string, ResponseData> { 
		{
			@new.Tag?.Name,
			new ResponseData
			{
				Data = @new.Value?.ToString(),
				Quality = (int)@new.DataQuality.Value
			}
		} };
	}

	private SiotTagDataQuality ToSiotTagDataQuality(DataQuality? value)
	{
		return value switch
		{
			DataQuality.Good => SiotTagDataQuality.Good, 
			DataQuality.NotExist => SiotTagDataQuality.NotExist, 
			DataQuality.NotFormat => SiotTagDataQuality.NotFormat, 
			DataQuality.DeviceDisconnect => SiotTagDataQuality.DeviceDisconnect, 
			DataQuality.Other => SiotTagDataQuality.Other, 
			_ => SiotTagDataQuality.NotInited, 
		};
	}
}
