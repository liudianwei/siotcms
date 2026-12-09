using System;
using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Controllers.V1;

public class VarHeartbeatConfigExcelDto
{
	[ExcelColumn(Name = "心跳名称", Index = 0, Width = 15.0)]
	public string? Name { get; set; }

	[ExcelColumn(Name = "变量", Index = 1, Width = 15.0)]
	public string? Tag { get; set; }

	[ExcelColumn(Name = "写入类型", Index = 2, Width = 15.0)]
	public string? Type { get; set; }

	[ExcelColumn(Name = "写入值", Index = 3, Width = 15.0)]
	public string? Value { get; set; }

	[ExcelColumn(Ignore = true)]
	public bool IsEmpty
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Name) && string.IsNullOrWhiteSpace(Tag) && string.IsNullOrWhiteSpace(Type))
			{
				return string.IsNullOrWhiteSpace(Value);
			}
			return false;
		}
	}

	[ExcelColumn(Ignore = true)]
	public int RowIndex { get; set; }

	public (bool Result, string? Message) Check()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return (Result: false, Message: "心跳名称不能为空");
		}
		if (string.IsNullOrWhiteSpace(Type))
		{
			return (Result: false, Message: "写入类型不能为空");
		}
		string type = Type;
		if (!(type == "表达式"))
		{
			if (!(type == "变化值"))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (string.IsNullOrWhiteSpace(Value))
			{
				return (Result: false, Message: "变化值不能为空");
			}
			string[] array = Value.Split('~');
			if (array.Length != 2)
			{
				return (Result: false, Message: "变化值格式错误");
			}
			if (!int.TryParse(array[0], out var _) || !int.TryParse(array[1], out var _))
			{
				return (Result: false, Message: "变化值非数值");
			}
		}
		else if (string.IsNullOrWhiteSpace(Value))
		{
			return (Result: false, Message: "表达式不能为空");
		}
		return (Result: true, Message: null);
	}
}
