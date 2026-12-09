using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class XMLParseProcessingUnit : DataProcessingUnitBase<XMLParseProcessingUnitConfig>
{
	private new readonly ILogger<XMLParseProcessingUnit> _logger;

	protected override void Process(List<DataMessage> messages)
	{
		messages.ForEach((DataMessage p) =>
		{
			string text = string.Empty;
			try
			{
				if (p.GetFlowDynamicParamMap().TryGetValue(Config.InputDataKey, out object value) && value is string text2)
				{
					text = text2;
					IDictionary<string, object> data = ParseXMLToPathValueDictionary(text2);
					p.UpdateProcessFlowInfo(this, new ProcessFlowPayload
					{
						Data = data
					});
				}
				else
				{
					_logger.LogWarning("未能在flowParamMap中找到键为" + Config.InputDataKey + "的字符串对象");
				}
			}
			catch (Exception exception)
			{
				_logger.LogWarning(exception, "XML解析发生异常，xmlValue：" + text);
			}
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public XMLParseProcessingUnit(XMLParseProcessingUnitConfig config, ILogger<XMLParseProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<XMLParseProcessingUnitConfig>>)logger)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	private IDictionary<string, object> ParseXMLToPathValueDictionary(string xmlValue)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(xmlValue);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		ParseXmlNode(xmlDocument.DocumentElement, xmlDocument.DocumentElement.Name, dictionary);
		return dictionary;
	}

	public void ParseXmlNode(XmlNode node, string prefix, Dictionary<string, object> dict)
	{
		if (node.Attributes != null)
		{
			foreach (XmlAttribute attribute in node.Attributes)
			{
				string key = JoinPrefix(prefix, attribute.Name);
				dict.Add(key, attribute.Value);
			}
		}
		if (node.HasChildNodes)
		{
			Dictionary<string, List<XmlNode>> dictionary = (from XmlNode n in node.ChildNodes
				group n by n.Name).ToDictionary((IGrouping<string, XmlNode> g) => g.Key, (IGrouping<string, XmlNode> g) => g.ToList());
			{
				foreach (string key2 in dictionary.Keys)
				{
					List<XmlNode> list = dictionary[key2];
					for (int num = 0; num < list.Count; num++)
					{
						if (list[num].HasChildNodes)
						{
							string prefix2 = ((list.Count > 1) ? JoinPrefix(prefix, $"{list[num].Name}[{num}]") : JoinPrefix(prefix, list[num].Name ?? ""));
							ParseXmlNode(list[num], prefix2, dict);
						}
						else
						{
							ParseXmlNode(list[num], prefix, dict);
						}
					}
				}
				return;
			}
		}
		dict.Add(prefix, node.InnerText);
	}

	private string JoinPrefix(string prefix, string name, bool needDot = true)
	{
		if (needDot)
		{
			if (!string.IsNullOrEmpty(prefix))
			{
				return prefix + "." + name;
			}
			return name;
		}
		if (!string.IsNullOrEmpty(prefix))
		{
			return prefix + name;
		}
		return name;
	}
}
