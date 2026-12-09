using MiniExcelLibs.Attributes;

namespace CMS.Plugin.Variable.Models.Excel;

internal abstract class VarExcelDto
{
	[ExcelColumn(Ignore = true)]
	public abstract bool IsEmpty { get; }

	[ExcelColumn(Ignore = true)]
	public int RowIndex { get; set; }
}
