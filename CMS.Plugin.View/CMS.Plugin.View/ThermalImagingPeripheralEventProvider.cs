using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using CMS.Plugin.View.Models;
using CMS.Unit.Peripheral.Abstractions;
using CMS.Unit.Peripheral.Models;
using CMS.Unit.Peripheral.Respository;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.View;

internal class ThermalImagingPeripheralEventProvider : IPeripheralEventProvider
{
	public readonly record struct ChannelEvent
	{
		public string CapabilityId { get; }

		public string CapabilityName { get; }

		public int Sort { get; }

		public int EventCode { get; }

		public string? EventSubCode { get; }

		public ThermalImagingPeripheralClassic.EventTypes Classic { get; }

		public ChannelEvent(string capabilityId, string capabilityName, int sort, int eventCode, string? eventSubCode, ThermalImagingPeripheralClassic.EventTypes classic)
		{
			CapabilityId = capabilityId;
			CapabilityName = capabilityName;
			Sort = sort;
			EventCode = eventCode;
			EventSubCode = eventSubCode;
			Classic = classic;
		}

		public ThermalImagingPeripheralCapabilityAddition ToAddition()
		{
			return new ThermalImagingPeripheralCapabilityAddition
			{
				Code = EventCode,
				SubCode = EventSubCode,
				Type = Classic
			};
		}
	}

	private readonly ILogger logger;

	internal static readonly ChannelEvent semaphoreAlarm = new ChannelEvent("semaphoreAlarm", "信号量报警", 0, 16384, "0", ThermalImagingPeripheralClassic.EventTypes.Basic);

	internal static readonly ChannelEvent tamperDetection = new ChannelEvent("tamperDetection", "视频丢失", 1, 16384, "2", ThermalImagingPeripheralClassic.EventTypes.Basic);

	internal static readonly ChannelEvent motionDetection = new ChannelEvent("motionDetection", "移动侦测", 2, 16384, "3", ThermalImagingPeripheralClassic.EventTypes.Basic);

	internal static readonly ChannelEvent shelteralarm = new ChannelEvent("shelteralarm", "视频遮挡", 3, 16384, "6", ThermalImagingPeripheralClassic.EventTypes.Basic);

	internal static readonly ChannelEvent crossWarning = new ChannelEvent("crossWarning", "穿越警戒面（越界侦测）", 0, 4354, "1", ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition);

	internal static readonly ChannelEvent entryArea = new ChannelEvent("entryArea", "目标进入区域", 1, 4354, "2", ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition);

	internal static readonly ChannelEvent exitArea = new ChannelEvent("exitArea", "目标离开区域", 2, 4354, "3", ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition);

	internal static readonly ChannelEvent perimeterInstrusion = new ChannelEvent("perimeterInstrusion", "周界入侵（区域入侵侦测）", 3, 4354, "4", ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition);

	internal static readonly ChannelEvent wandering = new ChannelEvent("wandering", "徘徊", 4, 4354, "5", ThermalImagingPeripheralClassic.EventTypes.AbnormalBehaviorRecognition);

	internal static readonly ChannelEvent facialCapture = new ChannelEvent("facialCapture", "人脸抓拍结果信息", 0, 4370, null, ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications);

	internal static readonly ChannelEvent facialCompare = new ChannelEvent("facialCompare", "人脸比对结果信息", 1, 10498, null, ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications);

	internal static readonly ChannelEvent helmetDetection = new ChannelEvent("helmetDetection", "安全帽检测", 2, 18835, "safetyHelmetDetection", ThermalImagingPeripheralClassic.EventTypes.IntelligentApplications);

	internal static readonly ChannelEvent temperature = new ChannelEvent("temperature", "火点检测报警", 0, 18833, null, ThermalImagingPeripheralClassic.EventTypes.ThermalImaging);

	internal static readonly ChannelEvent temperatureDetection = new ChannelEvent("temperatureDetection", "温度报警", 1, 21010, null, ThermalImagingPeripheralClassic.EventTypes.ThermalImaging);

	internal static readonly ChannelEvent temperatureDifference = new ChannelEvent("temperatureDifference", "温差报警", 2, 21009, null, ThermalImagingPeripheralClassic.EventTypes.ThermalImaging);

	internal static readonly ChannelEvent temperatureFireSmartFireDetect = new ChannelEvent("temperatureFireSmartFireDetect", "智能火点报警", 3, 24585, "fireSmartFireDetect", ThermalImagingPeripheralClassic.EventTypes.ThermalImaging);

	internal static readonly ChannelEvent temperatureSmokeAlarm = new ChannelEvent("temperatureSmokeAlarm", "智能烟雾报警", 4, 24585, "smokeAlarm", ThermalImagingPeripheralClassic.EventTypes.ThermalImaging);

	internal static readonly IReadOnlyList<ChannelEvent> AllKnowChannelEvents = new ChannelEvent[17]
	{
		semaphoreAlarm, tamperDetection, motionDetection, shelteralarm, crossWarning, entryArea, exitArea, perimeterInstrusion, wandering, facialCapture,
		facialCompare, helmetDetection, temperature, temperatureDetection, temperatureDifference, temperatureFireSmartFireDetect, temperatureSmokeAlarm
	};

	internal static readonly IReadOnlyList<ChannelEvent> AllExportChannelEvents = new ChannelEvent[13]
	{
		semaphoreAlarm, tamperDetection, motionDetection, shelteralarm, crossWarning, entryArea, exitArea, perimeterInstrusion, temperature, temperatureDetection,
		temperatureDifference, temperatureFireSmartFireDetect, temperatureSmokeAlarm
	};

	internal static readonly IReadOnlySet<string> AllKnowChannelEventIds = AllKnowChannelEvents.Select((ChannelEvent x) => x.CapabilityId).ToHashSet();

	internal static readonly IReadOnlyList<string> SupportRestoreCapability = new string[5] { motionDetection.CapabilityId, temperature.CapabilityId, temperatureDetection.CapabilityId, temperatureFireSmartFireDetect.CapabilityId, temperatureSmokeAlarm.CapabilityId };

	internal static readonly IReadOnlyList<string> SupportCapability = new string[7] { motionDetection.CapabilityId, shelteralarm.CapabilityId, tamperDetection.CapabilityId, temperature.CapabilityId, temperatureDetection.CapabilityId, temperatureFireSmartFireDetect.CapabilityId, temperatureSmokeAlarm.CapabilityId };

	internal static readonly IReadOnlyList<ChannelEvent> KnowChannelEvents = new ChannelEvent[7] { motionDetection, shelteralarm, tamperDetection, temperature, temperatureDetection, temperatureFireSmartFireDetect, temperatureSmokeAlarm };

	public ThermalImagingPeripheralEventProvider(ILogger logger)
	{
		this.logger = logger;
	}

	public async Task<PeripheralStats> GetPeripheralStatsAsync(string parameters, CancellationToken token = default(CancellationToken))
	{
		return (await TestConnectAsync(parameters, token)) ? PeripheralStats.Online : PeripheralStats.Offline;
	}

	public Task<bool> TestConnectAsync(string parameters, CancellationToken token = default(CancellationToken))
	{
		ThermalImagingPeripheralParamters thermalImagingPeripheralParamters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(parameters, ThermalImagingPeripheralParamters.JsonOptions);
		if (thermalImagingPeripheralParamters == null)
		{
			return Task.FromResult(result: false);
		}
		try
		{
			int num = CHCHelper.Login(thermalImagingPeripheralParamters.UserName, out var userId, out var _, thermalImagingPeripheralParamters.Password, thermalImagingPeripheralParamters.Ip, (ushort)thermalImagingPeripheralParamters.ServicePort);
			if (num == 0)
			{
				CHCHelper.Logout(userId);
			}
			return Task.FromResult(num == 0);
		}
		catch (Exception ex)
		{
			logger.LogError(ex.ToString());
			return Task.FromResult(result: false);
		}
	}

	private static string? GetAddition(string id)
	{
		ChannelEvent channelEvent = KnowChannelEvents.FirstOrDefault((ChannelEvent x) => x.CapabilityId == id);
		if (channelEvent.CapabilityId == null)
		{
			return null;
		}
		return new ThermalImagingPeripheralCapabilityAddition
		{
			SubCode = channelEvent.EventSubCode,
			Code = channelEvent.EventCode,
			Type = channelEvent.Classic
		}.ToJson();
	}

	public static string RemoveAllNamespaces(string xmlDocument)
	{
		return RemoveAllNamespaces(XElement.Parse(xmlDocument)).ToString();
	}

	private static XElement RemoveAllNamespaces(XElement xmlDocument)
	{
		if (!xmlDocument.HasElements)
		{
			XElement xElement = new XElement(xmlDocument.Name.LocalName);
			xElement.Value = xmlDocument.Value;
			{
				foreach (XAttribute item in xmlDocument.Attributes())
				{
					xElement.Add(item);
				}
				return xElement;
			}
		}
		return new XElement(xmlDocument.Name.LocalName, from el in xmlDocument.Elements()
			select RemoveAllNamespaces(el));
	}

	public static async Task<List<(string id, string name)>> GetChannelAsync(HttpClient httpClient, ThermalImagingPeripheralParamters pars, CancellationToken token = default(CancellationToken))
	{
		string requestUri = $"http://{pars.Ip}:{pars.HttpPort}/ISAPI/Event/channels/capabilities";
		using HttpResponseMessage rep = await httpClient.GetAsync(requestUri, token);
		List<(string id, string name)> channelIds = new List<(string, string)>();
		if (rep.StatusCode >= HttpStatusCode.BadRequest)
		{
			if (CHCHelper.Login(pars.UserName, out var userId, out var dvrInfo, pars.Password, pars.Ip, (ushort)pars.ServicePort) != 0)
			{
				throw new Exception("Login fail");
			}
			string requestUri2 = $"http://{pars.Ip}:{pars.HttpPort}/ISAPI/ContentMgmt/InputProxy/channels";
			string xmlDocument = await httpClient.GetStringAsync(requestUri2, token);
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.LoadXml(RemoveAllNamespaces(xmlDocument));
			XmlNodeList xmlNodeList = xmlDocument2.SelectNodes("//InputProxyChannel");
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				XmlNode? xmlNode = xmlNodeList[i];
				string innerText = xmlNode.SelectSingleNode("id").InnerText;
				string innerText2 = xmlNode.SelectSingleNode("name").InnerText;
				channelIds.Add((innerText, innerText2));
			}
			try
			{
				CHCHelper.ChannelInfo channelInfo = CHCHelper.GetChannelInfo(userId, dvrInfo, out var _);
				for (int j = 0; j < channelIds.Count; j++)
				{
					channelIds[j] = (channelInfo.DItems[j].No.ToString(), channelIds[j].name);
				}
			}
			finally
			{
				CHCHelper.Logout(userId);
			}
		}
		else
		{
			string xmlDocument3 = await rep.Content.ReadAsStringAsync();
			XmlDocument xmlDocument4 = new XmlDocument();
			xmlDocument4.LoadXml(RemoveAllNamespaces(xmlDocument3));
			XmlNodeList caps = xmlDocument4.SelectNodes("//ChannelEventCap");
			if (caps != null)
			{
				requestUri = $"http://{pars.Ip}:{pars.HttpPort}/ISAPI/System/Video/inputs/channels";
				string xmlDocument5 = await httpClient.GetStringAsync(requestUri, token);
				XmlDocument xmlDocument6 = new XmlDocument();
				xmlDocument6.LoadXml(RemoveAllNamespaces(xmlDocument5));
				XmlNodeList xmlNodeList2 = xmlDocument6.SelectNodes("//VideoInputChannel");
				int num = Math.Min(caps.Count, xmlNodeList2.Count);
				for (int k = 0; k < num; k++)
				{
					string innerText3 = caps[k].SelectSingleNode("channelID").InnerText;
					string innerText4 = xmlNodeList2[k].SelectSingleNode("name").InnerText;
					channelIds.Add((innerText3, innerText4));
				}
			}
		}
		return channelIds;
	}

	public async Task UpdateCapabilityAsync(UpdateCapabilityContext context, CancellationToken token = default(CancellationToken))
	{
		try
		{
			if (context.CurrentCapabilities.All((PeripheralCapability x) => !string.IsNullOrEmpty(x.Addition)))
			{
				return;
			}
			List<PeripheralCapability> source = new List<PeripheralCapability>();
			ThermalImagingPeripheralParamters thermalImagingPeripheralParamters = JsonSerializer.Deserialize<ThermalImagingPeripheralParamters>(context.Peripheral.Paramters, ThermalImagingPeripheralParamters.JsonOptions);
			using (new HttpClient(new SocketsHttpHandler
			{
				Credentials = new NetworkCredential(thermalImagingPeripheralParamters.UserName, thermalImagingPeripheralParamters.Password),
				KeepAlivePingPolicy = HttpKeepAlivePingPolicy.WithActiveRequests
			}))
			{
				foreach (PeripheralCapability item2 in source.Where((PeripheralCapability x) => !KnowChannelEvents.Any((ChannelEvent y) => y.CapabilityId == x.CapabilityId)).ToList())
				{
					context.Delete(item2);
				}
				foreach (ChannelEvent item in KnowChannelEvents)
				{
					PeripheralCapability peripheralCapability = source.FirstOrDefault((PeripheralCapability x) => x.CapabilityId == item.CapabilityId);
					if (peripheralCapability == null)
					{
						context.Add(new PeripheralCapability
						{
							CapabilityId = item.CapabilityId,
							CapabilityName = item.CapabilityName,
							PeripheralId = context.Peripheral.Id,
							Sort = item.Sort,
							Addition = GetAddition(item.CapabilityId)
						});
					}
					else
					{
						PeripheralCapability peripheralCapability2 = peripheralCapability.Copy();
						peripheralCapability2.CapabilityName = item.CapabilityName;
						peripheralCapability2.Sort = item.Sort;
						peripheralCapability2.Addition = GetAddition(item.CapabilityId);
						context.Update(peripheralCapability2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			logger.LogError(ex.ToString());
			throw new Exception("更新失败");
		}
	}
}
