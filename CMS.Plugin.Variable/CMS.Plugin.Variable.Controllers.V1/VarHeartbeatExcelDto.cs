using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Controllers.V1;

public class VarHeartbeatExcelDto
{
	[ExcelColumn(Name = "心跳名称", Index = 0, Width = 15.0)]
	public string? Name { get; set; }

	[ExcelColumn(Name = "心跳间隔（s）", Index = 1, Width = 15.0)]
	public string? Interval { get; set; }

	[ExcelColumn(Name = "是否启用", Index = 2, Width = 15.0)]
	public string? Enabled { get; set; }

	[ExcelColumn(Ignore = true)]
	public bool IsEmpty
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Name) && string.IsNullOrWhiteSpace(Interval))
			{
				return string.IsNullOrWhiteSpace(Enabled);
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
		if (string.IsNullOrWhiteSpace(Interval))
		{
			return (Result: false, Message: "心跳间隔不能为空");
		}
		if (!int.TryParse(Interval, out var result) || result <= 0)
		{
			return (Result: false, Message: "心跳间隔需要大于0");
		}
		return (Result: true, Message: null);
	}
}
