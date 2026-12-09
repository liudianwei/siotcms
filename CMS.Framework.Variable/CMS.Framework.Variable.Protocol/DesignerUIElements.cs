using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace CMS.Framework.Variable.Protocol;

public class DesignerUIElements : List<DesignerUIElement>
{
	public DesignerUIElements Restore(IEnumerable<UIElementFilter>? filters = null)
	{
		if (filters != null)
		{
			using List<DesignerUIElement>.Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DesignerUIElement item = enumerator.Current;
				UIElementFilter exist = filters.FirstOrDefault((UIElementFilter e) => e.Key == item.key);
				if (exist == null)
				{
					continue;
				}
				if (item.IsValue)
				{
					item.valueRule.defaultValue = exist.Value;
				}
				else if (item.IsSelect)
				{
					item.selectValue = item.selectValues.FirstOrDefault((Element_SelectValue e) => e.Key == exist.Value);
				}
			}
		}
		return this;
	}

	public string GetDisplayAddress(string dataType)
	{
		if (this.Any())
		{
			string text = this.Last()?.DisplayAddress;
			text = text.Replace("{dataType}", dataType);
			using List<DesignerUIElement>.Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DesignerUIElement current = enumerator.Current;
				text = text.Replace("{" + current.key + "}", (current.selectValue?.Key ?? current.valueRule?.FormatDefaultValue) ?? "");
			}
			return text;
		}
		return null;
	}

	public string GetStrLength()
	{
		return this.FirstOrDefault((DesignerUIElement e) => e.IsStrLength)?.valueRule?.defaultValue;
	}

	public bool Validate(out string error)
	{
		error = null;
		using (List<DesignerUIElement>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DesignerUIElement current = enumerator.Current;
				if (!current.IsValue)
				{
					continue;
				}
				if (string.IsNullOrEmpty(current.valueRule.defaultValue))
				{
					error = "抱歉，" + current.name + "不可为空，请输入！";
					return false;
				}
				bool flag = int.TryParse(current.valueRule.defaultValue, out var result);
				if (current.valueRule.minValue.HasValue && current.valueRule.maxValue.HasValue)
				{
					if (!flag || result > current.valueRule.maxValue || result < current.valueRule.minValue)
					{
						error = $"抱歉，{current.name}格式不正确，只能输入{current.valueRule.minValue}至{current.valueRule.maxValue}之间的整数！";
						return false;
					}
				}
				else if (current.valueRule.minValue.HasValue)
				{
					if (!flag || result < current.valueRule.minValue)
					{
						error = $"抱歉，{current.name}格式不正确，只能输入大于等于{current.valueRule.minValue}的整数！";
						return false;
					}
				}
				else if (current.valueRule.maxValue.HasValue && (!flag || result > current.valueRule.maxValue))
				{
					error = $"抱歉，{current.name}格式不正确，只能输入小于等于{current.valueRule.maxValue}的整数！";
					return false;
				}
				if (!string.IsNullOrEmpty(current.valueRule.rule) && !Regex.IsMatch(current.valueRule.defaultValue, current.valueRule.rule))
				{
					error = "抱歉，" + current.name + "格式不正确，请输入！";
					return false;
				}
			}
		}
		return true;
	}

	public void ProcessAdvanced()
	{
		using List<DesignerUIElement>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			DesignerUIElement current = enumerator.Current;
			JToken jToken = current.TryGetValue(current.key + "_Advanced");
			if (jToken == null)
			{
				continue;
			}
			string text = jToken["Title"]?.ToString();
			if (text == null)
			{
				continue;
			}
			current.name = text;
			using List<DesignerUIElement>.Enumerator enumerator2 = GetEnumerator();
			while (enumerator2.MoveNext())
			{
				DesignerUIElement current2 = enumerator2.Current;
				current.name = current.name.Replace("{" + current2.key + "}", current2.selectValue?.Key ?? "");
			}
		}
	}
}
