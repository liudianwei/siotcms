using System.Collections.Generic;
using System.Text.Json;

namespace CMS.Framework.Models.ObjectExtending;

public class CMSExtraPropertyConfig
{
	public string Code { get; set; }

	public string Name { get; set; }

	public string? ToolTips { get; set; }

	public ExtraColumnDataType DataType { get; set; }

	public bool IsRequired { get; set; }

	private string DisplayTxtCode => Code + "_DisplayTxt";

	public string DateTimeFormat { get; set; } = "yyyy-MM-dd";

	public string? LanguageRootKey { get; set; }

	public CMSExtraPropertyConfig(string code, string name, ExtraColumnDataType dataType = ExtraColumnDataType.TextBox, bool isRequired = true, string? toolTips = null)
	{
		Code = code;
		Name = name;
		DataType = dataType;
		IsRequired = isRequired;
		ToolTips = toolTips;
	}

	public string? GetValue(IHasCMSExtraProperties obj)
	{
		CMSExtraPropertyDictionary? extraProperties = obj.ExtraProperties;
		if (extraProperties != null && extraProperties.TryGetValue(Code, out object value))
		{
			return value?.ToString();
		}
		return null;
	}

	public IEnumerable<string?> GetValues(IHasCMSExtraProperties obj)
	{
		object value = default;
		if (!(obj.ExtraProperties?.TryGetValue(Code, out value) ?? false) || value == null)
		{
			yield break;
		}
		IEnumerable<object> enumerable = JsonSerializer.Deserialize<IEnumerable<object>>(value.ToString());
		if (enumerable == null)
		{
			yield break;
		}
		foreach (object item in enumerable)
		{
			yield return item?.ToString();
		}
	}

	public string? GetDisplayTxtValue(IHasCMSExtraProperties obj)
	{
		CMSExtraPropertyDictionary? extraProperties = obj.ExtraProperties;
		if (extraProperties != null && extraProperties.TryGetValue(DisplayTxtCode, out object value))
		{
			return value?.ToString();
		}
		return null;
	}

	public void SetDisplayTxtValue(IHasCMSExtraProperties obj, string? value)
	{
		if (obj.ExtraProperties == null)
		{
			CMSExtraPropertyDictionary cMSExtraPropertyDictionary = (obj.ExtraProperties = new CMSExtraPropertyDictionary());
		}
		obj.ExtraProperties[DisplayTxtCode] = value;
	}

	public void SetValue(IHasCMSExtraProperties obj, object? value)
	{
		if (obj.ExtraProperties == null)
		{
			CMSExtraPropertyDictionary cMSExtraPropertyDictionary = (obj.ExtraProperties = new CMSExtraPropertyDictionary());
		}
		obj.ExtraProperties[Code] = value;
	}
}
