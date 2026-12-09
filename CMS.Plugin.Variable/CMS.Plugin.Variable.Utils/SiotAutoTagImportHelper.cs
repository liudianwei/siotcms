using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CsvHelper;
using CsvHelper.Configuration;
using MiniExcelLibs;

namespace CMS.Plugin.Variable.Utils;

/// <summary>
/// CSV/Excel变量生成工具类
/// </summary>
public static class SiotAutoTagImportHelper
{
	/// <summary>
	/// 数据类型映射表
	/// </summary>
	private static readonly Dictionary<string, (string TargetDataType, VariableDataType VariableDataType)> DataTypeMapping = new Dictionary<string, (string, VariableDataType)>
	{
		{
			"BOOL",
			("BOOL", VariableDataType.Bool)
		},
		{
			"SINT",
			("SINT", VariableDataType.SByte)
		},
		{
			"USINT",
			("USINT", VariableDataType.Byte)
		},
		{
			"BYTE",
			("USINT", VariableDataType.Byte)
		},
		{
			"INT",
			("INT", VariableDataType.Int16)
		},
		{
			"UINT",
			("UINT", VariableDataType.UInt16)
		},
		{
			"WORD",
			("UINT", VariableDataType.UInt16)
		},
		{
			"DINT",
			("DINT", VariableDataType.Int32)
		},
		{
			"UDINT",
			("UDINT", VariableDataType.UInt32)
		},
		{
			"DWORD",
			("UDINT", VariableDataType.UInt32)
		},
		{
			"LINT",
			("LINT", VariableDataType.Int64)
		},
		{
			"ULINT",
			("ULINT", VariableDataType.UInt64)
		},
		{
			"LWORD",
			("ULINT", VariableDataType.UInt64)
		},
		{
			"TIME",
			("ULINT", VariableDataType.UInt64)
		},
		{
			"REAL",
			("REAL", VariableDataType.Float)
		},
		{
			"LREAL",
			("LREAL", VariableDataType.Double)
		},
		{
			"DATE",
			("DATE", VariableDataType.Date)
		},
		{
			"TIME_OF_DAY",
			("TIME_OF_DAY", VariableDataType.Time)
		},
		{
			"DATE_AND_TIME",
			("DATE_AND_TIME", VariableDataType.DateTime)
		},
		{
			"STRING",
			("STRING", VariableDataType.String)
		}
	};

	/// <summary>
	/// 支持的文件扩展名
	/// </summary>
	private static readonly HashSet<string> SupportedExtensions = new HashSet<string> { ".csv", ".txt", ".xlsx", ".xls" };

	/// <summary>
	/// 从文件生成变量配置列表（支持CSV和Excel文件）
	/// </summary>
	/// <param name="filePath">文件的完整路径（支持.csv、.xlsx、.xls格式）</param>
	/// <returns>包含变量配置的列表</returns>
	/// <exception cref="T:System.IO.FileNotFoundException">文件未找到时抛出</exception>
	/// <exception cref="T:System.NotSupportedException">不支持的文件格式时抛出</exception>
	/// <exception cref="T:System.Exception">解析过程中发生其他错误时抛出</exception>
	public static List<VariableInfo> GenerateVariablesFromFile(string filePath)
	{
		ValidateFilePath(filePath);
		string text = Path.GetExtension(filePath).ToLowerInvariant();
		switch (text)
		{
		case ".csv":
		case ".txt":
			return GenerateVariablesFromCsv(filePath);
		case ".xlsx":
		case ".xls":
			return GenerateVariablesFromExcel(filePath);
		default:
			throw new NotSupportedException("不支持的文件格式: " + text + "。支持的格式: " + string.Join(", ", SupportedExtensions));
		}
	}

	/// <summary>
	/// 从CSV文件生成变量配置列表
	/// </summary>
	/// <param name="csvFilePath">CSV文件的完整路径</param>
	/// <returns>包含变量配置的列表</returns>
	/// <exception cref="T:System.IO.FileNotFoundException">CSV文件未找到时抛出</exception>
	/// <exception cref="T:System.Exception">解析过程中发生其他错误时抛出</exception>
	public static List<VariableInfo> GenerateVariablesFromCsv(string csvFilePath)
	{
		ValidateFilePath(csvFilePath);
		List<VariableInfo> list = new List<VariableInfo>();
		CsvConfiguration configuration = CreateCsvConfiguration();
		using StreamReader reader = new StreamReader(csvFilePath, Encoding.UTF8);
		using CsvReader csv = new CsvReader(reader, configuration);
		try
		{
			ProcessCsvRecords(csv, list);
		}
		catch (HeaderValidationException ex)
		{
			throw new Exception("CSV文件头验证失败。请确保存在 'NAME'、'DATATYPE'、'COMMENT' 列。详细信息: " + ex.Message, ex);
		}
		catch (Exception ex2)
		{
			throw new Exception("处理CSV文件时发生错误: " + ex2.Message, ex2);
		}
		return list;
	}

	/// <summary>
	/// 从Excel文件生成变量配置列表
	/// </summary>
	/// <param name="excelFilePath">Excel文件的完整路径</param>
	/// <returns>包含变量配置的列表</returns>
	/// <exception cref="T:System.IO.FileNotFoundException">Excel文件未找到时抛出</exception>
	/// <exception cref="T:System.Exception">解析过程中发生其他错误时抛出</exception>
	public static List<VariableInfo> GenerateVariablesFromExcel(string excelFilePath)
	{
		ValidateFilePath(excelFilePath);
		List<VariableInfo> list = new List<VariableInfo>();
		try
		{
			ProcessExcelRows(excelFilePath, list);
			return list;
		}
		catch (Exception ex)
		{
			throw new Exception("处理Excel文件时发生错误: " + ex.Message, ex);
		}
	}

	/// <summary>
	/// 从Excel文件的指定工作表生成变量配置列表
	/// </summary>
	/// <param name="excelFilePath">Excel文件的完整路径</param>
	/// <param name="sheetName">要读取的工作表名称</param>
	/// <returns>包含变量配置的列表</returns>
	/// <exception cref="T:System.IO.FileNotFoundException">Excel文件未找到时抛出</exception>
	/// <exception cref="T:System.Exception">解析过程中发生其他错误时抛出</exception>
	public static List<VariableInfo> GenerateVariablesFromExcel(string excelFilePath, string sheetName)
	{
		ValidateFilePath(excelFilePath);
		if (string.IsNullOrWhiteSpace(sheetName))
		{
			throw new ArgumentException("工作表名称不能为空", "sheetName");
		}
		List<VariableInfo> list = new List<VariableInfo>();
		try
		{
			ProcessExcelRows(excelFilePath, list, sheetName);
			return list;
		}
		catch (Exception ex)
		{
			throw new Exception("处理Excel文件时发生错误 (工作表: " + sheetName + "): " + ex.Message, ex);
		}
	}

	/// <summary>
	/// 获取Excel文件中所有工作表的名称
	/// </summary>
	/// <param name="excelFilePath">Excel文件的完整路径</param>
	/// <returns>工作表名称列表</returns>
	/// <exception cref="T:System.IO.FileNotFoundException">Excel文件未找到时抛出</exception>
	/// <exception cref="T:System.Exception">获取工作表名称时发生错误</exception>
	public static List<string> GetExcelSheetNames(string excelFilePath)
	{
		ValidateFilePath(excelFilePath);
		try
		{
			return MiniExcel.GetSheetNames(excelFilePath).ToList();
		}
		catch (Exception ex)
		{
			throw new Exception("获取Excel文件工作表名称时发生错误: " + ex.Message, ex);
		}
	}

	/// <summary>
	/// 验证文件路径
	/// </summary>
	/// <param name="filePath">文件路径</param>
	/// <exception cref="T:System.ArgumentException">文件路径为空时抛出</exception>
	/// <exception cref="T:System.IO.FileNotFoundException">文件不存在时抛出</exception>
	private static void ValidateFilePath(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
		{
			throw new ArgumentException("文件路径不能为空", "filePath");
		}
		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException("文件未找到", filePath);
		}
	}

	/// <summary>
	/// 创建CSV配置
	/// </summary>
	/// <returns>CSV配置对象</returns>
	private static CsvConfiguration CreateCsvConfiguration()
	{
		return new CsvConfiguration(CultureInfo.InvariantCulture)
		{
			HasHeaderRecord = true,
			Encoding = Encoding.UTF8,
			TrimOptions = TrimOptions.Trim,
			MissingFieldFound = null,
			HeaderValidated = null,
			Delimiter = "\t"
		};
	}

	/// <summary>
	/// 处理CSV记录
	/// </summary>
	/// <param name="csv">CSV读取器</param>
	/// <param name="variables">变量列表</param>
	private static void ProcessCsvRecords(CsvReader csv, List<VariableInfo> variables)
	{
		foreach (dynamic record in csv.GetRecords<object>())
		{
			ProcessDataRow((IDictionary<string, object>)record, variables);
		}
	}

	/// <summary>
	/// 处理Excel行数据
	/// </summary>
	/// <param name="excelFilePath">Excel文件路径</param>
	/// <param name="variables">变量列表</param>
	/// <param name="sheetName">工作表名称（可选）</param>
	private static void ProcessExcelRows(string excelFilePath, List<VariableInfo> variables, string? sheetName = null)
	{
		foreach (object item in string.IsNullOrEmpty(sheetName) ? MiniExcel.Query(excelFilePath, useHeaderRow: true) : MiniExcel.Query(excelFilePath, useHeaderRow: true, sheetName))
		{
			ProcessDataRow((IDictionary<string, object>)(dynamic)item, variables);
		}
	}

	/// <summary>
	/// 处理数据行
	/// </summary>
	/// <param name="row">数据行</param>
	/// <param name="variables">变量列表</param>
	private static void ProcessDataRow(IDictionary<string, object> row, List<VariableInfo> variables)
	{
		string valueOrDefault = GetValueOrDefault(row, "NAME");
		string valueOrDefault2 = GetValueOrDefault(row, "DATATYPE");
		string valueOrDefault3 = GetValueOrDefault(row, "COMMENT");
		if (!string.IsNullOrWhiteSpace(valueOrDefault) && !string.IsNullOrWhiteSpace(valueOrDefault2))
		{
			GenerateVariablesFromRow(valueOrDefault, valueOrDefault2, valueOrDefault3, variables);
		}
	}

	/// <summary>
	/// 从行数据生成变量
	/// </summary>
	/// <param name="originalTagName">原始标签名</param>
	/// <param name="originalDataType">原始数据类型</param>
	/// <param name="comment">注释</param>
	/// <param name="variables">变量列表</param>
	private static void GenerateVariablesFromRow(string originalTagName, string originalDataType, string comment, List<VariableInfo> variables)
	{
		string tagName = SanitizeTagName(originalTagName);
		string processedOmronDataType = ProcessDataType(originalDataType);
		string mappedTargetDataType = MapTargetDataType(processedOmronDataType);
		VariableDataType mappedVariableDataType = MapVariableDataType(processedOmronDataType);
		if (IsStringType(originalDataType))
		{
			GenerateStringVariable(originalTagName, originalDataType, comment, tagName, mappedTargetDataType, mappedVariableDataType, variables);
		}
		else if (IsArrayType(originalDataType))
		{
			GenerateArrayVariables(originalTagName, originalDataType, comment, tagName, mappedTargetDataType, mappedVariableDataType, variables);
		}
		else
		{
			GenerateStandardVariable(originalTagName, comment, tagName, mappedTargetDataType, mappedVariableDataType, variables);
		}
	}

	/// <summary>
	/// 判断是否为字符串类型
	/// </summary>
	/// <param name="originalDataType">原始数据类型</param>
	/// <returns>是否为字符串类型</returns>
	private static bool IsStringType(string originalDataType)
	{
		if (originalDataType.StartsWith("STRING") && originalDataType.Contains('('))
		{
			return originalDataType.Contains(')');
		}
		return false;
	}

	/// <summary>
	/// 判断是否为数组类型
	/// </summary>
	/// <param name="originalDataType">原始数据类型</param>
	/// <returns>是否为数组类型</returns>
	private static bool IsArrayType(string originalDataType)
	{
		if (originalDataType.Contains('['))
		{
			return originalDataType.Contains(']');
		}
		return false;
	}

	/// <summary>
	/// 生成标准类型变量
	/// </summary>
	private static void GenerateStandardVariable(string originalTagName, string comment, string tagName, string mappedTargetDataType, VariableDataType mappedVariableDataType, List<VariableInfo> variables)
	{
		string address = $"标签名:{originalTagName};Omron数据类型:{mappedTargetDataType};";
		variables.Add(CreateVariableInfo(tagName, mappedVariableDataType, comment, address));
	}

	/// <summary>
	/// 生成字符串类型变量
	/// </summary>
	private static void GenerateStringVariable(string originalTagName, string originalDataType, string comment, string tagName, string mappedTargetDataType, VariableDataType mappedVariableDataType, List<VariableInfo> variables)
	{
		string value = Regex.Match(originalDataType, "\\(([0-9]*)\\)").Groups[1].Value;
		string address = $"标签名:{originalTagName};Omron数据类型:{mappedTargetDataType};字符长度:{value};";
		variables.Add(CreateVariableInfo(tagName, mappedVariableDataType, comment, address, int.Parse(value)));
	}

	/// <summary>
	/// 生成数组类型变量
	/// </summary>
	private static void GenerateArrayVariables(string originalTagName, string originalDataType, string comment, string tagName, string mappedTargetDataType, VariableDataType mappedVariableDataType, List<VariableInfo> variables)
	{
		Match match = Regex.Match(originalDataType, "\\[([0-9]*\\.\\.[0-9]*(?:,[0-9]*\\.\\.[0-9]*)*)\\]");
		if (match.Success)
		{
			var array = match.Groups[1].Value.Split(',').Select((string dim) =>
			{
				string[] array2 = dim.Split(new string[1] { ".." }, StringSplitOptions.None);
				return new
				{
					Start = int.Parse(array2[0]),
					End = int.Parse(array2[1])
				};
			}).ToArray();
			object[] dimensions = array;
			GenerateArrayVariablesRecursive(originalTagName, tagName, mappedTargetDataType, mappedVariableDataType, comment, variables, dimensions, new List<int>());
		}
	}

	/// <summary>
	/// 递归生成多维数组变量
	/// </summary>
	private static void GenerateArrayVariablesRecursive(string originalTagName, string tagName, string mappedTargetDataType, VariableDataType mappedVariableDataType, string comment, List<VariableInfo> variables, dynamic[] dimensions, List<int> currentIndices)
	{
		if (currentIndices.Count == dimensions.Length)
		{
			string name = tagName + "_" + string.Join("_", currentIndices);
			string value = string.Join(",", currentIndices);
			string address = $"标签名:{originalTagName}[{value}];Omron数据类型:{mappedTargetDataType};";
			variables.Add(CreateVariableInfo(name, mappedVariableDataType, comment, address));
		}
		else
		{
			dynamic val = dimensions[currentIndices.Count];
			for (int i = val.Start; i <= val.End; i++)
			{
				currentIndices.Add(i);
				GenerateArrayVariablesRecursive(originalTagName, tagName, mappedTargetDataType, mappedVariableDataType, comment, variables, dimensions, currentIndices);
				currentIndices.RemoveAt(currentIndices.Count - 1);
			}
		}
	}

	/// <summary>
	/// 创建变量信息对象
	/// </summary>
	/// <param name="name">变量名</param>
	/// <param name="dataType">数据类型</param>
	/// <param name="description">描述</param>
	/// <param name="address">地址</param>
	/// <param name="stringLength">字符串长度</param>
	/// <returns>变量信息对象</returns>
	private static VariableInfo CreateVariableInfo(string name, VariableDataType dataType, string description, string address, int? stringLength = null)
	{
		IOVariableConfig iOVariableConfig = new IOVariableConfig
		{
			Address = address,
			StringLength = stringLength
		};
		if (VariableDataType.DecimalWithoutBoolTypes.HasFlag(dataType))
		{
			iOVariableConfig.Zoom = 1.0;
			iOVariableConfig.ReadWriteRule = ReadWriteRule.RoundDown;
		}
		JsonElement? config = JsonSerializer.Deserialize<JsonElement?>(JsonSerializer.Serialize(iOVariableConfig, VariableConsts.VariableConfigSerializerOptions));
		return new VariableInfo
		{
			Name = name,
			DataType = dataType,
			Description = description,
			Config = config
		};
	}

	/// <summary>
	/// 获取字典中指定键的值，如果不存在则返回空字符串
	/// </summary>
	/// <param name="row">数据行字典</param>
	/// <param name="columnName">列名</param>
	/// <returns>列值或空字符串</returns>
	private static string GetValueOrDefault(IDictionary<string, object> row, string columnName)
	{
		if (!row.TryGetValue(columnName, out object value) || value == null)
		{
			return string.Empty;
		}
		return value.ToString() ?? string.Empty;
	}

	/// <summary>
	/// 清理标签名称，移除不合法字符
	/// </summary>
	/// <param name="name">原始标签名</param>
	/// <returns>清理后的标签名</returns>
	private static string SanitizeTagName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return Regex.Replace(name, "[^a-zA-Z0-9_]", "_");
	}

	/// <summary>
	/// 处理数据类型，移除括号和方括号内容
	/// </summary>
	/// <param name="omronDataTypeRaw">原始Omron数据类型</param>
	/// <returns>处理后的数据类型</returns>
	private static string ProcessDataType(string omronDataTypeRaw)
	{
		if (string.IsNullOrWhiteSpace(omronDataTypeRaw))
		{
			return string.Empty;
		}
		return Regex.Replace(omronDataTypeRaw, "\\s*[\\(\\[].*?[\\)\\]]\\s*$", "").Trim();
	}

	/// <summary>
	/// 映射目标数据类型
	/// </summary>
	/// <param name="processedOmronDataType">处理后的Omron数据类型</param>
	/// <returns>映射后的目标数据类型</returns>
	private static string MapTargetDataType(string processedOmronDataType)
	{
		if (!DataTypeMapping.TryGetValue(processedOmronDataType.ToUpper(), out (string, VariableDataType) value))
		{
			return processedOmronDataType;
		}
		return value.Item1;
	}

	/// <summary>
	/// 映射变量数据类型
	/// </summary>
	/// <param name="processedOmronDataType">处理后的Omron数据类型</param>
	/// <returns>映射后的变量数据类型</returns>
	private static VariableDataType MapVariableDataType(string processedOmronDataType)
	{
		if (!DataTypeMapping.TryGetValue(processedOmronDataType.ToUpper(), out (string, VariableDataType) value))
		{
			return VariableDataType.None;
		}
		return value.Item2;
	}
}
