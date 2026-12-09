using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Newtonsoft.Json;

namespace CMS.Framework.Variable.Protocol;

public class BatchAddConfig
{
	private static string FixChars = "0123456789ABCDEFGHJKLMNPQRSTUVWXYZ";

	[JsonIgnore]
	public string Key { get; set; }

	public string step { get; set; }

	public string format { get; set; }

	public bool FormatIsNumber => format != "String";

	[JsonIgnore]
	public int? ReallyStepValue { get; private set; }

	public bool Increase(string strLength, BatchAddConfig config, DesignerUIElement element, bool reverse = false)
	{
		int num = ((!reverse) ? 1 : (-1));
		bool result = false;
		int result2;
		if (config.format == "String")
		{
			string defaultValue = element.valueRule.defaultValue;
			bool flag = Regex.IsMatch(defaultValue.Substring(defaultValue.Length - 1, 1), "^\\d+$");
			MatchCollection matchCollection = Regex.Matches(defaultValue, "\\d+");
			if (flag && matchCollection.Count > 0)
			{
				element.valueRule.defaultValue = defaultValue.Substring(0, defaultValue.Length - matchCollection[matchCollection.Count - 1].Length) + (int.Parse(matchCollection[matchCollection.Count - 1].ToString()) + num);
			}
			else
			{
				element.valueRule.defaultValue = defaultValue + "0";
			}
		}
		else if (config.format.StartsWith("M:"))
		{
			string[] array = config.format.Substring(2).Split('|');
			string[] array2 = array[0].Split('-');
			int num2 = element.valueRule.defaultValue.Length - int.Parse(array2[1]);
			if (num2 < 0)
			{
				num2 = 0;
			}
			string value = element.valueRule.defaultValue.Substring(num2);
			string text = Increase(value, config.GetStep(strLength), int.Parse(array2[0]), out var increaseCount, reverse);
			value = new string(element.valueRule.defaultValue.Take(num2).ToArray());
			string text2 = Increase(string.IsNullOrEmpty(value) ? "0" : value, increaseCount, int.Parse(array[1]), out increaseCount, reverse);
			if (increaseCount == 0 && text2 == "0")
			{
				text2 = string.Empty;
			}
			if (increaseCount != 0)
			{
				text2 += JinZhiConvert(increaseCount, array[1]);
			}
			element.valueRule.defaultValue = new string(text2.Reverse().ToArray()) + text;
		}
		else if (int.TryParse(element.valueRule.defaultValue, out result2) && element.valueRule.minValue.HasValue && element.valueRule.maxValue.HasValue)
		{
			List<int> list = Enumerable.Range(element.valueRule.minValue.Value, element.valueRule.maxValue.Value - element.valueRule.minValue.Value + 1).ToList();
			int num3 = list.IndexOf(result2) + config.GetStep(strLength) * num;
			if (!reverse && num3 > list.Count - 1)
			{
				num3 = 0;
				result = true;
			}
			else if (reverse && num3 < 0)
			{
				num3 = list.Count - 1;
				result = true;
			}
			element.valueRule.defaultValue = list[num3].ToString();
		}
		else
		{
			string text3 = Increase(element.valueRule.defaultValue, config.GetStep(strLength), int.Parse(format), out var increaseCount2, reverse);
			if (increaseCount2 != 0)
			{
				text3 += JinZhiConvert(increaseCount2);
			}
			element.valueRule.defaultValue = new string(text3.Reverse().ToArray());
		}
		return result;
	}

	private string Increase(string value, int step, int format, out int increaseCount, bool reverse = false)
	{
		int num = ((!reverse) ? 1 : (-1));
		increaseCount = 0;
		List<char> list = FixChars.Take(format).ToList();
		string text = string.Empty;
		bool flag = true;
		foreach (char item in value.Reverse())
		{
			int num2 = list.IndexOf(item);
			int num3 = (flag ? step : increaseCount);
			increaseCount = 0;
			step = 1;
			for (int i = 0; i < num3; i++)
			{
				num2 += num;
				if (!reverse && num2 > list.Count - 1)
				{
					num2 = 0;
					increaseCount++;
				}
				else if (reverse && num2 < 0)
				{
					num2 = list.Count - 1;
					increaseCount++;
				}
			}
			text += list[num2];
			flag = false;
		}
		return text;
	}

	private string JinZhiConvert(int Val, string format = null)
	{
		if (Val < 0)
		{
			return 0.ToString();
		}
		int num = int.Parse(format ?? this.format);
		List<string> list = new List<string>();
		do
		{
			int index = Val % num;
			list.Add(FixChars[index].ToString());
			Val = (int)Math.Floor((double)Val / (double)num);
		}
		while (Val > 0);
		list.Reverse();
		return string.Join("", list.ToArray());
	}

	public int GetStep(string strLength)
	{
		if (ReallyStepValue.HasValue)
		{
			return ReallyStepValue.Value;
		}
		if (!step.Contains("StrLength"))
		{
			ReallyStepValue = int.Parse(step);
		}
		else
		{
			int value = int.Parse(strLength);
			ReallyStepValue = (int)CSharpScript.Create($"int StrLength={value}; return {step};").RunAsync().Result.ReturnValue;
		}
		return ReallyStepValue.Value;
	}
}
