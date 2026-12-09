using System.Collections.Generic;
using System.Text.Json.Serialization;
using MiniExcelLibs.Attributes;

namespace CMS.Framework.DataPipline;

public class MethodDescription
{
	[ExcelColumnName("类别", null)]
	[JsonPropertyName("类别")]
	public string Type { get; set; }

	[ExcelColumnName("函数", null)]
	[JsonPropertyName("函数")]
	public string FunctionName { get; set; }

	[ExcelColumnName("禁用", null)]
	[JsonPropertyName("禁用")]
	public string IsDisable { get; set; }

	[ExcelColumnName("用法", null)]
	[JsonPropertyName("用法")]
	public string Usage { get; set; }

	[ExcelColumnName("说明", null)]
	[JsonPropertyName("说明")]
	public string FunctionDescription { get; set; }

	[ExcelColumnName("参数", null)]
	[JsonPropertyName("参数")]
	public string ParamDescription { get; set; }

	[ExcelColumnName("示例", null)]
	[JsonPropertyName("示例")]
	public string Example { get; set; }

	[ExcelColumnName("不适用范围", null)]
	[JsonIgnore]
	public string IncompatibleTagsString { get; set; }

	[JsonIgnore]
	public List<string> IncompatibleTags { get; set; }
}
