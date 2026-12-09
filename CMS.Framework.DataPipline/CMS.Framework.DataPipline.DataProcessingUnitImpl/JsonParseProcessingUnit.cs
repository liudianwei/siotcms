using System;
using System.Collections.Generic;
using CMS.Framework.DataPipline.Abstractions;
using CMS.Framework.DataPipline.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.DataPipline.DataProcessingUnitImpl;

public class JsonParseProcessingUnit : DataProcessingUnitBase<JsonParseProcessingUnitConfig>
{
	private new readonly ILogger<JsonParseProcessingUnit> _logger;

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
					Dictionary<string, object> data = ParseJsonToPathValueDictionary(text2);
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
				_logger.LogWarning(exception, "Json解析发生异常，jsonValue：" + text);
			}
		});
	}

	public override void Configure(List<IDataPipelineParts> parentPipeline)
	{
	}

	public JsonParseProcessingUnit(JsonParseProcessingUnitConfig config, ILogger<JsonParseProcessingUnit> logger)
		: base(config, (ILogger<DataProcessingUnitBase<JsonParseProcessingUnitConfig>>)logger)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
	}

	public Dictionary<string, object> ParseJsonToPathValueDictionary(string json)
	{
		JToken token = JToken.Parse(json);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		JsonToDictionary(token, "ROOT", dictionary);
		return dictionary;
	}

	private void JsonToDictionary(JToken token, string prefix, Dictionary<string, object> dict)
	{
		switch (token.Type)
		{
		case JTokenType.Object:
		{
			foreach (JProperty item in token.Children<JProperty>())
			{
				JsonToDictionary(item.Value, JoinPrefix(prefix, item.Name), dict);
			}
			break;
		}
		case JTokenType.Array:
		{
			int num = 0;
			{
				foreach (JToken item2 in token.Children())
				{
					JsonToDictionary(item2, JoinPrefix(prefix, $"[{num}]", needDot: false), dict);
					num++;
				}
				break;
			}
		}
		default:
			dict.Add(prefix, ((JValue)token).Value);
			break;
		}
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
