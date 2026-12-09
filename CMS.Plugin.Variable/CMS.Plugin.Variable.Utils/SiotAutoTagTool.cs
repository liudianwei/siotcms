using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.Protocol;
using CMS.Framework.Variable.TunnelConfig;
using CMS.Plugin.Variable.Models.AutoTag;
using Newtonsoft.Json.Linq;
using SYC.SIOT.Client;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.Variable.Utils;

internal static class SiotAutoTagTool
{
	private static ConcurrentDictionary<int, string> connectDic = new ConcurrentDictionary<int, string>();

	private static SemaphoreSlim connectLock = new SemaphoreSlim(1, 1);

	public static async Task<SiotAutoTagResult> GetAutoTagFromSiotAsync(ISiotTagQueryClient siotClient, ProtocolInfo protocol, int tunnelId, IOTunnelConfig tunnelConfig, string? node, string? dataType, string? keyword, int? skip, int? take)
	{
		SiotAutoTagResult result = new SiotAutoTagResult();
		try
		{
			SiotAutoTagResult siotAutoTagResult = result;
			siotAutoTagResult.AutoTagInfo = await GetAutoTagFromSiotActionAsync(siotClient, protocol, tunnelId, tunnelConfig, node, dataType, keyword, skip, take);
			result.Result = true;
		}
		catch (Exception ex)
		{
			result.Result = false;
			result.Message = ex.Message;
		}
		return result;
	}

	public static async Task<SiotCodeResult> StopAutoTagFromSiotAsync(ISiotTagQueryClient siotClient, int tunnelId)
	{
		if (connectDic.ContainsKey(tunnelId))
		{
			string deviceId = connectDic[tunnelId];
			await connectLock.WaitAsync();
			try
			{
				return await siotClient.CloseDeviceConnectionAsync(deviceId);
			}
			finally
			{
				connectDic.TryRemove(tunnelId, out string _);
				connectLock.Release();
			}
		}
		return SiotCodeResult.Succeed;
	}

	private static async Task<AutoTagInfo> GetAutoTagFromSiotActionAsync(ISiotTagQueryClient siotClient, ProtocolInfo protocol, int tunnelId, IOTunnelConfig tunnelConfig, string? node, string? dataType, string? keyword, int? skip, int? take)
	{
		AutoTagInfo info = new AutoTagInfo();
		info.Fields = (protocol.BrowseLabelTree ? AutoTagFiledInfo.DefaultFields : AutoTagFiledInfo.NotTreeFields);
		await connectLock.WaitAsync();
		string deviceId;
		try
		{
			if (connectDic.ContainsKey(tunnelId))
			{
				deviceId = connectDic[tunnelId];
			}
			else
			{
				SiotTagDeviceConnectConfig deviceConfig = new SiotTagDeviceConnectConfig
				{
					Model = tunnelConfig.Model,
					Supplier = tunnelConfig.Suppiler,
					ProtocolName = tunnelConfig.Protocol,
					Params = JObject.Parse(JsonSerializer.Serialize(tunnelConfig.Parameters)),
					ProtocolType = protocol.Type
				};
				SiotTagDeviceConnectResult siotTagDeviceConnectResult = await siotClient.OpenDeviceConnectionAsync(deviceConfig);
				if (siotTagDeviceConnectResult.Code != SiotCodeResult.Succeed)
				{
					throw new Exception("设备连接失败！");
				}
				deviceId = siotTagDeviceConnectResult.DeviceId;
				connectDic.AddOrUpdate(tunnelId, deviceId, (int key, string value) => deviceId);
			}
		}
		finally
		{
			connectLock.Release();
		}
		SiotTagDeviceVarInfoResult siotTagDeviceVarInfoResult = await siotClient.GetVarInfosAsync(deviceId, node, dataType, keyword, skip, take);
		if (siotTagDeviceVarInfoResult.Code != SiotCodeResult.Succeed)
		{
			throw new Exception("获取标签信息失败！");
		}
		info.Groups = siotTagDeviceVarInfoResult.TagNodes?.Select((KeyValuePair<string, int> x) => new AutoTagGroupItem
		{
			Index = (string.IsNullOrWhiteSpace(node) ? x.Key : (node + ";" + x.Key)),
			Name = x.Key,
			Type = x.Value
		}).ToArray();
		info.Tags = siotTagDeviceVarInfoResult.TagInfos?.Select((SiotTagDeviceVarInfo p) =>
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			AutoTagFiledInfo[] fields = info.Fields;
			foreach (AutoTagFiledInfo obj in fields)
			{
				Dictionary<string, object> dictionary2 = dictionary;
				string key = obj.Key;
				dictionary2.Add(key, obj.Key switch
				{
					"name" => (object)p.TagName, 
					"node" => node, 
					"type" => p.TagType, 
					_ => null, 
				});
			}
			return new AutoTagItem
			{
				Index = 0,
				FieldValue = dictionary,
				TagValue = new AutoTagAddInfo
				{
					Name = p.VarName,
					Type = (VariableDataTypeConverter.ToTypeIndex(VariableDataTypeConverter.FromTypeString(p.TagType)) ?? (-1)),
					Address = p.TagAddress,
					StringLength = p.TagStrLen
				}
			};
		}).ToArray();
		return info;
	}
}
