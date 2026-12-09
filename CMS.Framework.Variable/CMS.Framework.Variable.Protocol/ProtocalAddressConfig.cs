using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.Variable.Protocol;

public class ProtocalAddressConfig
{
	private ProtocalAddressConfigContext _protocalAddressConfigContext = new ProtocalAddressConfigContext();

	public List<Element> elements { get; set; }

	public List<BatchAddConfig> batchAddConfigs { get; set; }

	public List<JObject> designer { get; set; }

	public IEnumerable<string> GenerateAddresses(string model, string dataType, string? address, string? strLength, int count, bool reverse = false)
	{
		int increase = ((!reverse) ? 1 : (-1));
		List<BatchAddConfig> configs = new List<BatchAddConfig>();
		DesignerUIElements elements = Generate(model, dataType, address, null, out JObject matchItem, out List<UIElementFilter> filters);
		if (matchItem != null && matchItem.TryGetValue("BatchAddConfig", out JToken value))
		{
			do
			{
				JProperty jProperty = value.Children().OfType<JProperty>().FirstOrDefault((JProperty e) => filters.Any((UIElementFilter f) => f.Key == e.Name));
				if (jProperty == null)
				{
					break;
				}
				BatchAddConfig batchAddConfig = JsonConvert.DeserializeObject<BatchAddConfig>(jProperty.Value.ToString());
				batchAddConfig.Key = jProperty.Name;
				batchAddConfig.step = batchAddConfig.step ?? "1";
				batchAddConfig.format = batchAddConfig.format ?? "10";
				configs.Add(batchAddConfig);
				value = value[batchAddConfig.Key];
			}
			while (value != null);
		}
		configs.Reverse();
		for (int c = 0; c < count; c++)
		{
			if (configs.Any())
			{
				bool flag = false;
				for (int num = 0; num < configs.Count; num++)
				{
					BatchAddConfig config = configs[num];
					DesignerUIElement designerUIElement = elements.FirstOrDefault((DesignerUIElement e) => e.key == config.Key);
					if (designerUIElement == null)
					{
						break;
					}
					if (designerUIElement.IsSelect)
					{
						List<Element_SelectValue> list = designerUIElement.selectValues;
						if (matchItem.TryGetValue(designerUIElement.key, out JToken value2) && value2.Type == JTokenType.Array && value2.Any())
						{
							list = list.Where((Element_SelectValue e) => value2.Children().Contains(e.Key)).ToList();
						}
						int num2 = list.IndexOf(designerUIElement.selectValue) + increase;
						if (!reverse && num2 > list.Count - 1)
						{
							num2 = 0;
							flag = true;
						}
						else if (reverse && num2 < 0)
						{
							num2 = list.Count - 1;
							flag = true;
						}
						designerUIElement.selectValue = list[num2];
					}
					else if (designerUIElement.IsValue && (flag || num == 0))
					{
						flag = config.Increase(strLength, config, designerUIElement, reverse);
					}
				}
				yield return elements.GetDisplayAddress(dataType);
			}
			else
			{
				yield return address;
			}
		}
	}

	private DesignerUIElements Generate(string model, string dataType, string? address, string? strLength, out JObject? matchItem, out List<UIElementFilter> filters)
	{
		UpdateFixedFilter(model, dataType);
		DesignerUIElements source = Refresh();
		UpdateFixedFilter(model, dataType);
		filters = new List<UIElementFilter>();
		matchItem = null;
		if (!string.IsNullOrWhiteSpace(address) && elements != null && designer != null)
		{
			foreach (JObject item2 in GetFitItem(designer))
			{
				if (!item2.TryGetValue("displayAddress", out JToken value))
				{
					continue;
				}
				filters.Clear();
				string text = value.ToString();
				text = text.Replace(".", "\\u002E");
				List<string> list = (from Match p in Regex.Matches(text, "{[^{}]*}")
					select p.Value).ToList();
				foreach (KeyValuePair<string, JToken> item in item2)
				{
					Element element = elements.FirstOrDefault((Element e) => e.key == item.Key);
					if (element == null)
					{
						continue;
					}
					element = element.CopySth();
					element.Overwrite(item2);
					string text2 = null;
					if (element.IsSelect)
					{
						string[] array = (from e in item.Value.Children()
							select e?.ToString()).ToArray();
						if (!array.Any())
						{
							array = element.SelectValues_Real?.Select((Element_SelectValue e) => e.Key).ToArray();
						}
						if (array != null)
						{
							text2 = string.Join("|", array);
						}
					}
					else if (element.IsValue)
					{
						text2 = element.valueRule?.rule ?? string.Empty;
						text2 = text2.Replace("^", "");
						text2 = text2.Replace("$", "");
					}
					if (!string.IsNullOrEmpty(text2))
					{
						text2 = "(" + text2 + ")";
						text = text.Replace("{" + item.Key + "}", text2 ?? "");
						if (!element.IsVirtual)
						{
							filters.Add(new UIElementFilter
							{
								Key = item.Key
							});
						}
					}
				}
				text = "^" + text + "$";
				Match match = Regex.Match(address, text);
				if (!match.Success)
				{
					continue;
				}
				for (int num = 0; num < filters.Count; num++)
				{
					int num2 = list.IndexOf("{" + filters[num].Key + "}");
					if (num2 != -1)
					{
						filters[num].Value = match.Groups[num2 + 1].Value;
					}
				}
				foreach (UIElementFilter filter in filters)
				{
					UpdateFilter(filter.Key, filter.Value);
				}
				matchItem = item2;
				break;
			}
		}
		DesignerUIElements designerUIElements = Refresh();
		DesignerUIElement selectItem = designerUIElements.FirstOrDefault((DesignerUIElement e) => e.IsSelect);
		if (selectItem != null)
		{
			selectItem.selectValues = source.First((DesignerUIElement e) => e.key == selectItem.key).selectValues;
		}
		if (!string.IsNullOrWhiteSpace(strLength))
		{
			ValueRule valueRule = designerUIElements.FirstOrDefault((DesignerUIElement e) => e.IsStrLength)?.valueRule;
			if (valueRule != null)
			{
				valueRule.defaultValue = strLength;
			}
		}
		return designerUIElements;
	}

	public DesignerUIElements Generate(string model, string dataType, string address, string strLength, DesignerUIElements? oldElements = null, IEnumerable<UIElementFilter>? filters = null)
	{
		JObject matchItem;
		List<UIElementFilter> filters2;
		if (oldElements == null)
		{
			return Generate(model, dataType, address, strLength, out matchItem, out filters2);
		}
		return RestoreContext(model, dataType, oldElements, filters).Refresh(oldElements);
	}

	private ProtocalAddressConfig RestoreContext(string model, string dataType, DesignerUIElements? oldElements = null, IEnumerable<UIElementFilter>? filters = null)
	{
		UpdateFixedFilter(model, dataType);
		oldElements?.Restore(filters);
		if (filters != null && filters.Count() > 0)
		{
			foreach (UIElementFilter filter in filters)
			{
				if (elements.FirstOrDefault((Element e) => e.key == filter.Key)?.type == "select")
				{
					UpdateFilter(filter.Key, filter.Value);
				}
				if (filter.IsCurrentChanged)
				{
					break;
				}
			}
		}
		return this;
	}

	private IEnumerable<JObject> GetFitItem(IEnumerable<JObject> designer)
	{
		List<JObject> list = new List<JObject>();
		foreach (JObject item2 in designer)
		{
			bool flag = false;
			foreach (UIElementFilter filter in _protocalAddressConfigContext.Filters)
			{
				if (item2.TryGetValue(filter.Key, out JToken value))
				{
					List<string> list2 = value.ToObject<List<string>>();
					if (value.Type == JTokenType.Array && value.Any() && !list2.Contains(filter.Value))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(item2);
			}
		}
		foreach (UIElementFilter item in _protocalAddressConfigContext.Filters)
		{
			if (list.Any((JObject e) => e.TryGetValue(item.Key, out JToken value2) && value2.Any()))
			{
				list = list.Where((JObject e) => e.TryGetValue(item.Key, out JToken value2) && value2.Any()).ToList();
			}
		}
		return list;
	}

	private DesignerUIElements Convert(UIElementFilter foreFilter)
	{
		DesignerUIElements designerUIElements = new DesignerUIElements();
		if (elements != null && designer != null)
		{
			foreach (JObject item2 in GetFitItem(designer))
			{
				foreach (KeyValuePair<string, JToken> item in item2)
				{
					Element element = elements.FirstOrDefault((Element e) => e.key == item.Key && !e.IsVirtual);
					if (element == null)
					{
						continue;
					}
					DesignerUIElement designerUIElement = designerUIElements.FirstOrDefault((DesignerUIElement e) => e.key == element.key) ?? new DesignerUIElement(element, item2);
					foreFilter = _protocalAddressConfigContext.Filters.FirstOrDefault((UIElementFilter e) => e.Key == element.key);
					if (element.IsSelect)
					{
						designerUIElement.selectValues = designerUIElement.selectValues ?? new List<Element_SelectValue>();
						foreach (Element_SelectValue selectedValue in element.SelectValues_Real.Where((Element_SelectValue e) => !item.Value.Any() || item.Value.Any((JToken f) => f.ToString() == e.Key)))
						{
							if (!designerUIElement.selectValues.Any((Element_SelectValue e) => e.Key == selectedValue.Key))
							{
								designerUIElement.selectValues.Add(selectedValue);
							}
						}
						string selectValue = foreFilter?.Value ?? element.selectValue;
						designerUIElement.selectValue = designerUIElement.selectValues.FirstOrDefault((Element_SelectValue e) => e.Key == selectValue) ?? designerUIElement.selectValues.FirstOrDefault();
					}
					else if (element.IsValue && foreFilter != null && foreFilter.Value != null)
					{
						designerUIElement.valueRule.defaultValue = foreFilter.Value;
					}
					if (!designerUIElements.Contains(designerUIElement))
					{
						designerUIElements.Add(designerUIElement);
					}
				}
			}
		}
		designerUIElements.ProcessAdvanced();
		return designerUIElements;
	}

	private DesignerUIElements Refresh(DesignerUIElements oldElements = null)
	{
		DesignerUIElements designerUIElements = new DesignerUIElements();
		DesignerUIElement designerUIElement = null;
		UIElementFilter uIElementFilter = _protocalAddressConfigContext.Filters.Last();
		do
		{
			if (designerUIElement != null)
			{
				_protocalAddressConfigContext.UpdateFilter(designerUIElement.key, designerUIElement.selectValue?.Key, addIfNotexist: true);
			}
			DesignerUIElements designerUIElements2 = Convert(uIElementFilter);
			designerUIElement = AddNextItem(designerUIElements2, designerUIElements);
		}
		while (designerUIElement != null);
		if (oldElements != null)
		{
			DesignerUIElements designerUIElements3 = new DesignerUIElements();
			foreach (DesignerUIElement oldElement in oldElements)
			{
				designerUIElements3.Add(oldElement);
				if (oldElement.key == uIElementFilter.Key)
				{
					break;
				}
			}
			bool flag = false;
			foreach (DesignerUIElement item2 in designerUIElements)
			{
				if (flag)
				{
					designerUIElements3.Add(item2);
				}
				if (item2.key == uIElementFilter.Key)
				{
					flag = true;
				}
			}
			designerUIElements = designerUIElements3;
		}
		foreach (DesignerUIElement item in designerUIElements.Where((DesignerUIElement e) => e.IsValue))
		{
			DesignerUIElement designerUIElement2 = oldElements?.FirstOrDefault((DesignerUIElement e) => e.key == item.key);
			if (designerUIElement2 != null)
			{
				string defaultValue = item.valueRule.defaultValue;
				item.valueRule.defaultValue = designerUIElement2.valueRule.defaultValue;
				if (!designerUIElements.Validate(out string _))
				{
					item.valueRule.defaultValue = defaultValue;
				}
			}
		}
		return designerUIElements;
	}

	private DesignerUIElement AddNextItem(DesignerUIElements designerUIElements, DesignerUIElements result)
	{
		foreach (DesignerUIElement item in designerUIElements)
		{
			if (!result.Any((DesignerUIElement e) => e.key == item.key))
			{
				result.Add(item);
				return item;
			}
		}
		return null;
	}

	public ProtocalAddressConfig UpdateFilter(string key, string value)
	{
		_protocalAddressConfigContext.UpdateFilter(key, value);
		return this;
	}

	public ProtocalAddressConfig UpdateFixedFilter(string model, string dataType)
	{
		UpdateFilter("model", model);
		UpdateFilter("dataType", dataType);
		return this;
	}

	public static ProtocalAddressConfig GetDefaultConfig()
	{
		return new ProtocalAddressConfig
		{
			elements = new List<Element>
			{
				new Element
				{
					key = "Address",
					name = "变量地址",
					type = "value",
					valueRule = new ValueRule
					{
						rule = "^.+$"
					}
				},
				new Element
				{
					key = "Length",
					name = "长度",
					type = "value",
					systemType = "StrLength"
				}
			},
			designer = JsonConvert.DeserializeObject<List<JObject>>("\r\n                    [\r\n                        {\r\n\t\t\t\t            \"model\": [],\r\n\t\t\t\t            \"dataType\": [],\r\n\t\t\t\t            \"Address\": [],\r\n\t\t\t\t            \"displayAddress\": \"{Address}\"\r\n\t\t\t            },\r\n\t\t\t            {\r\n\t\t\t\t            \"model\": [],\r\n\t\t\t\t            \"dataType\": [\r\n\t\t\t\t\t            \"字符串\",\r\n\t\t\t\t\t            \"宽字符串\",\r\n\t\t\t\t\t            \"文本变量8位字符集\",\r\n\t\t\t\t\t            \"文本变量16位字符集\",\r\n                                \"ASCII字符集\"\r\n\t\t\t\t            ],\r\n\t\t\t\t            \"Address\": [],\r\n\t\t\t\t            \"Length\": [],\r\n\t\t\t\t            \"displayAddress\": \"{Address}\"\r\n\t\t\t            }\r\n                    ]\r\n                ")
		};
	}
}
