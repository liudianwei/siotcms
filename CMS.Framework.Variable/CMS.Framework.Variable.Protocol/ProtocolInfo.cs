using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.Variable.Protocol;

public class ProtocolInfo
{
	[JsonPropertyName("protocalKey")]
	public string Key { get; set; } = string.Empty;

	[JsonPropertyName("protocalName")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("protocalSupportDesc")]
	public string SupportDesc { get; set; } = string.Empty;

	[JsonPropertyName("protocalScanParam")]
	public bool HasScanParam { get; set; }

	[JsonPropertyName("protocalType")]
	public string Type { get; set; } = "TCP";

	[JsonPropertyName("protocalDeviceType")]
	public string DeviceType { get; set; } = string.Empty;

	[JsonPropertyName("protocalBrowseLabel")]
	public bool BrowseLabel { get; set; }

	[JsonPropertyName("protocalLabelTree")]
	public bool BrowseLabelTree { get; set; }

	[JsonPropertyName("protocalCncChannel")]
	public string[] CncChannel { get; set; } = Array.Empty<string>();

	[JsonPropertyName("IsShowProtocalName")]
	public bool IsSubProtocal { get; set; }

	[JsonPropertyName("protocalDataType")]
	public ProtocolDataType[] DataTypes { get; set; } = Array.Empty<ProtocolDataType>();

	[JsonPropertyName("protocalSuppiler")]
	public ProtocolSuppiler[] Suppilers { get; set; } = new ProtocolSuppiler[1]
	{
		new ProtocolSuppiler()
	};

	[JsonPropertyName("protocalParams")]
	public ProtocolArgument[] Arguments { get; set; } = Array.Empty<ProtocolArgument>();

	[JsonPropertyName("advancedParams")]
	public ProtocolAdvancedArgument[] AdvancedArguments { get; set; } = Array.Empty<ProtocolAdvancedArgument>();

	[JsonPropertyName("protocalAddressRule")]
	public string AddressRule { get; set; } = string.Empty;

	[JsonPropertyName("protocalAddressConfig")]
	public JsonDocument? AddressConfig { get; set; }

	[JsonPropertyName("siteParam")]
	public ProtocolSiteArgument? SiteArguments { get; set; }

	public ProtocalAddressConfig GetProtocalAddressConfig()
	{
		ProtocalAddressConfig protocalAddressConfig = JsonConvert.DeserializeObject<ProtocalAddressConfig>(AddressConfig?.RootElement.ToString() ?? string.Empty);
		protocalAddressConfig = protocalAddressConfig ?? ProtocalAddressConfig.GetDefaultConfig();
		protocalAddressConfig.elements = protocalAddressConfig.elements ?? new List<Element>();
		if (!protocalAddressConfig.elements.Any((Element e) => e.key == "dataType"))
		{
			protocalAddressConfig.elements.Add(new Element
			{
				IsVirtual = true,
				type = "select",
				key = "dataType",
				SelectValues_Real = DataTypes?.SelectMany((ProtocolDataType e) => e.Type).Distinct()?.Select((string e) => new Element_SelectValue
				{
					Key = e,
					Value = e
				}).ToList()
			});
		}
		foreach (Element element in protocalAddressConfig.elements)
		{
			if (element.IsStrLength)
			{
				element.valueRule = new ValueRule
				{
					defaultValue = "1",
					minValue = 1,
					maxValue = 255,
					rule = "^.+$"
				};
			}
			if (element.selectValues == null || element.SelectValues_Real != null)
			{
				continue;
			}
			element.SelectValues_Real = new List<Element_SelectValue>();
			foreach (JToken selectValue in element.selectValues)
			{
				if (selectValue.Type == JTokenType.Object)
				{
					element.SelectValues_Real.Add(new Element_SelectValue
					{
						Key = selectValue["key"].ToString(),
						Value = selectValue["name"].ToString()
					});
				}
				else
				{
					element.SelectValues_Real.Add(new Element_SelectValue
					{
						Key = selectValue.ToString(),
						Value = selectValue.ToString()
					});
				}
			}
		}
		return protocalAddressConfig;
	}
}
